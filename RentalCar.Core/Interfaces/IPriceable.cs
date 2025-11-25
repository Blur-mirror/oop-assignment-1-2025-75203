namespace RentalCar.Core.Interfaces
{

    //interface for cars that need to have a daily rate.

        public interface IPriceable
    {
        double Price { get; }
        void ChangePrice(double newPrice);
        double CheckPrice();
    }
}
