using System.ComponentModel.DataAnnotations;

namespace Gym.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;
       
        public string Description { get; set; } = default!;
        
        public int DurationDays { get; set; }
       
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Membership>? PlanSubscription { get; set; } = new HashSet<Membership>();


    }
}
