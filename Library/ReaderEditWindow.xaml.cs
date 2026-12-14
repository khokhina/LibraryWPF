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
    public partial class ReaderEditWindow : Window
    {
        private readonly int? _readerId;

        public ReaderEditWindow(KP_Readers reader = null)
        {
            InitializeComponent();

            if (reader != null)
            {
                _readerId = reader.id;
                TxtHeader.Text = "✏️ РЕДАКТИРОВАНИЕ ЧИТАТЕЛЯ";
                TxtLastName.Text = reader.last_name;
                TxtFirstName.Text = reader.name;
                TxtTicket.Text = reader.ticketNumber;
                TxtFaculty.Text = reader.faculty;
                TxtGroup.Text = reader.groupName;
                TxtPhone.Text = reader.phone;
                DpBirthDate.SelectedDate = reader.birthDate;
            }
            else
            {
                DpBirthDate.SelectedDate = new DateTime(2006, 1, 1);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtLastName.Text) || string.IsNullOrWhiteSpace(TxtFirstName.Text) ||
                string.IsNullOrWhiteSpace(TxtTicket.Text) || string.IsNullOrWhiteSpace(TxtFaculty.Text) ||
                string.IsNullOrWhiteSpace(TxtPhone.Text) || DpBirthDate.SelectedDate == null)
            {
                MessageBox.Show("Заполните все обязательные поля, отмеченные звездочкой (*).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new user63_dbEntities())
                {
                    KP_Readers reader = _readerId.HasValue ? db.KP_Readers.Find(_readerId.Value) : new KP_Readers();

                    reader.last_name = TxtLastName.Text.Trim();
                    reader.name = TxtFirstName.Text.Trim();
                    reader.ticketNumber = TxtTicket.Text.Trim();
                    reader.faculty = TxtFaculty.Text.Trim();
                    reader.groupName = string.IsNullOrWhiteSpace(TxtGroup.Text) ? null : TxtGroup.Text.Trim();
                    reader.phone = TxtPhone.Text.Trim();
                    reader.birthDate = DpBirthDate.SelectedDate.Value;

                    if (!_readerId.HasValue)
                        db.KP_Readers.Add(reader);

                    db.SaveChanges();
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении читателя (возможно, такой номер билета уже существует):\n" + ex.Message,
                                "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}