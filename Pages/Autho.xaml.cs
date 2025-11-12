using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using UI_Design_Practice_3.Models;
using UI_Design_Practice_3.Services;

namespace UI_Design_Practice_3.Pages
{
    public partial class Autho : Page
    {
        private int failedAttempts = 0;
        private string currentCaptcha = "";
        private DispatcherTimer lockTimer;
        private int lockTimeRemaining = 0;

        public Autho()
        {
            InitializeComponent();
            GenerateNewCaptcha();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (lockTimeRemaining > 0)
            {
                ShowError($"Вход заблокирован. Подождите {lockTimeRemaining} сек.");
                return;
            }

            string login = txtLogin.Text.Trim();
            string password = GetPasswordText();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Заполните все поля!");
                return;
            }

            // Проверка капчи после первой неудачной попытки
            if (failedAttempts > 0)
            {
                if (string.IsNullOrEmpty(txtCaptchaInput.Text) || 
                    txtCaptchaInput.Text.ToUpper() != currentCaptcha.ToUpper())
                {
                    ShowError("Неверно введена капча!");
                    GenerateNewCaptcha();
                    txtCaptchaInput.Clear();
                    return;
                }
            }

            // Проверка пользователя в базе данных
            try
            {
                using (var context = new RuleEntities())
                {
                    string hashedPassword = Hash.HashPassword(password);
                    var user = context.Users.Include("Role")
                        .FirstOrDefault(u => u.UserLogin == login && u.UserPassword == hashedPassword);

                    if (user != null)
                    {
                        // Успешная авторизация
                        failedAttempts = 0;
                        HideCaptcha();
                        NavigationService.Navigate(new Client(user, user.Role.RoleName));
                    }
                    else
                    {
                        // Неудачная попытка
                        HandleFailedLogin();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка подключения к базе данных: {ex.Message}");
            }
        }

        private void HandleFailedLogin()
        {
            failedAttempts++;
            ClearFields();

            if (failedAttempts >= 3)
            {
                // Блокировка на 30 секунд
                StartLockTimer();
                ShowError("Слишком много неудачных попыток. Вход заблокирован на 30 секунд.");
            }
            else
            {
                ShowError($"Неверный логин или пароль! Попытка {failedAttempts} из 3.");
                ShowCaptcha();
            }

            GenerateNewCaptcha();
        }

        private void StartLockTimer()
        {
            lockTimeRemaining = 30;
            btnLogin.IsEnabled = false;
            
            lockTimer = new DispatcherTimer();
            lockTimer.Interval = TimeSpan.FromSeconds(1);
            lockTimer.Tick += (s, e) =>
            {
                lockTimeRemaining--;
                txtTimer.Text = $"Вход заблокирован: {lockTimeRemaining} сек.";
                txtTimer.Visibility = Visibility.Visible;

                if (lockTimeRemaining <= 0)
                {
                    lockTimer.Stop();
                    btnLogin.IsEnabled = true;
                    txtTimer.Visibility = Visibility.Collapsed;
                    failedAttempts = 0;
                    HideCaptcha();
                }
            };
            lockTimer.Start();
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Client(null, "Гость"));
        }

        private void ShowCaptcha()
        {
            captchaPanel.Visibility = Visibility.Visible;
        }

        private void HideCaptcha()
        {
            captchaPanel.Visibility = Visibility.Collapsed;
            txtCaptchaInput.Clear();
        }

        private void GenerateNewCaptcha()
        {
            currentCaptcha = CaptchaGenerator.GenerateCaptcha();
            txtCaptcha.Text = currentCaptcha;
            
            // Добавляем случайный цвет
            var colors = new[] { "#e74c3c", "#3498db", "#2ecc71", "#f39c12", "#9b59b6" };
            var random = new Random();
            txtCaptcha.Foreground = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter()
                .ConvertFromString(colors[random.Next(colors.Length)]);
        }

        private void btnRefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            GenerateNewCaptcha();
            txtCaptchaInput.Clear();
        }

        private void ClearFields()
        {
            txtLogin.Clear();
            txtPassword.Clear();
            txtPasswordVisible.Clear();
            txtCaptchaInput.Clear();
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            txtError.Visibility = Visibility.Visible;
        }

        private string GetPasswordText()
        {
            return chkShowPassword.IsChecked == true ? txtPasswordVisible.Text : txtPassword.Password;
        }

        private void chkShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            txtPasswordVisible.Text = txtPassword.Password;
            txtPassword.Visibility = Visibility.Collapsed;
            txtPasswordVisible.Visibility = Visibility.Visible;
            txtPasswordVisible.Focus();
        }

        private void chkShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            txtPassword.Password = txtPasswordVisible.Text;
            txtPasswordVisible.Visibility = Visibility.Collapsed;
            txtPassword.Visibility = Visibility.Visible;
            txtPassword.Focus();
        }
    }
}