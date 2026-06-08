using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using AmonicAirlines.Helpers;

namespace AmonicAirlines
{
    public partial class PaymentWindow : Window
    {
        private static readonly Random rnd = new Random();
        private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        private readonly decimal total;
        private readonly List<int> scheduleIds;
        private readonly CabinType cabin;
        private readonly List<BookingConfirmation.Passenger> passengers;

        public PaymentWindow(decimal totalAmount, List<int> ids, CabinType selectedCabin, List<BookingConfirmation.Passenger> p)
        {
            InitializeComponent();
            total = totalAmount;
            scheduleIds = ids;
            cabin = selectedCabin;
            passengers = p;
            lblTotal.Text = total.ToString("0.##");
        }

        private void Issue_Click(object sender, RoutedEventArgs e)
        {
            string bookingRef = GenerateRef();
            int issued = 0;
            using (var db = new AmonicEntities())
            {
                foreach (int sid in scheduleIds)
                {
                    foreach (var p in passengers)
                    {
                        db.Tickets.Add(new Ticket
                        {
                            UserID = SessionManager.CurrentUserID,
                            ScheduleID = sid,
                            CabinTypeID = cabin.ID,
                            Firstname = p.Firstname,
                            Lastname = p.Lastname,
                            Phone = p.Phone,
                            PassportNumber = p.PassportNumber,
                            PassportCountryID = p.CountryID,
                            BookingReference = bookingRef,
                            Confirmed = true
                        });
                        issued++;
                    }
                }
                db.SaveChanges();
            }

            MessageBox.Show("Бронирование оформлено.\n\nBooking reference: " + bookingRef +
                            "\nБилетов: " + issued + "\nСумма: " + total.ToString("0.##"),
                            "AMONIC Airlines",
                            MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

        private string GenerateRef()
        {
            using (var db = new AmonicEntities())
            {
                for (int i = 0; i < 100; i++)
                {
                    var sb = new StringBuilder(6);
                    for (int j = 0; j < 6; j++) sb.Append(Alphabet[rnd.Next(Alphabet.Length)]);
                    string s = sb.ToString();
                    if (!db.Tickets.Any(t => t.BookingReference == s)) return s;
                }
            }
            return DateTime.Now.Ticks.ToString().Substring(0, 6);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
