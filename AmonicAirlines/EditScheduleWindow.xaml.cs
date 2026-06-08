using System;
using System.Globalization;
using System.Linq;
using System.Windows;

namespace AmonicAirlines
{
    public partial class EditScheduleWindow : Window
    {
        private readonly int scheduleId;

        public EditScheduleWindow(int id)
        {
            InitializeComponent();
            scheduleId = id;

            using (var db = new AmonicEntities())
            {
                var data = (from s in db.Schedules
                            join r in db.Routes on s.RouteID equals r.ID
                            join dep in db.Airports on r.DepartureAirportID equals dep.ID
                            join arr in db.Airports on r.ArrivalAirportID equals arr.ID
                            join a in db.Aircrafts on s.AircraftID equals a.ID
                            where s.ID == scheduleId
                            select new
                            {
                                s.Date, s.Time, s.EconomyPrice,
                                From = dep.IATACode, To = arr.IATACode,
                                Aircraft = a.Name
                            }).FirstOrDefault();

                if (data == null) { Close(); return; }

                lblFrom.Text = data.From;
                lblTo.Text = data.To;
                lblAircraft.Text = data.Aircraft;
                dpDate.SelectedDate = data.Date;
                txtTime.Text = data.Time.ToString(@"hh\:mm");
                txtPrice.Text = data.EconomyPrice.ToString("0.##", CultureInfo.InvariantCulture);
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (dpDate.SelectedDate == null) { MessageBox.Show("Укажите дату"); return; }
            TimeSpan time;
            if (!TimeSpan.TryParse(txtTime.Text.Trim(), out time)) { MessageBox.Show("Неверное время (HH:mm)"); return; }
            decimal price;
            if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out price)) { MessageBox.Show("Неверная цена"); return; }

            using (var db = new AmonicEntities())
            {
                var s = db.Schedules.Find(scheduleId);
                if (s != null)
                {
                    s.Date = dpDate.SelectedDate.Value;
                    s.Time = time;
                    s.EconomyPrice = price;
                    db.SaveChanges();
                }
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
