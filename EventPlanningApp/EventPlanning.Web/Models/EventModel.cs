using System.ComponentModel.DataAnnotations;

namespace EventPlanning.Web.Models
{
    public class EventModel
    {
        [Key]
        public int EventId { get; set; }

        [Required(ErrorMessage = "Event Name is required.")]
        [StringLength(25, ErrorMessage = "Name cannot exceed 25 characters.")]
        [Display(Name = "Event Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event Date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Event Date")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(100, ErrorMessage = "Location cannot exceed 100 characters.")]
        [Display(Name = "Location")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event Type is required.")]
        [StringLength(50, ErrorMessage = "Type cannot exceed 50 characters.")]
        [Display(Name = "Event Type")]
        public string Type { get; set; } = string.Empty;

        [Required(ErrorMessage = "Budget is required.")]
        [DataType(DataType.Currency)]
        [Range(0.01, double.MaxValue, ErrorMessage = "Budget must be greater than 0.")]
        [Display(Name = "Budget")]
        public decimal Budget { get; set; }
    }
}