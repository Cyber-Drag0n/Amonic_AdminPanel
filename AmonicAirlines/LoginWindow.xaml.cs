using System;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using AmonicAirlines.Helpers;

namespace AmonicAirlines
{
    public partial class LoginWindow : Window
    {
        private int failedAttempts;
        private DispatcherTimer cooldownTimer;
        private int secondsLeft;

        public LoginWindow()
        {
            InitializeComponent();
            txtUsername.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            lblMessage.Text = "";
            string email = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (email.Length == 0 || password.Length == 0)
            {
                lblMessage.Text = "Введите Username и Password";
                return;
            }

            using (var db = new AmonicEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
                if (user == null)
                {
                    failedAttempts++;
                    if (failedAttempts >= 3)
                    {
                        StartCooldown();
                        return;
                    }
                    lblMessage.Text = "Неверный логин или пароль. Осталось попыток: " + (3 - failedAttempts);
                    return;
                }

                if (user.Active != true)
                {
                    lblMessage.Text = "Учётная запись заблокирована администратором";
                    return;
                }

                var role = db.Roles.FirstOrDefault(r => r.ID == user.RoleID);

                SessionManager.CurrentUserID = user.ID;
                SessionManager.CurrentUserEmail = user.Email;
                SessionManager.CurrentUserFirstName = user.FirstName;
                SessionManager.CurrentUserLastName = user.LastName;
                SessionManager.CurrentUserRole = role != null ? role.Title : "";

                var session = new UserSession { UserID = user.ID, LoginTime = DateTime.Now };
                db.UserSessions.Add(session);
                db.SaveChanges();
                SessionManager.CurrentSessionID = session.ID;

                new AdminMainWindow().Show();
                Close();
            }
        }

        private void StartCooldown()
        {
            secondsLeft = 10;
            btnLogin.IsEnabled = false;
            txtUsername.IsEnabled = false;
            txtPassword.IsEnabled = false;
            lblMessage.Text = "Слишком много попыток. Подождите " + secondsLeft + " сек.";

            cooldownTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            cooldownTimer.Tick += (s, e) =>
            {
                secondsLeft--;
                if (secondsLeft <= 0)
                {
                    cooldownTimer.Stop();
                    btnLogin.IsEnabled = true;
                    txtUsername.IsEnabled = true;
                    txtPassword.IsEnabled = true;
                    lblMessage.Text = "";
                    failedAttempts = 0;
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
                else
                {
                    lblMessage.Text = "Слишком много попыток. Подождите " + secondsLeft + " сек.";
                }
            };
            cooldownTimer.Start();
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
