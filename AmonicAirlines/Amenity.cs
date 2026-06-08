namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class Amenity
    {
                public Amenity()
        {
            this.AmenitiesTickets = new HashSet<AmenitiesTicket>();
            this.CabinTypes = new HashSet<CabinType>();
        }
    
        public int ID { get; set; }
        public string Service { get; set; }
        public decimal Price { get; set; }
    
                public virtual ICollection<AmenitiesTicket> AmenitiesTickets { get; set; }
                public virtual ICollection<CabinType> CabinTypes { get; set; }
    }
}
