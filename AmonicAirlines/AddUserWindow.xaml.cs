using System;
using System.Linq;
using System.Windows;

namespace AmonicAirlines
{
    public partial class AddUserWindow : Window
    {
        public AddUserWindow()
        {
            InitializeComponent();
            using (var db = new AmonicEntities())
            {
                cmbOffice.ItemsSource = db.Offices.OrderBy(o => o.Title).ToList();
            }
            if (cmbOffice.Items.Count > 0) cmbOffice.SelectedIndex = 0;
            dpBirthday.SelectedDate = new DateTime(1990, 1, 1);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            lblError.Text = "";

            string email = txtEmail.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string password = txtPassword.Password;

            if (email.Length == 0 || firstName.Length == 0 || lastName.Length == 0 ||
                password.Length == 0 || cmbOffice.SelectedValue == null || dpBirthday.SelectedDate == null)
            {
                lblError.Text = "Заполните все поля";
                return;
            }
            if (!email.Contains("@"))
            {
                lblError.Text = "Некорректный email";
                return;
            }

            using (var db = new AmonicEntities())
            {
                if (db.Users.Any(u => u.Email == email))
                {
                    lblError.Text = "Пользователь с таким email уже существует";
                    return;
                }

                db.Users.Add(new User
                {
                    RoleID = 2,
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                    OfficeID = (int)cmbOffice.SelectedValue,
                    Birthdate = dpBirthday.SelectedDate,
                    Active = true
                });
                db.SaveChanges();
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
