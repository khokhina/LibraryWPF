using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Library
{
    public partial class LoanCreateWindow : Window
    {
        private class ComboItem
        {
            public int Id { get; set; }
            public string DisplayText { get; set; }
        }

        private List<ComboItem> _allReaders = new List<ComboItem>();
        private List<ComboItem> _allBooks = new List<ComboItem>();

        public LoanCreateWindow()
        {
            InitializeComponent();
            DpLoanDate.SelectedDate = DateTime.Today;
            DpDueDate.SelectedDate = DateTime.Today.AddDays(14);
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new user63_dbEntities())
            {
                _allReaders = db.KP_Readers.ToList().Select(r => new ComboItem
                {
                    Id = r.id,
                    DisplayText = $"{r.ticketNumber} — {r.last_name} {r.name}"
                }).ToList();

                _allBooks = db.KP_Books.Where(b => b.availableCopies > 0).ToList().Select(b => new ComboItem
                {
                    Id = b.id,
                    DisplayText = $"{b.title} (доступно: {b.availableCopies})"
                }).ToList();

                CmbReader.ItemsSource = _allReaders;
                CmbBook.ItemsSource = _allBooks;
            }
        }

        private void CmbReader_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (CmbReader.SelectedItem != null) return;

            string text = CmbReader.Text.Trim().ToLower();
            CmbReader.ItemsSource = string.IsNullOrEmpty(text)
                ? _allReaders
                : _allReaders.Where(r => r.DisplayText.ToLower().Contains(text)).ToList();

            CmbReader.IsDropDownOpen = true;
        }

        private void CmbBook_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (CmbBook.SelectedItem != null) return;

            string text = CmbBook.Text.Trim().ToLower();
            CmbBook.ItemsSource = string.IsNullOrEmpty(text)
                ? _allBooks
                : _allBooks.Where(b => b.DisplayText.ToLower().Contains(text)).ToList();

            CmbBook.IsDropDownOpen = true;
        }

        private void BtnIssue_Click(object sender, RoutedEventArgs e)
        {
            if (CmbReader.SelectedValue == null || CmbBook.SelectedValue == null ||
                DpLoanDate.SelectedDate == null || DpDueDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите читателя и книгу из списка, а также укажите даты.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DpDueDate.SelectedDate.Value < DpLoanDate.SelectedDate.Value)
            {
                MessageBox.Show("Плановая дата возврата не может быть раньше даты выдачи.", "Ошибка дат", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int readerId = (int)CmbReader.SelectedValue;
            int bookId = (int)CmbBook.SelectedValue;
            int userId = MainWindow.CurrentUserId > 0 ? MainWindow.CurrentUserId : 1;

            try
            {
                using (var db = new user63_dbEntities())
                {
                    var book = db.KP_Books.Find(bookId);
                    if (book == null || book.availableCopies <= 0)
                    {
                        MessageBox.Show("Свободных экземпляров этой книги больше нет.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    KP_BookLoans newLoan = new KP_BookLoans
                    {
                        id_reader = readerId,
                        id_book = bookId,
                        id_user = userId,
                        loanDate = DpLoanDate.SelectedDate.Value,
                        dueDate = DpDueDate.SelectedDate.Value,
                        returnDate = null
                    };

                    db.KP_BookLoans.Add(newLoan);
                    book.availableCopies -= 1;
                    db.SaveChanges();
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при оформлении выдачи:\n" + ex.Message, "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
