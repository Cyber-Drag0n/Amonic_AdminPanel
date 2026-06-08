namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class UserSession
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        public System.DateTime LoginTime { get; set; }
        public Nullable<System.DateTime> LogoutTime { get; set; }
        public string LogoutType { get; set; }
        public string CrashReason { get; set; }
    
        public virtual User User { get; set; }
    }
}
