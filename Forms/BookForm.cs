using System;
using System.Drawing;
using System.Windows.Forms;
using LibrarySystem.Controllers;
using LibrarySystem.Models;

namespace LibrarySystem.Forms
{
    public class BookForm : Form
    {
        private BookController controller;
        private Book book;
        private bool isEdit;
        private UserRole currentUserRole; // Добавляем поле для роли

        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtISBN;
        private NumericUpDown nudYear;
        private ComboBox cboGenre;
        private TextBox txtPublisher;
        private NumericUpDown nudPages;
        private TextBox txtDescription;
        private NumericUpDown nudTotalCopies;
        private Button btnSave;
        private Button btnCancel;

        public BookForm(BookController controller, int? id = null, UserRole userRole = UserRole.Reader)
        {
            this.controller = controller;
            this.currentUserRole = userRole;
            isEdit = id.HasValue;

            if (isEdit)
            {
                book = controller.Books.FirstOrDefault(b => b.Id == id.Value);
                if (book == null) isEdit = false;
            }

            InitializeComponent();
            LoadGenres();

            if (isEdit)
            {
                this.Text = "Редактирование книги";
                LoadBookData();
            }
            else
            {
                this.Text = "Добавление книги";
                book = new Book();
            }

            // Проверка прав доступа
            CheckPermissions();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblTitle = new Label { Text = "Название:", Location = new Point(20, 20), Size = new Size(100, 25) };
            txtTitle = new TextBox { Location = new Point(130, 20), Size = new Size(330, 25) };

            var lblAuthor = new Label { Text = "Автор:", Location = new Point(20, 55), Size = new Size(100, 25) };
            txtAuthor = new TextBox { Location = new Point(130, 55), Size = new Size(330, 25) };

            var lblISBN = new Label { Text = "ISBN:", Location = new Point(20, 90), Size = new Size(100, 25) };
            txtISBN = new TextBox { Location = new Point(130, 90), Size = new Size(330, 25) };

            var lblYear = new Label { Text = "Год издания:", Location = new Point(20, 125), Size = new Size(100, 25) };
            nudYear = new NumericUpDown { Location = new Point(130, 125), Size = new Size(100, 25), Minimum = 1000, Maximum = DateTime.Now.Year, Value = DateTime.Now.Year };

            var lblGenre = new Label { Text = "Жанр:", Location = new Point(20, 160), Size = new Size(100, 25) };
            cboGenre = new ComboBox { Location = new Point(130, 160), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblPublisher = new Label { Text = "Издательство:", Location = new Point(20, 195), Size = new Size(100, 25) };
            txtPublisher = new TextBox { Location = new Point(130, 195), Size = new Size(330, 25) };

            var lblPages = new Label { Text = "Страниц:", Location = new Point(20, 230), Size = new Size(100, 25) };
            nudPages = new NumericUpDown { Location = new Point(130, 230), Size = new Size(100, 25), Minimum = 1, Maximum = 10000, Value = 100 };

            var lblTotalCopies = new Label { Text = "Всего экземпляров:", Location = new Point(20, 265), Size = new Size(120, 25) };
            nudTotalCopies = new NumericUpDown { Location = new Point(150, 265), Size = new Size(80, 25), Minimum = 1, Maximum = 100, Value = 1 };

            var lblDescription = new Label { Text = "Описание:", Location = new Point(20, 300), Size = new Size(100, 25) };
            txtDescription = new TextBox { Location = new Point(20, 330), Size = new Size(440, 100), Multiline = true, ScrollBars = ScrollBars.Vertical };

            btnSave = new Button { Text = "Сохранить", Location = new Point(140, 440), Size = new Size(100, 35), BackColor = Color.LightGreen };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button { Text = "Отмена", Location = new Point(260, 440), Size = new Size(100, 35), BackColor = Color.LightCoral };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblTitle, txtTitle, lblAuthor, txtAuthor, lblISBN, txtISBN,
                lblYear, nudYear, lblGenre, cboGenre, lblPublisher, txtPublisher, lblPages, nudPages,
                lblTotalCopies, nudTotalCopies, lblDescription, txtDescription, btnSave, btnCancel });
        }

        private void CheckPermissions()
        {
            // Если пользователь - читатель, запрещаем редактирование
            if (currentUserRole == UserRole.Reader)
            {
                // Блокируем все поля ввода
                txtTitle.ReadOnly = true;
                txtAuthor.ReadOnly = true;
                txtISBN.ReadOnly = true;
                nudYear.Enabled = false;
                cboGenre.Enabled = false;
                txtPublisher.ReadOnly = true;
                nudPages.Enabled = false;
                nudTotalCopies.Enabled = false;
                txtDescription.ReadOnly = true;

                // Скрываем кнопку сохранения
                btnSave.Visible = false;

                // Меняем заголовок
                this.Text = "Просмотр книги (только чтение)";

                // Показываем сообщение
                var lblInfo = new Label
                {
                    Text = "Внимание: У вас нет прав на редактирование!",
                    Location = new Point(20, 410),
                    Size = new Size(450, 25),
                    ForeColor = Color.Red,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                this.Controls.Add(lblInfo);
            }
        }

        private void LoadGenres()
        {
            cboGenre.Items.Clear();
            foreach (Genre genre in Enum.GetValues(typeof(Genre)))
            {
                cboGenre.Items.Add(genre);
            }
            cboGenre.SelectedIndex = 0;
        }

        private void LoadBookData()
        {
            if (book == null) return;
            txtTitle.Text = book.Title;
            txtAuthor.Text = book.Author;
            txtISBN.Text = book.ISBN;
            nudYear.Value = book.Year;
            cboGenre.SelectedItem = book.Genre;
            txtPublisher.Text = book.Publisher;
            nudPages.Value = book.Pages;
            nudTotalCopies.Value = book.TotalCopies;
            txtDescription.Text = book.Description;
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

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название книги!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Введите автора!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            book.Title = txtTitle.Text;
            book.Author = txtAuthor.Text;
            book.ISBN = txtISBN.Text;
            book.Year = (int)nudYear.Value;
            book.Genre = (Genre)cboGenre.SelectedItem;
            book.Publisher = txtPublisher.Text;
            book.Pages = (int)nudPages.Value;
            book.Description = txtDescription.Text;
            book.TotalCopies = (int)nudTotalCopies.Value;
            book.AvailableCopies = (int)nudTotalCopies.Value;

            if (isEdit)
            {
                controller.UpdateBook(book);
            }
            else
            {
                controller.AddBook(book);
            }

            DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}