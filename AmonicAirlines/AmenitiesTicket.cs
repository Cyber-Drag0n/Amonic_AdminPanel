namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class AmenitiesTicket
    {
        public int AmenityID { get; set; }
        public int TicketID { get; set; }
        public decimal Price { get; set; }
    
        public virtual Amenity Amenity { get; set; }
        public virtual Ticket Ticket { get; set; }
    }
}
