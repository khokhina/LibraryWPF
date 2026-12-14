using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Library
{
    public partial class BooksWindow : Window
    {
        public BooksWindow()
        {
            InitializeComponent();
            LoadFilters();
            LoadBooks();
            if (MainWindow.CurrentUserRole != "Администратор")
            {
                BtnDelete.Visibility = Visibility.Collapsed;
            }

        }

        private void LoadFilters()
        {
            using (var db = new user63_dbEntities())
            {
                var areas = db.KP_KnowledgeAreas.ToList();
                areas.Insert(0, new KP_KnowledgeAreas { id = 0, name = "Все области знаний" });
                CmbAreaFilter.ItemsSource = areas;
                CmbAreaFilter.SelectedIndex = 0;
            }
        }

        public void LoadBooks()
        {
            using (var db = new user63_dbEntities())
            {
                var query = db.KP_Books.Include("KP_KnowledgeAreas").AsQueryable();

                string search = TxtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(b => b.title.ToLower().Contains(search) ||
                                             b.author.ToLower().Contains(search) ||
                                             b.isbn.ToLower().Contains(search));
                }

                if (CmbAreaFilter.SelectedValue != null && (int)CmbAreaFilter.SelectedValue > 0)
                {
                    int areaId = (int)CmbAreaFilter.SelectedValue;
                    query = query.Where(b => b.id_area == areaId);
                }

                DgBooks.ItemsSource = query.ToList();
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => LoadBooks();
        private void CmbAreaFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadBooks();

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            CmbAreaFilter.SelectedIndex = 0;
            LoadBooks();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            BookEditWindow win = new BookEditWindow();
            if (win.ShowDialog() == true) LoadBooks();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgBooks.SelectedItem is KP_Books selected)
            {
                BookEditWindow win = new BookEditWindow(selected);
                if (win.ShowDialog() == true) LoadBooks();
            }
            else
                MessageBox.Show("Выберите книгу из списка.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgBooks.SelectedItem is KP_Books selected)
            {
                if (MessageBox.Show($"Удалить книгу «{selected.title}»?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var db = new user63_dbEntities())
                        {
                            var book = db.KP_Books.Find(selected.id);
                            if (book != null)
                            {
                                db.KP_Books.Remove(book);
                                db.SaveChanges();
                            }
                        }
                        LoadBooks();
                    }
                    catch
                    {
                        MessageBox.Show("Невозможно удалить книгу, так как она числится в журнале выдачи.",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}
