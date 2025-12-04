using System;

namespace CarApi.Models
{
    public class Car
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Make { get; set; } = "";
        public string Model { get; set; } = "";
        public DateTime RegistrationExpiry { get; set; }
    }
}
