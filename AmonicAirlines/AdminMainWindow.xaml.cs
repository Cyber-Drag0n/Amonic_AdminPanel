using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AmonicAirlines.Helpers;

namespace AmonicAirlines
{
    public partial class AdminMainWindow : Window
    {
        public class UserRow
        {
            public int ID { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public int Age { get; set; }
            public string Email { get; set; }
            public string RoleTitle { get; set; }
            public string OfficeTitle { get; set; }
            public int RoleID { get; set; }
            public bool Active { get; set; }
        }

        public AdminMainWindow()
        {
            InitializeComponent();
            LoadOffices();
            LoadUsers();
            Closing += AdminMainWindow_Closing;
        }

        private void AdminMainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (SessionManager.CurrentSessionID > 0)
            {
                using (var db = new AmonicEntities())
                {
                    var s = db.UserSessions.Find(SessionManager.CurrentSessionID);
                    if (s != null && s.LogoutTime == null)
                    {
                        s.LogoutTime = DateTime.Now;
                        s.LogoutType = "Normal";
                        db.SaveChanges();
                    }
                }
            }
        }

        private void LoadOffices()
        {
            using (var db = new AmonicEntities())
            {
                cmbOffice.Items.Clear();
                cmbOffice.Items.Add(new ComboBoxItem { Content = "All offices", Tag = 0 });
                foreach (var o in db.Offices.OrderBy(x => x.Title).ToList())
                    cmbOffice.Items.Add(new ComboBoxItem { Content = o.Title, Tag = o.ID });
                cmbOffice.SelectedIndex = 0;
            }
        }

        private void LoadUsers()
        {
            int officeId = 0;
            var selected = cmbOffice.SelectedItem as ComboBoxItem;
            if (selected != null) officeId = (int)selected.Tag;

            using (var db = new AmonicEntities())
            {
                var query = from u in db.Users
                            join r in db.Roles on u.RoleID equals r.ID
                            join off in db.Offices on u.OfficeID equals (int?)off.ID into oj
                            from off in oj.DefaultIfEmpty()
                            select new { u.ID, u.FirstName, u.LastName, u.Email, u.RoleID, u.Birthdate, u.Active, u.OfficeID,
                                         RoleTitle = r.Title, OfficeTitle = off.Title };

                if (officeId > 0)
                    query = query.Where(x => x.OfficeID == officeId);

                var list = query.OrderBy(x => x.LastName).ToList();

                dgUsers.ItemsSource = list.Select(x => new UserRow
                {
                    ID = x.ID,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Age = GetAge(x.Birthdate),
                    Email = x.Email,
                    RoleID = x.RoleID,
                    RoleTitle = x.RoleTitle,
                    OfficeTitle = x.OfficeTitle,
                    Active = x.Active ?? false
                }).ToList();
            }
        }

        private static int GetAge(DateTime? bd)
        {
            if (!bd.HasValue) return 0;
            var today = DateTime.Today;
            int age = today.Year - bd.Value.Year;
            if (bd.Value.Date > today.AddYears(-age)) age--;
            return age;
        }

        private void DgUsers_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var row = e.Row.Item as UserRow;
            if (row == null) return;
            if (!row.Active)
                e.Row.Background = new SolidColorBrush(Color.FromRgb(255, 102, 102));
            else if (row.RoleID == 1)
                e.Row.Background = new SolidColorBrush(Color.FromRgb(120, 180, 120));
            else
                e.Row.Background = Brushes.White;
        }

        private void CmbOffice_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) LoadUsers();
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            var w = new AddUserWindow { Owner = this };
            if (w.ShowDialog() == true) LoadUsers();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ChangeRole_Click(object sender, RoutedEventArgs e)
        {
            var row = dgUsers.SelectedItem as UserRow;
            if (row == null)
            {
                MessageBox.Show("Выберите пользователя в таблице.");
                return;
            }
            var w = new ChangeRoleWindow(row.ID) { Owner = this };
            if (w.ShowDialog() == true) LoadUsers();
        }

        private void ToggleActive_Click(object sender, RoutedEventArgs e)
        {
            var row = dgUsers.SelectedItem as UserRow;
            if (row == null)
            {
                MessageBox.Show("Выберите пользователя в таблице.");
                return;
            }
            if (row.ID == SessionManager.CurrentUserID)
            {
                MessageBox.Show("Нельзя заблокировать свой собственный аккаунт.");
                return;
            }
            using (var db = new AmonicEntities())
            {
                var u = db.Users.Find(row.ID);
                if (u == null) return;
                u.Active = !(u.Active ?? false);
                db.SaveChanges();
            }
            LoadUsers();
        }

        private void ManageSchedule_Click(object sender, RoutedEventArgs e)
        {
            new SchedulesManagement { Owner = this }.Show();
        }

        private void ManageFlights_Click(object sender, RoutedEventArgs e)
        {
            new BookingSearch { Owner = this }.Show();
        }
    }
}
