using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace AmonicAirlines
{
    public partial class BookingSearch : Window
    {
        public class Flight
        {
            public List<int> ScheduleIDs { get; set; }
            public DateTime Departure { get; set; }
            public string FromIATA { get; set; }
            public string ToIATA { get; set; }
            public string FlightNumbers { get; set; }
            public int Stops { get; set; }
            public List<decimal> EconomyPrices { get; set; }
            public string CabinPriceText { get; set; }
            public decimal Total { get; set; }
        }

        public BookingSearch()
        {
            InitializeComponent();

            using (var db = new AmonicEntities())
            {
                cmbFrom.ItemsSource = db.Airports.OrderBy(a => a.IATACode).ToList();
                cmbTo.ItemsSource = db.Airports.OrderBy(a => a.IATACode).ToList();
                cmbCabin.ItemsSource = db.CabinTypes.OrderBy(c => c.ID).ToList();
            }

            if (cmbFrom.Items.Count > 0) cmbFrom.SelectedIndex = 0;
            if (cmbTo.Items.Count > 1) cmbTo.SelectedIndex = 1;
            if (cmbCabin.Items.Count > 0) cmbCabin.SelectedIndex = 0;

            dpOutbound.SelectedDate = DateTime.Today.AddDays(7);
            dpReturn.SelectedDate = DateTime.Today.AddDays(14);

            Loaded += (_, __) => UpdateReturnState();
        }

        private void Trip_Changed(object sender, RoutedEventArgs e)
        {
            UpdateReturnState();
        }

        private void UpdateReturnState()
        {
            if (dpReturn == null || chkReturn3 == null || dgReturn == null)
                return;

            bool isReturn = rbReturn.IsChecked == true;
            dpReturn.IsEnabled = isReturn;
            chkReturn3.IsEnabled = isReturn;
            dgReturn.IsEnabled = isReturn;
        }

        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            if (cmbFrom.SelectedValue == null || cmbTo.SelectedValue == null || cmbCabin.SelectedValue == null || dpOutbound.SelectedDate == null)
                return;

            int fromId = (int)cmbFrom.SelectedValue;
            int toId   = (int)cmbTo.SelectedValue;
            int cabinId = (int)cmbCabin.SelectedValue;

            if (fromId == toId) { MessageBox.Show("Аэропорты совпадают"); return; }

            var outbound = SearchFlights(fromId, toId, dpOutbound.SelectedDate.Value, chkOutbound3.IsChecked == true, cabinId);
            dgOutbound.ItemsSource = outbound;

            if (rbReturn.IsChecked == true && dpReturn.SelectedDate != null)
            {
                if (dpReturn.SelectedDate.Value < dpOutbound.SelectedDate.Value)
                { MessageBox.Show("Дата возврата должна быть позже даты вылета"); dgReturn.ItemsSource = null; return; }
                var ret = SearchFlights(toId, fromId, dpReturn.SelectedDate.Value, chkReturn3.IsChecked == true, cabinId);
                dgReturn.ItemsSource = ret;
            }
            else
            {
                dgReturn.ItemsSource = null;
            }
        }

        private List<Flight> SearchFlights(int depId, int arrId, DateTime date, bool expand, int cabinId)
        {
            var dates = new List<DateTime>();
            if (expand) for (int d = -3; d <= 3; d++) dates.Add(date.Date.AddDays(d));
            else dates.Add(date.Date);

            var results = new List<Flight>();
            using (var db = new AmonicEntities())
            {
                foreach (var dt in dates)
                {
                    var direct = (from s in db.Schedules
                                  join r in db.Routes on s.RouteID equals r.ID
                                  join dep in db.Airports on r.DepartureAirportID equals dep.ID
                                  join arr in db.Airports on r.ArrivalAirportID equals arr.ID
                                  where r.DepartureAirportID == depId && r.ArrivalAirportID == arrId
                                        && s.Date == dt && s.Confirmed
                                  select new { s.ID, s.Date, s.Time, s.FlightNumber, s.EconomyPrice,
                                               FromIATA = dep.IATACode, ToIATA = arr.IATACode }).ToList();

                    foreach (var d in direct)
                    {
                        results.Add(new Flight
                        {
                            ScheduleIDs = new List<int> { d.ID },
                            Departure = d.Date.Add(d.Time),
                            FromIATA = d.FromIATA, ToIATA = d.ToIATA,
                            FlightNumbers = d.FlightNumber,
                            Stops = 0,
                            EconomyPrices = new List<decimal> { d.EconomyPrice },
                            CabinPriceText = PriceFor(d.EconomyPrice, cabinId).ToString("0.##"),
                            Total = PriceFor(d.EconomyPrice, cabinId)
                        });
                    }

                    var firstLegs = (from s in db.Schedules
                                     join r in db.Routes on s.RouteID equals r.ID
                                     join dep in db.Airports on r.DepartureAirportID equals dep.ID
                                     join hub in db.Airports on r.ArrivalAirportID equals hub.ID
                                     where r.DepartureAirportID == depId && r.ArrivalAirportID != arrId
                                           && s.Date == dt && s.Confirmed
                                     select new { s.ID, s.Date, s.Time, s.FlightNumber, s.EconomyPrice,
                                                  FromIATA = dep.IATACode, HubID = hub.ID, HubIATA = hub.IATACode }).ToList();

                    foreach (var first in firstLegs)
                    {
                        int hubId = first.HubID;
                        var seconds = (from s in db.Schedules
                                       join r in db.Routes on s.RouteID equals r.ID
                                       join arr in db.Airports on r.ArrivalAirportID equals arr.ID
                                       where r.DepartureAirportID == hubId && r.ArrivalAirportID == arrId
                                             && s.Date == dt && s.Confirmed
                                       select new { s.ID, s.Time, s.FlightNumber, s.EconomyPrice,
                                                    ToIATA = arr.IATACode }).ToList();

                        foreach (var sec in seconds)
                        {
                            if (sec.Time > first.Time.Add(TimeSpan.FromHours(1)))
                            {
                                decimal total = PriceFor(first.EconomyPrice, cabinId) + PriceFor(sec.EconomyPrice, cabinId);
                                results.Add(new Flight
                                {
                                    ScheduleIDs = new List<int> { first.ID, sec.ID },
                                    Departure = first.Date.Add(first.Time),
                                    FromIATA = first.FromIATA, ToIATA = sec.ToIATA,
                                    FlightNumbers = first.FlightNumber + " -> " + sec.FlightNumber,
                                    Stops = 1,
                                    EconomyPrices = new List<decimal> { first.EconomyPrice, sec.EconomyPrice },
                                    CabinPriceText = total.ToString("0.##"),
                                    Total = total
                                });
                            }
                        }
                    }
                }
            }
            return results.OrderBy(r => r.Departure).ToList();
        }

        private static decimal PriceFor(decimal economy, int cabinId)
        {
            if (cabinId == 1) return economy;
            if (cabinId == 2) return Math.Floor(economy * 1.35m);
            return Math.Floor(Math.Floor(economy * 1.35m) * 1.30m);
        }

        private void BookFlight_Click(object sender, RoutedEventArgs e)
        {
            var outbound = dgOutbound.SelectedItem as Flight;
            if (outbound == null) { MessageBox.Show("Выберите рейс Туда"); return; }

            Flight ret = null;
            if (rbReturn.IsChecked == true)
            {
                ret = dgReturn.SelectedItem as Flight;
                if (ret == null) { MessageBox.Show("Выберите рейс Обратно"); return; }
            }

            int passengers;
            if (!int.TryParse(txtPassengers.Text, out passengers) || passengers <= 0 || passengers > 20)
            { MessageBox.Show("Укажите число пассажиров (1-20)"); return; }

            var cabin = cmbCabin.SelectedItem as CabinType;
            new BookingConfirmation(outbound, ret, cabin, passengers) { Owner = this }.ShowDialog();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
