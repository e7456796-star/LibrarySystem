using LibrarySystem.Controllers;
using LibrarySystem.Models;

using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace LibrarySystem.Forms
{
    public class ReportsForm : Form
    {
        private BookController bookController;
        private ReaderController readerController;
        private LoanController loanController;
        private string reportType;
        private DataGridView dgvReport;

        public ReportsForm(BookController books, ReaderController readers, LoanController loans, string type)
        {
            bookController = books;
            readerController = readers;
            loanController = loans;
            reportType = type;

            

            InitializeComponent();
            LoadReport();
        }

        private void InitializeComponent()
        {
            this.Text = "Отчет";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(600, 400);

            dgvReport = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            var bottomPanel = new Panel
            {
                Height = 50,
                Dock = DockStyle.Bottom,
                BackColor = Color.LightGray
            };

            var btnExportExcel = new Button
            {
                Text = "Экспорт в Excel",
                Location = new Point(10, 10),
                Size = new Size(120, 30),
                BackColor = Color.LightGreen
            };
            btnExportExcel.Click += BtnExportExcel_Click;

            var btnExportCsv = new Button
            {
                Text = "Экспорт в CSV",
                Location = new Point(140, 10),
                Size = new Size(100, 30),
                BackColor = Color.LightBlue
            };
            btnExportCsv.Click += BtnExportCsv_Click;

            var btnClose = new Button
            {
                Text = "Закрыть",
                Location = new Point(780, 10),
                Size = new Size(100, 30),
                BackColor = Color.LightCoral
            };
            btnClose.Click += (s, e) => this.Close();

            bottomPanel.Controls.AddRange(new Control[] { btnExportExcel, btnExportCsv, btnClose });

            this.Controls.Add(dgvReport);
            this.Controls.Add(bottomPanel);
        }

        private void LoadReport()
        {
            switch (reportType)
            {
                case "available_books":
                    LoadAvailableBooksReport();
                    break;
                case "debtors":
                    LoadDebtorsReport();
                    break;
                case "popular_books":
                    LoadPopularBooksReport();
                    break;
                case "all_books":
                    LoadAllBooksReport();
                    break;
                case "active_loans":
                    LoadActiveLoansReport();
                    break;
                case "overdue":
                    LoadOverdueReport();
                    break;
                case "readers":
                    LoadAllReadersReport();
                    break;
                default:
                    LoadAvailableBooksReport();
                    break;
            }
        }

        private void LoadAvailableBooksReport()
        {
            this.Text = "Отчет: Книги в наличии";
            var availableBooks = bookController.Books.Where(b => b.IsAvailable).ToList();

            var dt = new System.Data.DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Название", typeof(string));
            dt.Columns.Add("Автор", typeof(string));
            dt.Columns.Add("Год", typeof(int));
            dt.Columns.Add("Жанр", typeof(string));
            dt.Columns.Add("В наличии", typeof(int));
            dt.Columns.Add("Всего", typeof(int));

            foreach (var book in availableBooks)
            {
                dt.Rows.Add(book.Id, book.Title, book.Author, book.Year,
                    book.Genre.ToString(), book.AvailableCopies, book.TotalCopies);
            }

            dgvReport.DataSource = dt;
        }

        private void LoadDebtorsReport()
        {
            this.Text = "Отчет: Должники";
            var debtors = readerController.Readers.Where(r => r.TotalDebt > 0).ToList();

            var dt = new System.Data.DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("ФИО", typeof(string));
            dt.Columns.Add("Телефон", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("Задолженность", typeof(decimal));
            dt.Columns.Add("Дата регистрации", typeof(string));

            foreach (var reader in debtors)
            {
                dt.Rows.Add(reader.Id, reader.FullName, reader.Phone, reader.Email,
                    reader.TotalDebt, reader.RegistrationDate.ToShortDateString());
            }

            dgvReport.DataSource = dt;
        }

        private void LoadPopularBooksReport()
        {
            this.Text = "Отчет: Популярные книги (Топ-10)";
            var popular = loanController.GetMostPopularBooks(10);

            var dt = new System.Data.DataTable();
            dt.Columns.Add("Место", typeof(int));
            dt.Columns.Add("Название", typeof(string));
            dt.Columns.Add("Автор", typeof(string));
            dt.Columns.Add("Количество выдач", typeof(int));

            int place = 1;
            foreach (var item in popular)
            {
                dt.Rows.Add(place++, item.Book.Title, item.Book.Author, item.Count);
            }

            dgvReport.DataSource = dt;
        }

        private void LoadAllBooksReport()
        {
            this.Text = "Отчет: Все книги";

            var dt = new System.Data.DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Название", typeof(string));
            dt.Columns.Add("Автор", typeof(string));
            dt.Columns.Add("ISBN", typeof(string));
            dt.Columns.Add("Год", typeof(int));
            dt.Columns.Add("Жанр", typeof(string));
            dt.Columns.Add("Издательство", typeof(string));
            dt.Columns.Add("Страниц", typeof(int));
            dt.Columns.Add("В наличии", typeof(int));
            dt.Columns.Add("Всего", typeof(int));

            foreach (var book in bookController.Books)
            {
                dt.Rows.Add(book.Id, book.Title, book.Author, book.ISBN, book.Year,
                    book.Genre.ToString(), book.Publisher, book.Pages,
                    book.AvailableCopies, book.TotalCopies);
            }

            dgvReport.DataSource = dt;
        }

        private void LoadActiveLoansReport()
        {
            this.Text = "Отчет: Активные выдачи";
            var activeLoans = loanController.GetActiveLoans();

            var dt = new System.Data.DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Книга", typeof(string));
            dt.Columns.Add("Читатель", typeof(string));
            dt.Columns.Add("Дата выдачи", typeof(string));
            dt.Columns.Add("Срок возврата", typeof(string));
            dt.Columns.Add("Просрочка", typeof(string));

            foreach (var loan in activeLoans)
            {
                var book = bookController.Books.FirstOrDefault(b => b.Id == loan.BookId);
                var reader = readerController.Readers.FirstOrDefault(r => r.Id == loan.ReaderId);
                dt.Rows.Add(loan.Id, book?.Title ?? "Не найдена", reader?.FullName ?? "Не найден",
                    loan.LoanDate.ToShortDateString(), loan.DueDate.ToShortDateString(),
                    loan.IsOverdue ? $"{loan.DaysOverdue} дней" : "Нет");
            }

            dgvReport.DataSource = dt;
        }

        private void LoadOverdueReport()
        {
            this.Text = "Отчет: Просроченные книги";
            var overdue = loanController.GetOverdueLoans();

            var dt = new System.Data.DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Книга", typeof(string));
            dt.Columns.Add("Читатель", typeof(string));
            dt.Columns.Add("Телефон", typeof(string));
            dt.Columns.Add("Дата выдачи", typeof(string));
            dt.Columns.Add("Просрочка (дней)", typeof(int));
            dt.Columns.Add("Штраф", typeof(decimal));

            foreach (var loan in overdue)
            {
                var book = bookController.Books.FirstOrDefault(b => b.Id == loan.BookId);
                var reader = readerController.Readers.FirstOrDefault(r => r.Id == loan.ReaderId);
                dt.Rows.Add(loan.Id, book?.Title ?? "Не найдена", reader?.FullName ?? "Не найден",
                    reader?.Phone ?? "", loan.LoanDate.ToShortDateString(),
                    loan.DaysOverdue, loan.CalculateFine());
            }

            dgvReport.DataSource = dt;
        }

        private void LoadAllReadersReport()
        {
            this.Text = "Отчет: Все читатели";

            var dt = new System.Data.DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("ФИО", typeof(string));
            dt.Columns.Add("Телефон", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("Адрес", typeof(string));
            dt.Columns.Add("Дата регистрации", typeof(string));
            dt.Columns.Add("Задолженность", typeof(decimal));

            foreach (var reader in readerController.Readers)
            {
                dt.Rows.Add(reader.Id, reader.FullName, reader.Phone, reader.Email,
                    reader.Address, reader.RegistrationDate.ToShortDateString(), reader.TotalDebt);
            }

            dgvReport.DataSource = dt;
        }

        /// <summary>
        /// Экспорт отчета в Excel
        /// </summary>
        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Excel файлы (*.xlsx)|*.xlsx";
                saveDialog.FileName = $"{this.Text.Replace("Отчет: ", "").Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportToExcel(saveDialog.FileName);
                        MessageBox.Show($"Отчет успешно экспортирован!\n{saveDialog.FileName}",
                            "Экспорт в Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Экспорт отчета в CSV
        /// </summary>
        private void BtnExportCsv_Click(object sender, EventArgs e)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv";
                saveDialog.FileName = $"{this.Text.Replace("Отчет: ", "").Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportToCsv(saveDialog.FileName);
                        MessageBox.Show($"Отчет успешно экспортирован в CSV!\n{saveDialog.FileName}",
                            "Экспорт в CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Экспорт в Excel с использованием EPPlus
        /// </summary>
        private void ExportToExcel(string filePath)
        {
            var dt = dgvReport.DataSource as System.Data.DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Отчет");

                // Заголовки
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    worksheet.Cell(1, i + 1).Value = dt.Columns[i].ColumnName;
                    worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                }

                // Данные
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        worksheet.Cell(i + 2, j + 1).Value = dt.Rows[i][j]?.ToString() ?? "";
                    }
                }

                // Автоширина
                worksheet.Columns().AdjustToContents();

                workbook.SaveAs(filePath);
            }
        }

        /// <summary>
        /// Экспорт в CSV
        /// </summary>
        private void ExportToCsv(string filePath)
        {
            var dt = dgvReport.DataSource as System.Data.DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                // Заголовки
                var headers = new System.Collections.Generic.List<string>();
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    headers.Add($"\"{dt.Columns[i].ColumnName}\"");
                }
                writer.WriteLine(string.Join(";", headers));

                // Данные
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    var values = new System.Collections.Generic.List<string>();
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        string value = dt.Rows[i][j]?.ToString() ?? "";
                        value = value.Replace("\"", "\"\"");
                        values.Add($"\"{value}\"");
                    }
                    writer.WriteLine(string.Join(";", values));
                }
            }
        }
    }
}