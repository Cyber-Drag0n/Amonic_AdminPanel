namespace AmonicAirlines
{
    using System;
    using System.Collections.Generic;
    
    public partial class CabinType
    {
                public CabinType()
        {
            this.SurveyResponses = new HashSet<SurveyResponse>();
            this.Tickets = new HashSet<Ticket>();
            this.Amenities = new HashSet<Amenity>();
        }
    
        public int ID { get; set; }
        public string Name { get; set; }
    
                public virtual ICollection<SurveyResponse> SurveyResponses { get; set; }
                public virtual ICollection<Ticket> Tickets { get; set; }
                public virtual ICollection<Amenity> Amenities { get; set; }
    }
}
