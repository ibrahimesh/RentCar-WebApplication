using System.ComponentModel;

namespace RentCar.Data.Entity
{
    public class Car
    {
        public int Id { get; set; }

        public int Place { get; set; }

        public string Name { get; set; } = null!;       

        public string ImageName { get; set; } = null!;   

        public decimal Price { get; set; } 

        public Category Category { get; set; } = null!;

        public int CategoryId { get; set; }
    }
}
 