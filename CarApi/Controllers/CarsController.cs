using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using CarApi.Models;
using CarApi.Services;

namespace CarApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarsController : ControllerBase
    {
        private readonly CarRepository _repo;
        public CarsController(CarRepository repo) => _repo = repo;

        // Get cars by make
        [HttpGet]
        public IEnumerable<Car> Get([FromQuery] string? make)
        {
            var q = _repo.Cars.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(make))
            {
                q = q.Where(c => c.Make.Equals(make, StringComparison.OrdinalIgnoreCase));
            }
            return q;
        }

      
    }
}
