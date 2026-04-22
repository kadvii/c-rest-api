using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Data.Models
{
    public class Car
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty; // e.g. "Viper GTS"

        // This tells EF Core: "One Car can have many Bots"
        public ICollection<Bot> Bots { get; set; } = new List<Bot>();
    }
}