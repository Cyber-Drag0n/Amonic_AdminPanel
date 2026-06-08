using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace AmonicAirlines
{
    public partial class BookingConfirmation : Window
    {
        public class Passenger
        {
            public string Firstname { get; set; }
            public string Lastname { get; set; }
            public DateTime Birthdate { get; set; }
            public string PassportNumber { get; set; }
            public int CountryID { get; set; }
            public string CountryName { get; set; }
            public string Phone { get; set; }
            public string BirthdateText { get { return Birthdate.ToString("dd.MM.yyyy"); } }
        }

        private readonly BookingSearch.Flight outbound;
        private readonly BookingSearch.Flight ret;
        private readonly CabinType cabin;
        private readonly int passengersCount;
        private readonly ObservableCollection<Passenger> passengers = new ObservableCollection<Passenger>();

        public BookingConfirmation(BookingSearch.Flight outboundFlight, BookingSearch.Flight returnFlight, CabinType selectedCabin, int count)
        {
            InitializeComponent();
            outbound = outboundFlight;
            ret = returnFlight;
            cabin = selectedCabin;
            passengersCount = count;

            lblOutbound.Text = "From: " + outbound.FromIATA + "  To: " + outbound.ToIATA +
                               "  Cabin Type: " + cabin.Name +
                               "  Date: " + outbound.Departure.ToString("dd.MM.yyyy HH:mm") +
                               "  Flight number: " + outbound.FlightNumbers;
            if (ret != null)
            {
                lblReturn.Text = "From: " + ret.FromIATA + "  To: " + ret.ToIATA +
                                  "  Cabin Type: " + cabin.Name +
                                  "  Date: " + ret.Departure.ToString("dd.MM.yyyy HH:mm") +
                                  "  Flight number: " + ret.FlightNumbers;
            }
            else
            {
                grpReturn.Visibility = Visibility.Collapsed;
            }

            using (var db = new AmonicEntities())
            {
                cmbCountry.ItemsSource = db.Countries.OrderBy(c => c.Name).ToList();
            }
            if (cmbCountry.Items.Count > 0) cmbCountry.SelectedIndex = 0;
            dgPassengers.ItemsSource = passengers;
        }

        private void AddPassenger_Click(object sender, RoutedEventArgs e)
        {
            if (passengers.Count >= passengersCount)
            {
                MessageBox.Show("Можно добавить только " + passengersCount + " пассажира(ов)");
                return;
            }
            string fn = txtFirstName.Text.Trim();
            string ln = txtLastName.Text.Trim();
            string passport = txtPassport.Text.Trim();
            string phone = txtPhone.Text.Trim();
            if (fn.Length == 0 || ln.Length == 0 || passport.Length == 0 || phone.Length == 0 ||
                dpBirthdate.SelectedDate == null || cmbCountry.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля пассажира");
                return;
            }
            var country = cmbCountry.SelectedItem as Country;
            passengers.Add(new Passenger
            {
                Firstname = fn, Lastname = ln,
                Birthdate = dpBirthdate.SelectedDate.Value,
                PassportNumber = passport,
                CountryID = country.ID, CountryName = country.Name,
                Phone = phone
            });
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPassport.Clear();
            txtPhone.Clear();
            dpBirthdate.SelectedDate = null;
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            var p = dgPassengers.SelectedItem as Passenger;
            if (p != null) passengers.Remove(p);
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (passengers.Count != passengersCount)
            {
                MessageBox.Show("Нужно добавить ровно " + passengersCount + " пассажира(ов)");
                return;
            }

            decimal total = outbound.Total * passengers.Count;
            if (ret != null) total += ret.Total * passengers.Count;

            var allIds = new List<int>(outbound.ScheduleIDs);
            if (ret != null) allIds.AddRange(ret.ScheduleIDs);

            var w = new PaymentWindow(total, allIds, cabin, passengers.ToList()) { Owner = this };
            if (w.ShowDialog() == true)
            {
                DialogResult = true;
                Close();
            }
        }
    }
}
