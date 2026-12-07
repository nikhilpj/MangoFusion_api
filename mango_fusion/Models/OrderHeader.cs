using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mango_fusion.Models
{
    public class OrderHeader
    {
        [Key]
        public int OrderHeaderId { get; set; }
        [Required]
        public string PickupName { get; set; } = string.Empty;
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;
        [Required]
        public string pickupEmail { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string ApplicationUserId { get; set; } = string.Empty;
        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; } = new();

        public double OrderDetail { get; set; }
        public string Status { get; set; } = string.Empty;
        public int TotalItem { get; set; }
        public List<OrderDetail> OrderDetails { get; set; } = new();

    }
}





