using System.ComponentModel.DataAnnotations;

namespace MVC_Gym.ViewModel
{
    public class UpdatedViewModel
    {
        [Display(Name = "Plan Name")]
        public string PlanName { get; set; } = default!;
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        
        public string Description { get; set; } = default!;
        [Display(Name = "Duration (Days)")]
        [Required(ErrorMessage = "Duration in days is required.")]
        [Range(1, 365, ErrorMessage = "Duration must be a positive number.")]
        public int DurationDays { get; set; }
        [Display(Name = "Price(EGP)")]
        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, 10000, ErrorMessage = "Price must be a positive number.")]
        public decimal Price { get; set; }
    }
}
