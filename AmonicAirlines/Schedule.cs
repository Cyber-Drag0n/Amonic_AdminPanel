namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class Schedule
    {
                public Schedule()
        {
            this.Tickets = new HashSet<Ticket>();
        }
    
        public int ID { get; set; }
        public System.DateTime Date { get; set; }
        public System.TimeSpan Time { get; set; }
        public int AircraftID { get; set; }
        public int RouteID { get; set; }
        public decimal EconomyPrice { get; set; }
        public bool Confirmed { get; set; }
        public string FlightNumber { get; set; }
    
        public virtual Aircraft Aircraft { get; set; }
        public virtual Route Route { get; set; }
                public virtual ICollection<Ticket> Tickets { get; set; }
    }
}
