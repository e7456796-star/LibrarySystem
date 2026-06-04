using System;
using System.Drawing;
using System.Windows.Forms;
using LibrarySystem.Controllers;
using LibrarySystem.Models;

namespace LibrarySystem.Forms
{
    public class ReaderForm : Form
    {
        private ReaderController controller;
        private Reader reader;
        private bool isEdit;
        private UserRole currentUserRole; // Добавляем поле для роли

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtMiddleName;
        private DateTimePicker dtpBirthDate;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private TextBox txtPassport;
        private Button btnSave;
        private Button btnCancel;

        public ReaderForm(ReaderController controller, int? id = null, UserRole userRole = UserRole.Reader)
        {
            this.controller = controller;
            this.currentUserRole = userRole;
            isEdit = id.HasValue;

            if (isEdit)
            {
                reader = controller.Readers.FirstOrDefault(r => r.Id == id.Value);
                if (reader == null) isEdit = false;
            }

            InitializeComponent();

            if (isEdit)
            {
                this.Text = "Редактирование читателя";
                LoadReaderData();
            }
            else
            {
                this.Text = "Добавление читателя";
                reader = new Reader();
            }

            // Проверка прав доступа
            CheckPermissions();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblFirstName = new Label { Text = "Имя:", Location = new Point(20, 20), Size = new Size(100, 25) };
            txtFirstName = new TextBox { Location = new Point(130, 20), Size = new Size(330, 25) };

            var lblLastName = new Label { Text = "Фамилия:", Location = new Point(20, 55), Size = new Size(100, 25) };
            txtLastName = new TextBox { Location = new Point(130, 55), Size = new Size(330, 25) };

            var lblMiddleName = new Label { Text = "Отчество:", Location = new Point(20, 90), Size = new Size(100, 25) };
            txtMiddleName = new TextBox { Location = new Point(130, 90), Size = new Size(330, 25) };

            var lblBirthDate = new Label { Text = "Дата рождения:", Location = new Point(20, 125), Size = new Size(100, 25) };
            dtpBirthDate = new DateTimePicker { Location = new Point(130, 125), Size = new Size(150, 25), Format = DateTimePickerFormat.Short };

            var lblPhone = new Label { Text = "Телефон:", Location = new Point(20, 160), Size = new Size(100, 25) };
            txtPhone = new TextBox { Location = new Point(130, 160), Size = new Size(150, 25) };

            var lblEmail = new Label { Text = "Email:", Location = new Point(20, 195), Size = new Size(100, 25) };
            txtEmail = new TextBox { Location = new Point(130, 195), Size = new Size(250, 25) };

            var lblAddress = new Label { Text = "Адрес:", Location = new Point(20, 230), Size = new Size(100, 25) };
            txtAddress = new TextBox { Location = new Point(130, 230), Size = new Size(330, 25) };

            var lblPassport = new Label { Text = "Паспорт:", Location = new Point(20, 265), Size = new Size(100, 25) };
            txtPassport = new TextBox { Location = new Point(130, 265), Size = new Size(200, 25) };

            btnSave = new Button { Text = "Сохранить", Location = new Point(140, 380), Size = new Size(100, 35), BackColor = Color.LightGreen };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button { Text = "Отмена", Location = new Point(260, 380), Size = new Size(100, 35), BackColor = Color.LightCoral };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblFirstName, txtFirstName, lblLastName, txtLastName,
                lblMiddleName, txtMiddleName, lblBirthDate, dtpBirthDate, lblPhone, txtPhone,
                lblEmail, txtEmail, lblAddress, txtAddress, lblPassport, txtPassport, btnSave, btnCancel });
        }

        private void CheckPermissions()
        {
            // Если пользователь - читатель, запрещаем редактирование
            if (currentUserRole == UserRole.Reader)
            {
                // Блокируем все поля ввода
                txtFirstName.ReadOnly = true;
                txtLastName.ReadOnly = true;
                txtMiddleName.ReadOnly = true;
                dtpBirthDate.Enabled = false;
                txtPhone.ReadOnly = true;
                txtEmail.ReadOnly = true;
                txtAddress.ReadOnly = true;
                txtPassport.ReadOnly = true;

                // Скрываем кнопку сохранения
                btnSave.Visible = false;

                // Меняем заголовок
                this.Text = "Просмотр читателя (только чтение)";

                // Показываем сообщение
                var lblInfo = new Label
                {
                    Text = "Внимание: У вас нет прав на редактирование!",
                    Location = new Point(20, 350),
                    Size = new Size(450, 25),
                    ForeColor = Color.Red,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                this.Controls.Add(lblInfo);
            }
        }

        private void LoadReaderData()
        {
            if (reader == null) return;
            txtFirstName.Text = reader.FirstName;
            txtLastName.Text = reader.LastName;
            txtMiddleName.Text = reader.MiddleName;
            dtpBirthDate.Value = reader.BirthDate;
            txtPhone.Text = reader.Phone;
            txtEmail.Text = reader.Email;
            txtAddress.Text = reader.Address;
            txtPassport.Text = reader.PassportNumber;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Дополнительная проверка прав перед сохранением
            if (currentUserRole == UserRole.Reader)
            {
                MessageBox.Show("У вас нет прав на изменение данных!", "Доступ запрещен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите имя читателя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите фамилию читателя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            reader.FirstName = txtFirstName.Text;
            reader.LastName = txtLastName.Text;
            reader.MiddleName = txtMiddleName.Text;
            reader.BirthDate = dtpBirthDate.Value;
            reader.Phone = txtPhone.Text;
            reader.Email = txtEmail.Text;
            reader.Address = txtAddress.Text;
            reader.PassportNumber = txtPassport.Text;

            if (isEdit)
            {
                controller.UpdateReader(reader);
            }
            else
            {
                controller.AddReader(reader);
            }

            DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}