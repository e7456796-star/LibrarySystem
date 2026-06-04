using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibrarySystem.Controllers;
using LibrarySystem.Models;

namespace LibrarySystem.Forms
{
    public class EditLoanForm : Form
    {
        private LoanController loanController;
        private BookController bookController;
        private ReaderController readerController;
        private Loan loan;

        private ComboBox cboBooks;
        private ComboBox cboReaders;
        private DateTimePicker dtpLoanDate;
        private DateTimePicker dtpDueDate;
        private DateTimePicker dtpReturnDate;
        private CheckBox chkIsReturned;
        private NumericUpDown nudFine;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;
        private Label lblFineInfo;

        public EditLoanForm(LoanController loanCtrl, BookController bookCtrl, ReaderController readerCtrl, Loan loanToEdit)
        {
            loanController = loanCtrl;
            bookController = bookCtrl;
            readerController = readerCtrl;
            loan = loanToEdit;

            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Редактирование выдачи книги";
            this.Size = new Size(500, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblBook = new Label { Text = "Книга:", Location = new Point(20, 20), Size = new Size(80, 25) };
            cboBooks = new ComboBox
            {
                Location = new Point(110, 20),
                Size = new Size(340, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "DisplayText",
                ValueMember = "Id"
            };

            var lblReader = new Label { Text = "Читатель:", Location = new Point(20, 55), Size = new Size(80, 25) };
            cboReaders = new ComboBox
            {
                Location = new Point(110, 55),
                Size = new Size(340, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "DisplayText",
                ValueMember = "Id"
            };

            var lblLoanDate = new Label { Text = "Дата выдачи:", Location = new Point(20, 90), Size = new Size(80, 25) };
            dtpLoanDate = new DateTimePicker
            {
                Location = new Point(110, 90),
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short
            };

            var lblDueDate = new Label { Text = "Срок возврата:", Location = new Point(20, 125), Size = new Size(80, 25) };
            dtpDueDate = new DateTimePicker
            {
                Location = new Point(110, 125),
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short
            };

            var lblReturnDate = new Label { Text = "Дата возврата:", Location = new Point(20, 160), Size = new Size(80, 25) };
            dtpReturnDate = new DateTimePicker
            {
                Location = new Point(110, 160),
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short,
                ShowCheckBox = true,
                Checked = false
            };
            dtpReturnDate.ValueChanged += (s, e) => CalculateFine();

            chkIsReturned = new CheckBox
            {
                Text = "Книга возвращена",
                Location = new Point(110, 195),
                Size = new Size(150, 25)
            };
            chkIsReturned.CheckedChanged += ChkIsReturned_CheckedChanged;

            var lblFine = new Label { Text = "Штраф (руб.):", Location = new Point(20, 230), Size = new Size(80, 25) };
            nudFine = new NumericUpDown
            {
                Location = new Point(110, 230),
                Size = new Size(100, 25),
                Minimum = 0,
                Maximum = 10000,
                DecimalPlaces = 0
            };

            lblFineInfo = new Label
            {
                Text = "Штраф рассчитывается автоматически: 10 руб/день просрочки",
                Location = new Point(20, 260),
                Size = new Size(440, 30),
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 8, FontStyle.Italic)
            };

            var lblNotes = new Label { Text = "Заметки:", Location = new Point(20, 300), Size = new Size(80, 25) };
            txtNotes = new TextBox
            {
                Location = new Point(110, 300),
                Size = new Size(340, 60),
                Multiline = true
            };

            btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(140, 390),
                Size = new Size(100, 35),
                BackColor = Color.LightGreen
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(260, 390),
                Size = new Size(100, 35),
                BackColor = Color.LightCoral
            };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblBook, cboBooks, lblReader, cboReaders,
                lblLoanDate, dtpLoanDate, lblDueDate, dtpDueDate,
                lblReturnDate, dtpReturnDate, chkIsReturned,
                lblFine, nudFine, lblFineInfo, lblNotes, txtNotes,
                btnSave, btnCancel
            });
        }

        private void LoadData()
        {
            var books = bookController.Books.Select(b => new { Id = b.Id, DisplayText = $"{b.Title} - {b.Author}" }).ToList();
            cboBooks.DataSource = books;
            cboBooks.SelectedValue = loan.BookId;

            var readers = readerController.Readers.Select(r => new { Id = r.Id, DisplayText = $"{r.FullName} (тел: {r.Phone})" }).ToList();
            cboReaders.DataSource = readers;
            cboReaders.SelectedValue = loan.ReaderId;

            dtpLoanDate.Value = loan.LoanDate;
            dtpDueDate.Value = loan.DueDate;

            if (loan.ReturnDate.HasValue)
            {
                dtpReturnDate.Value = loan.ReturnDate.Value;
                dtpReturnDate.Checked = true;
            }

            chkIsReturned.Checked = loan.IsReturned;
            nudFine.Value = loan.Fine;
            txtNotes.Text = loan.Notes;

            if (loan.IsReturned)
            {
                cboBooks.Enabled = false;
                cboReaders.Enabled = false;
                dtpLoanDate.Enabled = false;
            }
        }

        private void ChkIsReturned_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIsReturned.Checked)
            {
                dtpReturnDate.Checked = true;
                dtpReturnDate.Value = DateTime.Now;
                dtpReturnDate.Enabled = true;
                CalculateFine();
            }
            else
            {
                dtpReturnDate.Checked = false;
                dtpReturnDate.Enabled = false;
                nudFine.Value = 0;
                lblFineInfo.Text = "Книга не возвращена";
                lblFineInfo.ForeColor = Color.Gray;
            }
        }

        private void CalculateFine()
        {
            if (dtpReturnDate.Checked && dtpReturnDate.Value > dtpDueDate.Value)
            {
                int daysOverdue = (dtpReturnDate.Value - dtpDueDate.Value).Days;
                decimal fine = daysOverdue * 10;
                nudFine.Value = fine;
                lblFineInfo.Text = $"Просрочка: {daysOverdue} дней. Штраф: {fine:C}";
                lblFineInfo.ForeColor = Color.Red;
            }
            else
            {
                nudFine.Value = 0;
                lblFineInfo.Text = "Нет просрочки. Штраф не начислен.";
                lblFineInfo.ForeColor = Color.Green;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                loan.BookId = (int)cboBooks.SelectedValue;
                loan.ReaderId = (int)cboReaders.SelectedValue;
                loan.LoanDate = dtpLoanDate.Value;
                loan.DueDate = dtpDueDate.Value;

                if (chkIsReturned.Checked)
                {
                    loan.ReturnDate = dtpReturnDate.Value;
                    loan.IsReturned = true;
                    loan.Fine = nudFine.Value;
                }
                else
                {
                    loan.ReturnDate = null;
                    loan.IsReturned = false;
                    loan.Fine = 0;
                }

                loan.Notes = txtNotes.Text;
                loanController.UpdateLoan(loan);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}