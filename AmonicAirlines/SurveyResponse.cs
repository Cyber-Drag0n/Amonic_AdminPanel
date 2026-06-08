namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class SurveyResponse
    {
        public int ID { get; set; }
        public System.DateTime SurveyMonth { get; set; }
        public Nullable<int> DepartureAirportID { get; set; }
        public Nullable<int> ArrivalAirportID { get; set; }
        public Nullable<int> Age { get; set; }
        public string Gender { get; set; }
        public Nullable<int> CabinTypeID { get; set; }
        public byte Q1 { get; set; }
        public byte Q2 { get; set; }
        public byte Q3 { get; set; }
        public byte Q4 { get; set; }
    
        public virtual Airport Airport { get; set; }
        public virtual Airport Airport1 { get; set; }
        public virtual CabinType CabinType { get; set; }
    }
}
