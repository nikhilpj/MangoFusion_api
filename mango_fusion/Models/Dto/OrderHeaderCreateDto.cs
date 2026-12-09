using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mango_fusion.Models.Dto
{
    public class OrderHeaderCreateDto
    {
        
        [Required]
        public string PickupName { get; set; } = string.Empty;
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;
        [Required]
        public string pickupEmail { get; set; } = string.Empty;
        
        public string ApplicationUserId { get; set; } = string.Empty;
        

        public double OrderTotal { get; set; }
        public string Status { get; set; } = string.Empty;
        public int TotalItem { get; set; }
        public List<OrderDetalsCreateDto> OrderDetailsDto { get; set; } = new();
    }
}
