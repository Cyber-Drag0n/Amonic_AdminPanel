namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class Role
    {
                public Role()
        {
            this.Users = new HashSet<User>();
        }
    
        public int ID { get; set; }
        public string Title { get; set; }
    
                public virtual ICollection<User> Users { get; set; }
    }
}
