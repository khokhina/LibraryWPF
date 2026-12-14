using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Library
{
    public partial class ReadersWindow : Window
    {
        public ReadersWindow()
        {
            InitializeComponent();
            LoadReaders();
            if (MainWindow.CurrentUserRole != "Администратор")
            {
                BtnDelete.Visibility = Visibility.Collapsed;

            }

        }

        public void LoadReaders()
        {
            using (var db = new user63_dbEntities())
            {
                var query = db.KP_Readers.AsQueryable();

                string search = TxtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(r => r.last_name.ToLower().Contains(search) ||
                                             r.name.ToLower().Contains(search) ||
                                             r.ticketNumber.ToLower().Contains(search));
                }

                DgReaders.ItemsSource = query.ToList();
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => LoadReaders();

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            LoadReaders();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            ReaderEditWindow win = new ReaderEditWindow();
            if (win.ShowDialog() == true) LoadReaders();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgReaders.SelectedItem is KP_Readers selected)
            {
                ReaderEditWindow win = new ReaderEditWindow(selected);
                if (win.ShowDialog() == true) LoadReaders();
            }
            else
                MessageBox.Show("Выберите читателя из списка.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgReaders.SelectedItem is KP_Readers selected)
            {
                if (MessageBox.Show($"Удалить читателя {selected.last_name} {selected.name}?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var db = new user63_dbEntities())
                        {
                            var reader = db.KP_Readers.Find(selected.id);
                            if (reader != null)
                            {
                                db.KP_Readers.Remove(reader);
                                db.SaveChanges();
                            }
                        }
                        LoadReaders();
                    }
                    catch
                    {
                        MessageBox.Show("Невозможно удалить читателя, так как за ним числятся книги.",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}
