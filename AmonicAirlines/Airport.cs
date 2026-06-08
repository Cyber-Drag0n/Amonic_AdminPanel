namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class Airport
    {
                public Airport()
        {
            this.Routes = new HashSet<Route>();
            this.Routes1 = new HashSet<Route>();
            this.SurveyResponses = new HashSet<SurveyResponse>();
            this.SurveyResponses1 = new HashSet<SurveyResponse>();
            this.Countries = new HashSet<Country>();
        }
    
        public int ID { get; set; }
        public int CountryID { get; set; }
        public string IATACode { get; set; }
        public string Name { get; set; }
    
                public virtual ICollection<Route> Routes { get; set; }
                public virtual ICollection<Route> Routes1 { get; set; }
                public virtual ICollection<SurveyResponse> SurveyResponses { get; set; }
                public virtual ICollection<SurveyResponse> SurveyResponses1 { get; set; }
                public virtual ICollection<Country> Countries { get; set; }
    }
}
