using System.ComponentModel.DataAnnotations.Schema; // Need this for [NotMapped]
using Microsoft.AspNetCore.Http; // Need this for IFormFile

namespace WebApplication1.Data.Models
{
    public class cat
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // The database will save this string (e.g., "mycat.jpg")
        public string? ImagePath { get; set; }

        // The database will IGNORE this property
        [NotMapped]
        public IFormFile? Image { get; set; }
    }
}