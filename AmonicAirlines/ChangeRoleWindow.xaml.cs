using System.Linq;
using System.Windows;

namespace AmonicAirlines
{
    public partial class ChangeRoleWindow : Window
    {
        private readonly int userId;

        public ChangeRoleWindow(int id)
        {
            InitializeComponent();
            userId = id;

            using (var db = new AmonicEntities())
            {
                cmbOffice.ItemsSource = db.Offices.OrderBy(o => o.Title).ToList();

                var u = db.Users.Find(userId);
                if (u == null) { Close(); return; }

                txtEmail.Text = u.Email;
                txtFirstName.Text = u.FirstName;
                txtLastName.Text = u.LastName;
                cmbOffice.SelectedValue = u.OfficeID;
                if (u.RoleID == 1) rbAdmin.IsChecked = true;
                else rbUser.IsChecked = true;
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new AmonicEntities())
            {
                var u = db.Users.Find(userId);
                if (u == null) { DialogResult = false; Close(); return; }
                u.RoleID = rbAdmin.IsChecked == true ? 1 : 2;
                if (cmbOffice.SelectedValue != null)
                    u.OfficeID = (int)cmbOffice.SelectedValue;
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
