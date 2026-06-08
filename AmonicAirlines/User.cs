namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class User
    {
                public User()
        {
            this.Tickets = new HashSet<Ticket>();
            this.UserSessions = new HashSet<UserSession>();
            this.Offices = new HashSet<Office>();
            this.Roles = new HashSet<Role>();
        }
    
        public int ID { get; set; }
        public int RoleID { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Nullable<int> OfficeID { get; set; }
        public Nullable<System.DateTime> Birthdate { get; set; }
        public Nullable<bool> Active { get; set; }
    
                public virtual ICollection<Ticket> Tickets { get; set; }
                public virtual ICollection<UserSession> UserSessions { get; set; }
                public virtual ICollection<Office> Offices { get; set; }
                public virtual ICollection<Role> Roles { get; set; }
    }
}
