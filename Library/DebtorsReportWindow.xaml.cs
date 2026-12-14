using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace Library
{
    public partial class DebtorsReportWindow : Window
    {
        private class DebtorItem
        {
            public string TicketNumber { get; set; }
            public string ReaderFullName { get; set; }
            public string FacultyGroup { get; set; }
            public string Phone { get; set; }
            public string BookTitle { get; set; }
            public DateTime LoanDate { get; set; }
            public DateTime DueDate { get; set; }
            public int OverdueDays { get; set; }
        }

        private List<DebtorItem> _debtors = new List<DebtorItem>();

        public DebtorsReportWindow()
        {
            InitializeComponent();
            LoadDebtors();
        }

        private void LoadDebtors()
        {
            using (var db = new user63_dbEntities())
            {
                DateTime today = DateTime.Today;
                var overdueLoans = db.KP_BookLoans
                                     .Include("KP_Readers")
                                     .Include("KP_Books")
                                     .Where(l => l.returnDate == null && l.dueDate < today)
                                     .ToList();

                _debtors = overdueLoans.Select(l => new DebtorItem
                {
                    TicketNumber = l.KP_Readers.ticketNumber,
                    ReaderFullName = $"{l.KP_Readers.last_name} {l.KP_Readers.name}",
                    FacultyGroup = string.IsNullOrEmpty(l.KP_Readers.groupName)
                                   ? l.KP_Readers.faculty
                                   : $"{l.KP_Readers.faculty} ({l.KP_Readers.groupName})",
                    Phone = l.KP_Readers.phone,
                    BookTitle = l.KP_Books.title,
                    LoanDate = l.loanDate,
                    DueDate = l.dueDate,
                    OverdueDays = (today - l.dueDate).Days
                }).OrderByDescending(d => d.OverdueDays).ToList();

                DgDebtors.ItemsSource = _debtors;
          
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            if (_debtors == null || _debtors.Count == 0)
            {
                MessageBox.Show("Нет данных для выгрузки.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Title = "Сохранить отчет о задолженностях",
                Filter = "CSV файлы (Excel) (*.csv)|*.csv|Все файлы (*.*)|*.*",
                DefaultExt = "csv",
                AddExtension = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                FileName = $"Отчет_о_задолженностях_{DateTime.Now:dd_MM_yyyy}.csv"
            };

            if (sfd.ShowDialog() == true)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Номер билета;ФИО читателя;Факультет и группа;Телефон;Книга;Дата выдачи;Плановый возврат;Дней просрочки");

                    foreach (var d in _debtors)
                    {
                        sb.AppendLine($"{d.TicketNumber};{d.ReaderFullName};{d.FacultyGroup};{d.Phone};{d.BookTitle};{d.LoanDate:dd.MM.yyyy};{d.DueDate:dd.MM.yyyy};{d.OverdueDays}");
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));

                    MessageBox.Show($"Отчет успешно сохранен по пути:\n{sfd.FileName}", "Экспорт завершен", MessageBoxButton.OK, MessageBoxImage.Information);

                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении файла:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

    }
}