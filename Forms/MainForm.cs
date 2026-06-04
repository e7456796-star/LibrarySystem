using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibrarySystem.Controllers;
using LibrarySystem.Models;
using LibrarySystem.Services;
using Timer = System.Windows.Forms.Timer;

namespace LibrarySystem.Forms
{
    public class MainForm : Form
    {
        private BookController bookController;
        private ReaderController readerController;
        private LoanController loanController;
        private AuthController authController;
        private DataService dataService;
        private User currentUser;

        private TabControl tabControl;
        private DataGridView booksGrid;
        private DataGridView readersGrid;
        private DataGridView loansGrid;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private Timer autoSaveTimer;
        private bool isDirty = false;

        private TextBox txtBookSearch;
        private ToolStrip toolStrip;
        private ToolStripButton btnAdd;
        private ToolStripButton btnEdit;
        private ToolStripButton btnDelete;

        public MainForm(AuthController auth, User user)
        {
            authController = auth;
            currentUser = user;
            dataService = new DataService();

            InitializeControllers();
            InitializeComponent();
            SetupUI();
            SetupEvents();
            SetupAutoSave();
            UpdateUIForRole(currentUser.Role);

            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = $"Библиотечная система - {currentUser?.Login} ({GetRoleName(currentUser?.Role)})";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(800, 500);
        }

        private string GetRoleName(UserRole? role)
        {
            switch (role)
            {
                case UserRole.Admin: return "Администратор";
                case UserRole.Librarian: return "Библиотекарь";
                case UserRole.Reader: return "Читатель";
                default: return "Гость";
            }
        }

        private void InitializeControllers()
        {
            bookController = new BookController(dataService);
            readerController = new ReaderController(dataService);
            loanController = new LoanController(dataService, bookController, readerController);

            bookController.DataChanged += (s, e) => { isDirty = true; UpdateStatus("Данные изменены"); };
            readerController.DataChanged += (s, e) => { isDirty = true; UpdateStatus("Данные изменены"); };
            loanController.DataChanged += (s, e) => { isDirty = true; UpdateStatus("Данные изменены"); };

            bookController.StatusChanged += (s, msg) => UpdateStatus(msg);
            readerController.StatusChanged += (s, msg) => UpdateStatus(msg);
            loanController.StatusChanged += (s, msg) => UpdateStatus(msg);
        }
        private void ExportAllBooksToExcel()
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Excel файлы (*.xlsx)|*.xlsx";
                saveDialog.FileName = $"Все_книги_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    var form = new ReportsForm(bookController, readerController, loanController, "all_books");
                    // Сохраняем через рефлексию или вызываем экспорт напрямую
                }
            }
        }
        private void SetupUI()
        {
            // MenuStrip
            var menuStrip = new MenuStrip();

            var fileMenu = new ToolStripMenuItem("Файл");
            var exitItem = new ToolStripMenuItem("Выход", null, (s, e) => this.Close());
            exitItem.ShortcutKeys = Keys.Alt | Keys.F4;
            fileMenu.DropDownItems.Add(exitItem);

            var reportsMenu = new ToolStripMenuItem("Отчеты");
            var exportMenu = new ToolStripMenuItem("Экспорт");
            exportMenu.DropDownItems.Add(new ToolStripMenuItem("Экспорт всех книг в Excel", null, (s, e) => ExportAllBooksToExcel()));
            reportsMenu.DropDownItems.Add(exportMenu);


            var booksReportMenu = new ToolStripMenuItem("Книги");
            booksReportMenu.DropDownItems.Add(new ToolStripMenuItem("Все книги", null, (s, e) => ShowAllBooksReport()));
            booksReportMenu.DropDownItems.Add(new ToolStripMenuItem("Книги в наличии", null, (s, e) => ShowAvailableBooksReport()));
            booksReportMenu.DropDownItems.Add(new ToolStripMenuItem("Популярные книги", null, (s, e) => ShowPopularBooksReport()));

            var readersReportMenu = new ToolStripMenuItem("Читатели");
            readersReportMenu.DropDownItems.Add(new ToolStripMenuItem("Все читатели", null, (s, e) => ShowAllReadersReport()));
            readersReportMenu.DropDownItems.Add(new ToolStripMenuItem("Должники", null, (s, e) => ShowDebtorsReport()));

            var loansReportMenu = new ToolStripMenuItem("Выдачи");
            loansReportMenu.DropDownItems.Add(new ToolStripMenuItem("Активные выдачи", null, (s, e) => ShowActiveLoansReport()));
            loansReportMenu.DropDownItems.Add(new ToolStripMenuItem("Просроченные книги", null, (s, e) => ShowOverdueReport()));

            reportsMenu.DropDownItems.AddRange(new ToolStripItem[] { booksReportMenu, readersReportMenu, loansReportMenu });

            var helpMenu = new ToolStripMenuItem("Справка");
            var aboutItem = new ToolStripMenuItem("О программе", null, (s, e) => ShowAbout());
            helpMenu.DropDownItems.Add(aboutItem);

            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, reportsMenu, helpMenu });

            // ToolStrip
            toolStrip = new ToolStrip();
            btnAdd = new ToolStripButton(" Добавить", null, (s, e) => AddCurrentTabItem());
            btnEdit = new ToolStripButton(" Редактировать", null, (s, e) => EditCurrentTabItem());
            btnDelete = new ToolStripButton(" Удалить", null, (s, e) => DeleteCurrentTabItem());
            var btnRefresh = new ToolStripButton(" Обновить", null, (s, e) => RefreshData());
            toolStrip.Items.AddRange(new ToolStripItem[] { btnAdd, btnEdit, btnDelete, new ToolStripSeparator(), btnRefresh });

            // Настройка прав доступа для читателя
            if (currentUser.Role == UserRole.Reader)
            {
                btnAdd.Enabled = false;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                btnAdd.ToolTipText = "Доступ запрещен для читателей";
                btnEdit.ToolTipText = "Доступ запрещен для читателей";
                btnDelete.ToolTipText = "Доступ запрещен для читателей";
            }

            // StatusStrip
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel("Готов");
            statusLabel.Spring = true;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusStrip.Items.Add(statusLabel);

            // TabControl
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            // Вкладка Книги
            var booksTab = new TabPage("Книги");
            var booksPanel = new Panel { Dock = DockStyle.Fill };
            var booksSearchPanel = new Panel { Height = 45, Dock = DockStyle.Top, Padding = new Padding(5) };

            txtBookSearch = new TextBox { Location = new Point(10, 10), Size = new Size(200, 25) };
            var btnBookSearch = new Button { Text = "Поиск", Location = new Point(220, 8), Size = new Size(80, 30), BackColor = Color.LightBlue };
            btnBookSearch.Click += (s, e) => SearchBooks();

            booksSearchPanel.Controls.AddRange(new Control[] { txtBookSearch, btnBookSearch });

            booksGrid = CreateDataGridView();
            SetupBooksGrid();

            booksPanel.Controls.Add(booksGrid);
            booksPanel.Controls.Add(booksSearchPanel);
            booksTab.Controls.Add(booksPanel);
            tabControl.TabPages.Add(booksTab);

            // Вкладка Читатели
            var readersTab = new TabPage("Читатели");
            readersGrid = CreateDataGridView();
            SetupReadersGrid();
            readersTab.Controls.Add(readersGrid);
            tabControl.TabPages.Add(readersTab);

            // Вкладка Выдачи - для читателя отключаем
            var loansTab = new TabPage("Выдача книг");
            loansGrid = CreateDataGridView();
            SetupLoansGrid();
            loansTab.Controls.Add(loansGrid);
            tabControl.TabPages.Add(loansTab);

            // Если читатель - отключаем вкладку выдачи
            if (currentUser.Role == UserRole.Reader)
            {
                loansTab.Enabled = false;
                loansTab.ToolTipText = "Доступ запрещен для читателей";
            }

            // Добавляем элементы
            this.Controls.Add(statusStrip);
            this.Controls.Add(tabControl);
            this.Controls.Add(toolStrip);
            this.Controls.Add(menuStrip);
        }

        private DataGridView CreateDataGridView()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
        }
        private void ShowBookForm(int? id)
        {
            var form = new BookForm(bookController, id, currentUser.Role);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void ShowReaderForm(int? id)
        {
            var form = new ReaderForm(readerController, id, currentUser.Role);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void EditBook(Book book)
        {
            var form = new BookForm(bookController, book.Id, currentUser.Role);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void EditReader(Reader reader)
        {
            var form = new ReaderForm(readerController, reader.Id, currentUser.Role);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }
        private void SetupBooksGrid()
        {
            booksGrid.DataSource = bookController.Books;

            if (booksGrid.Columns.Contains("Id"))
                booksGrid.Columns["Id"].HeaderText = "ID";
            if (booksGrid.Columns.Contains("Title"))
                booksGrid.Columns["Title"].HeaderText = "Название";
            if (booksGrid.Columns.Contains("Author"))
                booksGrid.Columns["Author"].HeaderText = "Автор";
            if (booksGrid.Columns.Contains("Genre"))
                booksGrid.Columns["Genre"].HeaderText = "Жанр";
            if (booksGrid.Columns.Contains("Year"))
                booksGrid.Columns["Year"].HeaderText = "Год";
            if (booksGrid.Columns.Contains("AvailableCopies"))
                booksGrid.Columns["AvailableCopies"].HeaderText = "В наличии";
            if (booksGrid.Columns.Contains("TotalCopies"))
                booksGrid.Columns["TotalCopies"].HeaderText = "Всего";

            // Для читателя отключаем двойной клик (редактирование)
            if (currentUser.Role == UserRole.Reader)
            {
                booksGrid.CellDoubleClick += (s, e) =>
                {
                    MessageBox.Show("У вас нет прав на редактирование!", "Доступ запрещен",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                };
            }
            else
            {
                booksGrid.CellDoubleClick += (s, e) =>
                {
                    if (e.RowIndex >= 0 && booksGrid.Rows[e.RowIndex].DataBoundItem != null)
                    {
                        var book = booksGrid.Rows[e.RowIndex].DataBoundItem as Book;
                        if (book != null) EditBook(book);
                    }
                };
            }
        }

        private void SetupReadersGrid()
        {
            readersGrid.DataSource = readerController.Readers;

            if (readersGrid.Columns.Contains("FullName"))
                readersGrid.Columns["FullName"].HeaderText = "ФИО";
            if (readersGrid.Columns.Contains("Phone"))
                readersGrid.Columns["Phone"].HeaderText = "Телефон";
            if (readersGrid.Columns.Contains("Email"))
                readersGrid.Columns["Email"].HeaderText = "Email";
            if (readersGrid.Columns.Contains("TotalDebt"))
                readersGrid.Columns["TotalDebt"].HeaderText = "Задолженность";

            // Для читателя отключаем двойной клик (редактирование)
            if (currentUser.Role == UserRole.Reader)
            {
                readersGrid.CellDoubleClick += (s, e) =>
                {
                    MessageBox.Show("У вас нет прав на редактирование!", "Доступ запрещен",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                };
            }
            else
            {
                readersGrid.CellDoubleClick += (s, e) =>
                {
                    if (e.RowIndex >= 0 && readersGrid.Rows[e.RowIndex].DataBoundItem != null)
                    {
                        var reader = readersGrid.Rows[e.RowIndex].DataBoundItem as Reader;
                        if (reader != null) EditReader(reader);
                    }
                };
            }
        }

        private void SetupLoansGrid()
        {
            RefreshLoansGrid();

            // Только для администратора и библиотекаря - редактирование выдач
            if (currentUser.Role != UserRole.Reader)
            {
                loansGrid.CellDoubleClick += (s, e) =>
                {
                    if (e.RowIndex >= 0)
                    {
                        EditSelectedLoan();
                    }
                };
            }
        }

        private void EditSelectedLoan()
        {
            // Проверка прав
            if (currentUser.Role == UserRole.Reader)
            {
                MessageBox.Show("У вас нет прав на редактирование выдач!", "Доступ запрещен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (loansGrid.SelectedRows.Count == 0) return;

            var row = loansGrid.SelectedRows[0];
            int loanId = -1;

            if (row.Cells["Id"] != null && row.Cells["Id"].Value != null)
            {
                loanId = (int)row.Cells["Id"].Value;
            }

            if (loanId > 0)
            {
                var loan = loanController.Loans.FirstOrDefault(l => l.Id == loanId);
                if (loan != null)
                {
                    var form = new EditLoanForm(loanController, bookController, readerController, loan);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        RefreshData();
                    }
                }
            }
        }

        private void RefreshLoansGrid()
        {
            var loansWithInfo = loanController.Loans.Select(l => new
            {
                Id = l.Id,
                Книга = bookController.Books.FirstOrDefault(b => b.Id == l.BookId)?.Title ?? "Не найдена",
                Читатель = readerController.Readers.FirstOrDefault(r => r.Id == l.ReaderId)?.FullName ?? "Не найден",
                ДатаВыдачи = l.LoanDate.ToShortDateString(),
                СрокВозврата = l.DueDate.ToShortDateString(),
                ДатаВозврата = l.ReturnDate?.ToShortDateString() ?? "Не возвращена",
                Возвращена = l.IsReturned ? "Да" : "Нет",
                Штраф = l.Fine,
                Просрочка = l.IsOverdue ? $"{l.DaysOverdue} дней" : "Нет"
            }).ToList();

            loansGrid.DataSource = loansWithInfo;
        }

        private void SearchBooks()
        {
            string searchText = txtBookSearch?.Text ?? "";
            var results = bookController.SearchBooks(searchText, null, null);
            booksGrid.DataSource = results;
            UpdateStatus($"Найдено книг: {results.Count}");
        }

        private void SetupEvents()
        {
            this.FormClosing += async (s, e) => await MainForm_FormClosing(s, e);
            txtBookSearch.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) SearchBooks(); };
        }

        private void SetupAutoSave()
        {
            autoSaveTimer = new Timer();
            autoSaveTimer.Interval = 300000;
            autoSaveTimer.Tick += async (s, e) => await AutoSaveTimer_Tick(s, e);
            autoSaveTimer.Start();
        }

        private void LoadData()
        {
            try
            {
                UpdateStatus("Загрузка данных...");
                bookController.LoadData();
                readerController.LoadData();
                loanController.LoadData();
                RefreshData();
                UpdateStatus($"Загружено: книг {bookController.Books.Count}, читателей {readerController.Readers.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshData()
        {
            booksGrid?.Refresh();
            readersGrid?.Refresh();
            RefreshLoansGrid();
        }

        private void UpdateStatus(string message)
        {
            if (statusLabel != null && !statusLabel.IsDisposed)
            {
                statusLabel.Text = message;
            }
        }

        private async Task SaveDataAsync()
        {
            await Task.Run(() =>
            {
                dataService.SaveBooks(bookController.Books.ToList());
                dataService.SaveReaders(readerController.Readers.ToList());
                dataService.SaveLoans(loanController.Loans.ToList());
            });
            isDirty = false;
            UpdateStatus("Данные сохранены");
        }

        private async Task AutoSaveTimer_Tick(object sender, EventArgs e)
        {
            if (isDirty)
            {
                await SaveDataAsync();
            }
        }

        private void AddCurrentTabItem()
        {
            // Проверка прав для читателя
            if (currentUser.Role == UserRole.Reader)
            {
                MessageBox.Show("У вас нет прав на добавление данных!", "Доступ запрещен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            switch (tabControl.SelectedIndex)
            {
                case 0: ShowBookForm(null); break;
                case 1: ShowReaderForm(null); break;
                case 2: ShowLoanForm(); break;
            }
        }

        private void EditCurrentTabItem()
        {
            // Проверка прав для читателя
            if (currentUser.Role == UserRole.Reader)
            {
                MessageBox.Show("У вас нет прав на редактирование!", "Доступ запрещен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            switch (tabControl.SelectedIndex)
            {
                case 0:
                    if (booksGrid.SelectedRows.Count > 0 && booksGrid.SelectedRows[0].DataBoundItem != null)
                    {
                        var book = booksGrid.SelectedRows[0].DataBoundItem as Book;
                        if (book != null) EditBook(book);
                    }
                    else
                    {
                        MessageBox.Show("Выберите книгу для редактирования!", "Внимание",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    break;
                case 1:
                    if (readersGrid.SelectedRows.Count > 0 && readersGrid.SelectedRows[0].DataBoundItem != null)
                    {
                        var reader = readersGrid.SelectedRows[0].DataBoundItem as Reader;
                        if (reader != null) EditReader(reader);
                    }
                    else
                    {
                        MessageBox.Show("Выберите читателя для редактирования!", "Внимание",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    break;
                case 2:
                    EditSelectedLoan();
                    break;
            }
        }

        private void DeleteCurrentTabItem()
        {
            // Проверка прав для читателя и библиотекаря (только админ может удалять)
            if (currentUser.Role != UserRole.Admin)
            {
                MessageBox.Show("У вас нет прав на удаление данных! Только администратор может удалять записи.",
                    "Доступ запрещен",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранный элемент? Это действие нельзя отменить!",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                switch (tabControl.SelectedIndex)
                {
                    case 0:
                        if (booksGrid.SelectedRows.Count > 0 && booksGrid.SelectedRows[0].DataBoundItem != null)
                        {
                            var book = booksGrid.SelectedRows[0].DataBoundItem as Book;
                            if (book != null) bookController.DeleteBook(book.Id);
                        }
                        break;
                    case 1:
                        if (readersGrid.SelectedRows.Count > 0 && readersGrid.SelectedRows[0].DataBoundItem != null)
                        {
                            var reader = readersGrid.SelectedRows[0].DataBoundItem as Reader;
                            if (reader != null) readerController.DeleteReader(reader.Id);
                        }
                        break;
                }
                RefreshData();
            }
        }

      

        private void ShowLoanForm()
        {
            // Проверка прав для читателя
            if (currentUser.Role == UserRole.Reader)
            {
                MessageBox.Show("У вас нет прав на выдачу книг!", "Доступ запрещен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var form = new LoanForm(bookController, readerController, loanController);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

       

       

        // Методы для отчетов (доступны всем)
        private void ShowAllBooksReport()
        {
            var form = new ReportsForm(bookController, readerController, loanController, "all_books");
            form.ShowDialog();
        }

        private void ShowAvailableBooksReport()
        {
            var form = new ReportsForm(bookController, readerController, loanController, "available_books");
            form.ShowDialog();
        }

        private void ShowPopularBooksReport()
        {
            var form = new ReportsForm(bookController, readerController, loanController, "popular_books");
            form.ShowDialog();
        }

        private void ShowAllReadersReport()
        {
            var form = new ReportsForm(bookController, readerController, loanController, "readers");
            form.ShowDialog();
        }

        private void ShowDebtorsReport()
        {
            var form = new ReportsForm(bookController, readerController, loanController, "debtors");
            form.ShowDialog();
        }

        private void ShowActiveLoansReport()
        {
            var form = new ReportsForm(bookController, readerController, loanController, "active_loans");
            form.ShowDialog();
        }

        private void ShowOverdueReport()
        {
            var form = new ReportsForm(bookController, readerController, loanController, "overdue");
            form.ShowDialog();
        }

        private void ShowAbout()
        {
            MessageBox.Show($"Библиотечная система\nВерсия 2.0\n\n" +
                $"Пользователь: {currentUser.Login}\n" +
                $"Роль: {GetRoleName(currentUser.Role)}\n\n" +
                $"© 2024",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void UpdateUIForRole(UserRole role)
        {
            // Дополнительная настройка интерфейса в зависимости от роли
            if (role == UserRole.Reader)
            {
                // Для читателя отключаем вкладку выдачи
                if (tabControl.TabPages.Count > 2)
                {
                    tabControl.TabPages[2].Enabled = false;
                }
            }
        }

        private async Task MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isDirty)
            {
                var result = MessageBox.Show("Сохранить изменения перед выходом?", "Выход",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    await SaveDataAsync();
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }

            autoSaveTimer?.Stop();
            Logger.LogInfo($"Приложение закрыто пользователем {currentUser?.Login}");
        }
    }
}