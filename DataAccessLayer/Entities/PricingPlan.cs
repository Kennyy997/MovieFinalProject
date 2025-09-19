namespace MovieFinalProject.DataContext.Entities
{
    public class PricingPlan : BaseEntity
    {
       
            public required string Name { get; set; }
            public decimal Price { get; set; }
            public string Duration { get; set; } = null!;
            public string StripePriceId { get; set; } = null!; 
            public List<PricingFeature> Features { get; set; } = new List<PricingFeature>();
        


    }

    public class PricingFeature : BaseEntity
    {
        public int PlanId { get; set; }           
        public required string Description { get; set; }
        public bool IsAvailable { get; set; }

        public PricingPlan? PricingPlan { get; set; }   
    }
}
