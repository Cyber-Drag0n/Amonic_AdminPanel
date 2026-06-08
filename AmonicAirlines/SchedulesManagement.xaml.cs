using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using System.Globalization;
using System.IO;

namespace AmonicAirlines
{
    public partial class SchedulesManagement : Window
    {
        public class ScheduleRow
        {
            public int ID { get; set; }
            public DateTime Date { get; set; }
            public TimeSpan Time { get; set; }
            public string TimeText { get { return Time.ToString(@"hh\:mm"); } }
            public string FromIATA { get; set; }
            public string ToIATA { get; set; }
            public string FlightNumber { get; set; }
            public int AircraftID { get; set; }
            public decimal EconomyPrice { get; set; }
            public decimal BusinessPrice { get { return Math.Floor(EconomyPrice * 1.35m); } }
            public decimal FirstClassPrice { get { return Math.Floor(BusinessPrice * 1.30m); } }
            public bool Confirmed { get; set; }
        }

        public SchedulesManagement()
        {
            InitializeComponent();
            using (var db = new AmonicEntities())
            {
                var airports = db.Airports.OrderBy(a => a.IATACode).ToList();
                cmbFrom.ItemsSource = new[] { new Airport { ID = 0, IATACode = "All" } }.Concat(airports).ToList();
                cmbTo.ItemsSource   = new[] { new Airport { ID = 0, IATACode = "All" } }.Concat(airports).ToList();
            }
            cmbFrom.SelectedIndex = 0;
            cmbTo.SelectedIndex = 0;
            LoadGrid();
        }

        private void LoadGrid()
        {
            int fromId = cmbFrom.SelectedValue != null ? (int)cmbFrom.SelectedValue : 0;
            int toId   = cmbTo.SelectedValue != null ? (int)cmbTo.SelectedValue : 0;
            DateTime? date = dpDate.SelectedDate;
            string fnum = txtFlightNumber.Text.Trim();
            string sortBy = (cmbSort.SelectedItem as ComboBoxItem)?.Content?.ToString();

            using (var db = new AmonicEntities())
            {
                var q = from s in db.Schedules
                        join r in db.Routes on s.RouteID equals r.ID
                        join dep in db.Airports on r.DepartureAirportID equals dep.ID
                        join arr in db.Airports on r.ArrivalAirportID equals arr.ID
                        select new
                        {
                            s.ID, s.Date, s.Time, s.AircraftID, s.FlightNumber, s.EconomyPrice, s.Confirmed,
                            DepID = dep.ID, ArrID = arr.ID,
                            FromIATA = dep.IATACode, ToIATA = arr.IATACode
                        };
                if (fromId > 0) q = q.Where(x => x.DepID == fromId);
                if (toId > 0)   q = q.Where(x => x.ArrID == toId);
                if (date.HasValue) q = q.Where(x => x.Date == date.Value);
                if (fnum.Length > 0) q = q.Where(x => x.FlightNumber.StartsWith(fnum));

                if (sortBy == "Price")
                    q = q.OrderBy(x => x.EconomyPrice).ThenBy(x => x.Date).ThenBy(x => x.Time);
                else
                    q = q.OrderBy(x => x.Date).ThenBy(x => x.Time);

                var list = q.ToList().Select(x => new ScheduleRow
                {
                    ID = x.ID, Date = x.Date, Time = x.Time,
                    FromIATA = x.FromIATA, ToIATA = x.ToIATA,
                    FlightNumber = x.FlightNumber,
                    AircraftID = x.AircraftID,
                    EconomyPrice = x.EconomyPrice,
                    Confirmed = x.Confirmed
                }).ToList();
                dgSchedules.ItemsSource = list;
            }
        }

        private void DgSchedules_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var row = e.Row.Item as ScheduleRow;
            if (row == null) return;
            if (!row.Confirmed)
                e.Row.Background = new SolidColorBrush(Color.FromRgb(255, 102, 102));
            else
                e.Row.Background = Brushes.White;
        }

        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            LoadGrid();
        }

        private void CancelFlight_Click(object sender, RoutedEventArgs e)
        {
            var row = dgSchedules.SelectedItem as ScheduleRow;
            if (row == null) { MessageBox.Show("Выберите рейс"); return; }
            using (var db = new AmonicEntities())
            {
                var s = db.Schedules.Find(row.ID);
                if (s != null)
                {
                    s.Confirmed = !s.Confirmed;
                    db.SaveChanges();
                }
            }
            LoadGrid();
        }

        private void EditFlight_Click(object sender, RoutedEventArgs e)
        {
            var row = dgSchedules.SelectedItem as ScheduleRow;
            if (row == null) { MessageBox.Show("Выберите рейс"); return; }
            var w = new EditScheduleWindow(row.ID) { Owner = this };
            if (w.ShowDialog() == true) LoadGrid();
        }

        private void ImportChanges_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "CSV files (*.csv)|*.csv" };
            if (dlg.ShowDialog(this) != true) return;
            int applied = 0, duplicates = 0, missing = 0;
            using (var db = new AmonicEntities())
            {
                foreach (var line in File.ReadAllLines(dlg.FileName))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var p = line.Split(',');
                    if (p.Length < 9) { missing++; continue; }
                    DateTime date; TimeSpan time; decimal price; int aircraftId;
                    if (!DateTime.TryParseExact(p[1].Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date)
                        || !TimeSpan.TryParse(p[2].Trim(), out time)
                        || !int.TryParse(p[6].Trim(), out aircraftId)
                        || !decimal.TryParse(p[7].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out price))
                    { missing++; continue; }
                    string fnum = p[3].Trim();
                    string fromIata = p[4].Trim();
                    string toIata = p[5].Trim();
                    bool confirmed = p[8].Trim().ToUpper() == "OK";
                    string action = p[0].Trim().ToUpper();

                    var from = db.Airports.FirstOrDefault(a => a.IATACode == fromIata);
                    var to = db.Airports.FirstOrDefault(a => a.IATACode == toIata);
                    if (from == null || to == null) { missing++; continue; }

                    if (action == "ADD")
                    {
                        if (db.Schedules.Any(s => s.FlightNumber == fnum && s.Date == date)) { duplicates++; continue; }
                        var route = db.Routes.FirstOrDefault(r => r.DepartureAirportID == from.ID && r.ArrivalAirportID == to.ID);
                        if (route == null)
                        {
                            route = new Route { DepartureAirportID = from.ID, ArrivalAirportID = to.ID, Distance = 0, FlightTime = 0 };
                            db.Routes.Add(route);
                            db.SaveChanges();
                        }
                        db.Schedules.Add(new Schedule
                        {
                            Date = date, Time = time, AircraftID = aircraftId, RouteID = route.ID,
                            FlightNumber = fnum, EconomyPrice = price, Confirmed = confirmed
                        });
                        db.SaveChanges();
                        applied++;
                    }
                    else if (action == "EDIT")
                    {
                        var existing = db.Schedules.FirstOrDefault(s => s.FlightNumber == fnum);
                        if (existing == null) { missing++; continue; }
                        existing.Date = date;
                        existing.Time = time;
                        existing.EconomyPrice = price;
                        existing.Confirmed = confirmed;
                        db.SaveChanges();
                        applied++;
                    }
                }
            }
            MessageBox.Show("Applied: " + applied + "\nDuplicates: " + duplicates + "\nMissing: " + missing);
            LoadGrid();
        }
    }
}
