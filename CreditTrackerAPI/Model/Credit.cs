using System.ComponentModel.DataAnnotations;

namespace CreditTrackerAPI.Models
{
    public class Credit
    {
        [Key]
        public int Id { get; set; }

        public decimal Amount { get; set; }

        public string Description { get; set; }

        public int UserId { get; set; }
    }
}