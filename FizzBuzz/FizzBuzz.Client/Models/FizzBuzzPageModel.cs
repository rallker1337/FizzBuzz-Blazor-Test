using System.ComponentModel.DataAnnotations;

namespace FizzBuzzPage.Models
{
    public class FizzBuzzPageModel
    {
        [Required(ErrorMessage = "Please enter a value between 1 and 1,000.")]
        [Range(1, 1000, ErrorMessage = "Please enter a value between 1 and 1,000.")]
        public int? RangeValue { get; set; }
    
        [Required(ErrorMessage = "Please enter the first divider.")]
        [Range(1, int.MaxValue, ErrorMessage = "Divider must be greater than 0.")]
        public int? Divider1 { get; set; }
    
        [Required(ErrorMessage = "Please enter the second divider.")]
        [Range(1, int.MaxValue, ErrorMessage = "Divider must be greater than 0.")]
        public int? Divider2 { get; set; }
    }
}
