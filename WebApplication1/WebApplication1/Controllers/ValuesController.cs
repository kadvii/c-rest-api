using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Data.Models;
using System.IO; // 1. Added this for file handling

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CatsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var allCats = _db.Cats.ToList();
            return Ok(allCats);
        }

        // 2. We only keep this one POST method!
        [HttpPost]
        public IActionResult Post([FromForm] cat catEntry)
        {
            if (catEntry.Image != null)
            {
                // Set the path to wwwroot/images
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() + "_" + catEntry.Image.FileName;
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    catEntry.Image.CopyTo(stream);
                }

                catEntry.ImagePath = "/images/" + fileName;
            }

            _db.Cats.Add(catEntry);
            _db.SaveChanges();

            return Ok(catEntry);
        }
    }
}