using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Library
{
    public partial class BookLoansWindow : Window
    {
        public BookLoansWindow()
        {
            InitializeComponent();
            LoadLoans();
        }

        public void LoadLoans()
        {
            using (var db = new user63_dbEntities())
            {
                var list = db.KP_BookLoans
                             .Include("KP_Readers")
                             .Include("KP_Books")
                             .Include("KP_Users")
                             .ToList();

                string search = TxtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(search))
                {
                    list = list.Where(l =>
                        l.KP_Readers.last_name.ToLower().Contains(search) ||
                        l.KP_Readers.name.ToLower().Contains(search) ||
                        l.KP_Readers.ticketNumber.ToLower().Contains(search) ||
                        l.KP_Books.title.ToLower().Contains(search)).ToList();
                }

                DateTime today = DateTime.Today;
                int filterIndex = CmbStatusFilter.SelectedIndex;
                if (filterIndex == 1) 
                    list = list.Where(l => l.returnDate == null).ToList();
                else if (filterIndex == 2) 
                    list = list.Where(l => l.returnDate == null && l.dueDate < today).ToList();
                else if (filterIndex == 3) 
                    list = list.Where(l => l.returnDate != null).ToList();

                var viewList = list.Select(l => new
                {
                    l.id,
                    l.KP_Readers,
                    l.KP_Books,
                    ReaderFullName = $"{l.KP_Readers.last_name} {l.KP_Readers.name}",
                    UserFullName = $"{l.KP_Users.last_name} {l.KP_Users.name}",
                    l.loanDate,
                    l.dueDate,
                    l.returnDate
                }).OrderByDescending(x => x.loanDate).ToList();

                DgLoans.ItemsSource = viewList;
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => LoadLoans();
        private void CmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) LoadLoans();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            CmbStatusFilter.SelectedIndex = 0;
            LoadLoans();
        }

        private void BtnIssue_Click(object sender, RoutedEventArgs e)
        {
            LoanCreateWindow win = new LoanCreateWindow();
            if (win.ShowDialog() == true) LoadLoans();
        }

        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
            if (DgLoans.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись из таблицы для оформления возврата.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            dynamic selected = DgLoans.SelectedItem;
            if (selected.returnDate != null)
            {
                MessageBox.Show("Эта книга уже была возвращена ранее.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int loanId = selected.id;
            if (MessageBox.Show("Подтвердить возврат книги в библиотеку?", "Возврат книги", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using (var db = new user63_dbEntities())
                {
                    var loan = db.KP_BookLoans.Find(loanId);
                    if (loan != null && loan.returnDate == null)
                    {
                        loan.returnDate = DateTime.Today;

                        var book = db.KP_Books.Find(loan.id_book);
                        if (book != null)
                        {
                            book.availableCopies += 1;
                        }

                        db.SaveChanges();
                    }
                }
                LoadLoans();
                MessageBox.Show("Возврат успешно оформлен! Количество доступных экземпляров обновлено.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}