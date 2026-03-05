namespace RentCar.Data.Entity
{
    public class Category
    {

        List<Car> Cars { get; set; } = [];

        public int Id { get; set; }

        public string Name { get; set; } = null!;


    }
}
