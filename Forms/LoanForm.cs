using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibrarySystem.Controllers;
using LibrarySystem.Models;

namespace LibrarySystem.Forms
{
    public class LoanForm : Form
    {
        private BookController bookController;
        private ReaderController readerController;
        private LoanController loanController;

        private ComboBox cboBooks;
        private ComboBox cboReaders;
        private NumericUpDown nudDays;
        private Button btnIssue;
        private Button btnCancel;

        public LoanForm(BookController bookCtrl, ReaderController readerCtrl, LoanController loanCtrl)
        {
            bookController = bookCtrl;
            readerController = readerCtrl;
            loanController = loanCtrl;

            InitializeComponent();
            LoadBooks();
            LoadReaders();
        }

        private void InitializeComponent()
        {
            this.Text = "Выдача книги";
            this.Size = new Size(450, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblBook = new Label { Text = "Книга:", Location = new Point(20, 20), Size = new Size(80, 25) };
            cboBooks = new ComboBox
            {
                Location = new Point(110, 20),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "DisplayText",
                ValueMember = "Id"
            };

            var lblReader = new Label { Text = "Читатель:", Location = new Point(20, 60), Size = new Size(80, 25) };
            cboReaders = new ComboBox
            {
                Location = new Point(110, 60),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "DisplayText",
                ValueMember = "Id"
            };

            var lblDays = new Label { Text = "Срок (дней):", Location = new Point(20, 100), Size = new Size(80, 25) };
            nudDays = new NumericUpDown
            {
                Location = new Point(110, 100),
                Size = new Size(80, 25),
                Minimum = 1,
                Maximum = 60,
                Value = 14
            };

            var infoLabel = new Label
            {
                Text = "Штраф за просрочку: 10 рублей в день",
                Location = new Point(20, 140),
                Size = new Size(400, 25),
                ForeColor = Color.Red
            };

            btnIssue = new Button
            {
                Text = "Выдать",
                Location = new Point(110, 190),
                Size = new Size(100, 35),
                BackColor = Color.LightGreen
            };
            btnIssue.Click += BtnIssue_Click;

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(230, 190),
                Size = new Size(100, 35),
                BackColor = Color.LightCoral
            };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblBook, cboBooks, lblReader, cboReaders,
                lblDays, nudDays, infoLabel, btnIssue, btnCancel });
        }

        private void LoadBooks()
        {
            var availableBooks = bookController.Books
                .Where(b => b.IsAvailable)
                .Select(b => new { Id = b.Id, DisplayText = $"{b.Title} - {b.Author} (доступно: {b.AvailableCopies})" })
                .ToList();

            cboBooks.DataSource = availableBooks;
            cboBooks.DisplayMember = "DisplayText";
            cboBooks.ValueMember = "Id";
        }

        private void LoadReaders()
        {
            var activeReaders = readerController.Readers
                .Where(r => r.IsActive)
                .Select(r => new { Id = r.Id, DisplayText = $"{r.FullName} (тел: {r.Phone})" })
                .ToList();

            cboReaders.DataSource = activeReaders;
            cboReaders.DisplayMember = "DisplayText";
            cboReaders.ValueMember = "Id";
        }

        private void BtnIssue_Click(object sender, EventArgs e)
        {
            if (cboBooks.SelectedItem == null)
            {
                MessageBox.Show("Выберите книгу!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboReaders.SelectedItem == null)
            {
                MessageBox.Show("Выберите читателя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookId = (int)cboBooks.SelectedValue;
            int readerId = (int)cboReaders.SelectedValue;
            int days = (int)nudDays.Value;

            if (loanController.IssueBook(bookId, readerId, days))
            {
                MessageBox.Show("Книга успешно выдана!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка при выдаче книги!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}