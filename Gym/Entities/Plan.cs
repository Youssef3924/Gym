using System.ComponentModel.DataAnnotations;

namespace Gym.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;
        [Required(ErrorMessage ="Descreption Is Requierd")]
        [StringLength(200,MinimumLength =5,ErrorMessage ="Description Must Be Between 5 And 200")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "DurationDays Is Requierd")]
        [Range(1,365,ErrorMessage ="Duration Days Must Be Between 1 And 365 Days")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Price Is Requierd")]
        [Range(0.1,100000,ErrorMessage ="Price Must Be Greater Than 0")]
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Membership>? PlanSubscription { get; set; } = new HashSet<Membership>();


    }
}
