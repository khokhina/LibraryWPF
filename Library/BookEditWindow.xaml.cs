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
    public partial class BookEditWindow : Window
    {
        private readonly int? _bookId;

        public BookEditWindow(KP_Books book = null)
        {
            InitializeComponent();
            LoadAreas();

            if (book != null)
            {
                _bookId = book.id;
                TxtHeader.Text = "✏️ РЕДАКТИРОВАНИЕ КНИГИ";
                TxtIsbn.Text = book.isbn;
                TxtTitle.Text = book.title;
                TxtAuthor.Text = book.author;
                TxtPublisher.Text = book.publisher;
                TxtYear.Text = book.publishYear.ToString();
                TxtPages.Text = book.pageCount.ToString();
                TxtPrice.Text = book.price.ToString();
                TxtTotalCopies.Text = book.totalCopies.ToString();
                TxtAvailableCopies.Text = book.availableCopies.ToString();
                CmbArea.SelectedValue = book.id_area;
            }
        }

        private void LoadAreas()
        {
            using (var db = new user63_dbEntities())
            {
                CmbArea.ItemsSource = db.KP_KnowledgeAreas.ToList();
                if (CmbArea.Items.Count > 0) CmbArea.SelectedIndex = 0;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtIsbn.Text) || string.IsNullOrWhiteSpace(TxtTitle.Text) ||
                string.IsNullOrWhiteSpace(TxtAuthor.Text) || string.IsNullOrWhiteSpace(TxtPublisher.Text) ||
                CmbArea.SelectedValue == null)
            {
                MessageBox.Show("Заполните все текстовые поля и выберите область знаний.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtYear.Text, out int year) || year < 1800 || year > DateTime.Now.Year ||
                !int.TryParse(TxtPages.Text, out int pages) || pages <= 0 ||
                !decimal.TryParse(TxtPrice.Text.Replace('.', ','), out decimal price) || price < 0 ||
                !int.TryParse(TxtTotalCopies.Text, out int total) || total <= 0 ||
                !int.TryParse(TxtAvailableCopies.Text, out int avail) || avail < 0 || avail > total)
            {
                MessageBox.Show("Проверьте корректность числовых полей (год, страницы, цена, экземпляры).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new user63_dbEntities())
                {
                    KP_Books book = _bookId.HasValue ? db.KP_Books.Find(_bookId.Value) : new KP_Books();

                    book.isbn = TxtIsbn.Text.Trim();
                    book.title = TxtTitle.Text.Trim();
                    book.author = TxtAuthor.Text.Trim();
                    book.publisher = TxtPublisher.Text.Trim();
                    book.publishYear = year;
                    book.pageCount = pages;
                    book.price = price;
                    book.totalCopies = total;
                    book.availableCopies = avail;
                    book.id_area = (int)CmbArea.SelectedValue;

                    if (!_bookId.HasValue)
                        db.KP_Books.Add(book);

                    db.SaveChanges();
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении книги (возможно, такой ISBN уже существует):\n" + ex.Message,
                                "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}