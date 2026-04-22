using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Data.Models
{
    public class Bot
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        // --- RELATIONSHIP START ---

        // This is the actual column in the Database table
        public int CarId { get; set; }

        // This links the CarId to the Car object below
        [ForeignKey(nameof(CarId))]
        public Car Car { get; set; } = null!;

        // --- RELATIONSHIP END ---
    }
}