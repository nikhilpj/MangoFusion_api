using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mango_fusion.Models.Dto
{
    public class OrderHeaderUpdateDto
    {
        [Required]
        public int OrderHeaderId { get; set; }
        [Required]
        public string PickupName { get; set; } = string.Empty;
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;
        [Required]
        public string pickupEmail { get; set; } = string.Empty; 

        public string Status { get; set; } = string.Empty;
      
    }
}
