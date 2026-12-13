using System.ComponentModel.DataAnnotations;

namespace GYMManagmentSystem.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        public int Id { get; set; }
        [Display(Name ="Plan")]
        public string PlanName { get; set; } = default!;
        [Required(ErrorMessage ="Description Is Required")]
        [StringLength(200,MinimumLength =5,ErrorMessage ="Description Must Be between 5 and 200")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "Price Is Required")]
        [Range(0.1,10000,ErrorMessage ="Price Must be Between 0.1 and 10000")]
        [Display(Name ="Price [EGP]")]
        public decimal Price { get; set; }
        [Required(ErrorMessage ="DurationDayes Is Required")]
        [Range(1,365,ErrorMessage ="Duration Days Must be between 1 and 365")]
        [Display(Name ="Duration [in days]")]
        public int DurationDays { get; set; }

    }
}
