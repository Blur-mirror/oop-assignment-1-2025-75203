using RentalCar.Core.Models;


namespace RentalCar.Demo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔═══════════════════════════════════════╗");
            Console.WriteLine("║       CAR RENTAL SYSTEM - DEMO        ║");
            Console.WriteLine("╚═══════════════════════════════════════╝");
            Console.WriteLine();

            //run the rentalDriver demo
            var rentalDriver = new RentalCarDriver();
            rentalDriver.RunDemo();
            Console.WriteLine();
            Console.WriteLine("╔═══════════════════════════════════════╗");
            Console.WriteLine("║            END OF DRIVER DEMO         ║");
            Console.WriteLine("╚═══════════════════════════════════════╝");
            Console.WriteLine();

            //the below is additional demo where I add everything manually in program.cs instead of using the driver.


            // Create a new car
            var car1 = new global::RentalCar.Core.Models.RentalCar( //unsure why it doesn't recognize the namespace without the global:: prefix. I can't figure it out.
                manufacturer: "BMW",
                model: "Series 5",
                bodyType: "Premium",
                registrationNumber: "252D53245",
                assetTag: "CAR001",
                price: 350.00,
                borrowed: false
            );

            var car2 = new global::RentalCar.Core.Models.RentalCar(
              manufacturer: "Skoda",
              model: "FABIA",
              bodyType: "Economy",
              registrationNumber: "212D3334",
              assetTag: "CAR001",
              price: 100.00,
              borrowed: false
          );
            // Display both cars
            car1.Display();
            car2.Display();

            // Borrow Car 1
            Console.WriteLine("➤ Attempting to borrow BMW 5 Series...");
            car1.Borrow();
            Console.WriteLine();

            // Try to borrow car 1 again , this time it should throw and error
            Console.WriteLine("➤ Attempting to borrow BMW 5 Series again...");
            car1.Borrow();
            Console.WriteLine();

            // Check borrowing status
            Console.WriteLine($"➤ BMW 5 Series borrowed? {car1.CheckBorrowed()}");
            Console.WriteLine($"➤ Skoda FABIA borrowed? {car2.CheckBorrowed()}");
            Console.WriteLine();

            // Change price for car 2
            Console.WriteLine("➤ Changing price for Skoda FABIA...");
            car2.ChangePrice(350.00);
            Console.WriteLine($"➤ New price: ${car2.CheckPrice():F2}");
            Console.WriteLine();

            // Return car 1
            Console.WriteLine("➤ Returning BMW 5 Series...");
            car1.returnCar();
            Console.WriteLine();

            // Display final state
            Console.WriteLine("═══ FINAL STATE ═══");
            car1.Display();
            car2.Display();
        }
    }
}
