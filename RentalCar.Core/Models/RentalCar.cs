using RentalCar.Core.Interfaces;
using RentalCar.Core.Utilities;

namespace RentalCar.Core.Models
{

    //represent a car available for rental

    public class RentalCar : RentableAsset, IPriceable
    {
        public string Manufacturer { get; private set; }
        public string Model { get; private set; }
        public string BodyType { get; private set; }
        public string RegistrationNumber { get; private set; }

        public double Price { get; private set; }

        //constructor to initialize  car properties

        public RentalCar(
        string manufacturer,

        string model,

        string bodyType,

        string assetTag,

        string registrationNumber,

        double price,

        bool borrowed) : base(assetTag)
        {
            //validate all string parameters are not empty or a blank space
            ValidationHelper.ValidateNonEmptyString(manufacturer, nameof(manufacturer));
            ValidationHelper.ValidateNonEmptyString(model, nameof(model));
            ValidationHelper.ValidateNonEmptyString(bodyType, nameof(bodyType));
            ValidationHelper.ValidateNonEmptyString(registrationNumber, nameof(registrationNumber));

            //validate price is non-negative
            ValidationHelper.ValidatePositivePrice(price, nameof(price));

            Manufacturer = manufacturer;
            Model = model;
            BodyType = bodyType;
            RegistrationNumber = registrationNumber;
            Price = price;
            Borrowed = borrowed;

        }

        //borrows the car
        public override void Borrow()
        {
            base.Borrow();
        }

        //returns the car rented
        public void returnCar()
        {
            base.returnRentalCar();
        }

        //changes the price

        public void ChangePrice(double newPrice)
        {
            ValidationHelper.ValidatePositivePrice(newPrice, nameof(newPrice));
            Price = newPrice;
            Console.WriteLine($"Price for {Manufacturer} {Model} {BodyType} {RegistrationNumber} updated to ${newPrice:F2}");
        }

        //returns the current price
        public double CheckPrice() => Price;

        //displays all the car information with some formatting

        public override void Display()
        {
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("         RENTAL CAR DETAILS");
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine($"Manufacturer:       {Manufacturer}");
            Console.WriteLine($"Model:              {Model}");
            Console.WriteLine($"BodyType:           {BodyType}");
            Console.WriteLine($"REG:                {RegistrationNumber}");
            Console.WriteLine($"Asset Tag:          {AssetTag}");
            Console.WriteLine($"Price:              ${Price:F2}");
            Console.WriteLine($"Borrowed:             {(Borrowed ? "Yes" : "No")}");
            Console.WriteLine();
        }
    }
}
