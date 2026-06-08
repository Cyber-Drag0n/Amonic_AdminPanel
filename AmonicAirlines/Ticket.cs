namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class Ticket
    {
                public Ticket()
        {
            this.AmenitiesTickets = new HashSet<AmenitiesTicket>();
        }
    
        public int ID { get; set; }
        public int UserID { get; set; }
        public int ScheduleID { get; set; }
        public int CabinTypeID { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Phone { get; set; }
        public string PassportNumber { get; set; }
        public int PassportCountryID { get; set; }
        public string BookingReference { get; set; }
        public bool Confirmed { get; set; }
    
                public virtual ICollection<AmenitiesTicket> AmenitiesTickets { get; set; }
        public virtual CabinType CabinType { get; set; }
        public virtual Schedule Schedule { get; set; }
        public virtual User User { get; set; }
    }
}
