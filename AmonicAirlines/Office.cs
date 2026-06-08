namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class Office
    {
                public Office()
        {
            this.Countries = new HashSet<Country>();
            this.Users = new HashSet<User>();
        }
    
        public int ID { get; set; }
        public int CountryID { get; set; }
        public string Title { get; set; }
        public string Phone { get; set; }
        public string Contact { get; set; }
    
                public virtual ICollection<Country> Countries { get; set; }
                public virtual ICollection<User> Users { get; set; }
    }
}
