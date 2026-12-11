using System.ComponentModel.DataAnnotations;

namespace GYMManagmentSystem.Entities
{
    public class Plan: BaseEntity
    {
        public string Name { get; set; } = default!;

        [Required(ErrorMessage ="Description is Required")]
        [Length(5,100,ErrorMessage ="Descriptopn must be between 5 and 100")]
        public string Description { get; set; } = default!;
        [Range(1,365,, ErrorMessage = "Duration must be between 1 and 365"))]
        public int DurationDays { get; set; }
        [Range(0.1, 10000,, ErrorMessage = "Price must be between 0.1 and 10000"))]
        public decimal Price { get; set; }
        public bool isActive { get; set; }
        public ICollection<Membership> PlanSubscriptions { get; set; } = default!;
       

    }
}
