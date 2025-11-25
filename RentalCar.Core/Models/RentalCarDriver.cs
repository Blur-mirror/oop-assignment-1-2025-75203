using RentalCar.Core.Interfaces;
using RentalCar.Core.Utilities;

namespace RentalCar.Core.Models
{

    public class RentalCarDriver
    {
        public void RunDemo()
        {
            // Create RentalCar objects
            var car1 = new RentalCar("Toyota", "Camry", "Sedan", "TAG001", "REG123", 150.00, false);
            var car2 = new RentalCar("Honda", "Civic", "Sedan", "TAG002", "REG456", 130.00, false);
            var car3 = new RentalCar("Ford", "Escape", "SUV", "TAG003", "REG789", 200.00, false);
            var car4 = new RentalCar("Chevrolet", "Malibu", "Sedan", "TAG004", "REG012", 140.00, false);

            // Display details of each car
            car1.Display();
            car2.Display();
            car3.Display();
            car4.Display();

            // Call methods on the cars
            car1.Borrow();
            car2.ChangePrice(120.00);
            car3.Borrow();
            car3.returnCar();
            car4.Borrow();
        }
    }

}
