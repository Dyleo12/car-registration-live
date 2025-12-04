using System;
using System.Collections.Generic;
using CarApi.Models;

namespace CarApi.Services
{
    public class CarRepository
    {
        public List<Car> Cars { get; } = new()
        {
            new Car { Make = "Toyota", Model = "Corolla", RegistrationExpiry = DateTime.UtcNow.AddDays(15) },
            new Car { Make = "Toyota", Model = "Camry", RegistrationExpiry = DateTime.UtcNow.AddDays(-3) },
            new Car { Make = "Honda", Model = "Civic", RegistrationExpiry = DateTime.UtcNow.AddDays(45) },
            new Car { Make = "Honda", Model = "Accord", RegistrationExpiry = DateTime.UtcNow.AddDays(-10) },
            new Car { Make = "Mazda", Model = "Mazda 3", RegistrationExpiry = DateTime.UtcNow.AddDays(5) },
            new Car { Make = "Mazda", Model = "CX-5", RegistrationExpiry = DateTime.UtcNow.AddDays(-1) },
            new Car { Make = "Ford", Model = "Focus", RegistrationExpiry = DateTime.UtcNow.AddDays(20) },
            new Car { Make = "Ford", Model = "Ranger", RegistrationExpiry = DateTime.UtcNow.AddDays(-7) },
            new Car { Make = "Hyundai", Model = "i30", RegistrationExpiry = DateTime.UtcNow.AddDays(60) },
            new Car { Make = "Hyundai", Model = "Tucson", RegistrationExpiry = DateTime.UtcNow.AddDays(-20) },
        };
    }
}
