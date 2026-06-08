namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class Country
    {
                public Country()
        {
            this.Airports = new HashSet<Airport>();
            this.Offices = new HashSet<Office>();
        }
    
        public int ID { get; set; }
        public string Name { get; set; }
    
                public virtual ICollection<Airport> Airports { get; set; }
                public virtual ICollection<Office> Offices { get; set; }
    }
}
