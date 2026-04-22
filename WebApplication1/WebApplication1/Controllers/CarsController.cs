using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Data.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase // 2. Changed name from ValuesController to CarsController
    {
        private readonly AppDbContext _db;

        // 3. This name now matches the class name correctly
        public CarsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var cars = _db.Cars.ToList();
            return Ok(cars);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var car = _db.Cars.Find(id);
            if (car == null)
            {
                return NotFound();
            }
            return Ok(car);
        }

        [HttpPost]
        public IActionResult Post(Car car)
        {
            _db.Cars.Add(car);
            _db.SaveChanges();
            // This tells Swagger where to find the newly created car
            return CreatedAtAction(nameof(Get), new { id = car.Id }, car);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var car = _db.Cars.Find(id);
            if (car == null)
            {
                return NotFound();
            }
            _db.Cars.Remove(car);
            _db.SaveChanges();
            return NoContent();
        }

        [HttpDelete]
        public IActionResult DeleteAll()
        {
            var cars = _db.Cars.ToList();
            if (cars.Count == 0)
            {
                return NotFound();
            }
            _db.Cars.RemoveRange(cars);
            _db.SaveChanges();
            return NoContent();
        }
    }
}