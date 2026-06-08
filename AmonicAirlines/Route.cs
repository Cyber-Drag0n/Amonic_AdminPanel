namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class Route
    {
                public Route()
        {
            this.Schedules = new HashSet<Schedule>();
        }
    
        public int ID { get; set; }
        public int DepartureAirportID { get; set; }
        public int ArrivalAirportID { get; set; }
        public int Distance { get; set; }
        public int FlightTime { get; set; }
    
        public virtual Airport Airport { get; set; }
        public virtual Airport Airport1 { get; set; }
                public virtual ICollection<Schedule> Schedules { get; set; }
    }
}
