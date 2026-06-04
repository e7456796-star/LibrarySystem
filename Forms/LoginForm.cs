using System;
using System.Drawing;
using System.Windows.Forms;
using LibrarySystem.Controllers;
using LibrarySystem.Services;

namespace LibrarySystem.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
        private Button btnReset;
        private AuthController authController;

        public LoginForm()
        {
            var dataService = new DataService();
            authController = new AuthController(dataService);
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Авторизация - Библиотечная система";
            this.Size = new Size(500, 520);  // Увеличен размер формы
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimumSize = new Size(500, 520);

            // Заголовок
            var lblTitle = new Label
            {
                Text = "Библиотечная система",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(120, 20),
                Size = new Size(260, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Логин
            var lblLogin = new Label
            {
                Text = "Логин:",
                Location = new Point(60, 90),
                Size = new Size(80, 30),
                Font = new Font("Segoe UI", 10)
            };

            txtLogin = new TextBox
            {
                Location = new Point(150, 90),
                Size = new Size(220, 30),
                Font = new Font("Segoe UI", 10)
            };

            // Пароль
            var lblPassword = new Label
            {
                Text = "Пароль:",
                Location = new Point(60, 140),
                Size = new Size(80, 30),
                Font = new Font("Segoe UI", 10)
            };

            txtPassword = new TextBox
            {
                Location = new Point(150, 140),
                Size = new Size(220, 30),
                PasswordChar = '*',
                Font = new Font("Segoe UI", 10)
            };

            // Кнопка входа
            btnLogin = new Button
            {
                Text = "Вход",
                Location = new Point(120, 200),
                Size = new Size(110, 40),
                BackColor = Color.LightGreen,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnLogin.Click += BtnLogin_Click;

            // Кнопка выхода
            btnExit = new Button
            {
                Text = "Выход",
                Location = new Point(260, 200),
                Size = new Size(110, 40),
                BackColor = Color.LightCoral,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnExit.Click += (s, e) => Application.Exit();

            // Панель с подсказками
            var panelInfo = new Panel
            {
                Location = new Point(60, 260),
                Size = new Size(370, 120),
                BackColor = Color.LightYellow,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblInfo = new Label
            {
                Text = "Данные для входа:\n\n" +
                       "admin / admin123 (Администратор)\n" +
                       "librarian / lib123 (Библиотекарь)\n" +
                       "reader / reader123 (Читатель)",
                Location = new Point(15, 10),
                Size = new Size(340, 100),
                Font = new Font("Segoe UI", 9),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelInfo.Controls.Add(lblInfo);

            // Кнопка сброса данных (теперь точно видна)
            btnReset = new Button
            {
                Text = "Сбросить данные",
                Location = new Point(150, 400),
                Size = new Size(180, 35),
                BackColor = Color.LightGray,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DarkRed
            };
            btnReset.Click += BtnReset_Click;

            // Добавляем все элементы
            this.Controls.AddRange(new Control[] {
                lblTitle, lblLogin, txtLogin, lblPassword,
                txtPassword, btnLogin, btnExit, panelInfo, btnReset
            });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            btnLogin.Enabled = false;

            try
            {
                string login = txtLogin.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Введите логин и пароль!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var user = authController.Login(login, password);

                if (user != null)
                {
                    var mainForm = new MainForm(authController, user);
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!\n\n" +
                        "Попробуйте нажать кнопку 'Сбросить данные'",
                        "Ошибка входа",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            try
            {
                var dataService = new DataService();
                dataService.InitializeSampleData();
                authController = new AuthController(dataService);

                MessageBox.Show("Данные успешно сброшены!\n\n" +
                    "Теперь можно войти с учетными данными:\n" +
                    "admin / admin123\n" +
                    "librarian / lib123\n" +
                    "reader / reader123",
                    "Сброс данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtLogin.Clear();
                txtPassword.Clear();
                txtLogin.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сброса данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}