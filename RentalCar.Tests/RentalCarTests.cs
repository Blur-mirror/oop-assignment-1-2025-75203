using Xunit;
using RentalCar.Core.Models;
using System;

namespace RentalCar.Tests
{
    public class RentalCarTests
    {
        // Helper method to create a valid Rental Car
        private global::RentalCar.Core.Models.RentalCar CreateValidRentalCar()
        {
            return new global::RentalCar.Core.Models.RentalCar(
                manufacturer: "BMW",
                model: "Series 5",
                bodyType: "Premium",
                registrationNumber: "Registration",
                assetTag: "CAR001",
                price: 350.00,
                borrowed: false
            );
        }

        [Fact]
        public void Constructor_WithValidParameters_CreatesInstance()
        {
            // Arrange & Act
            var car = CreateValidRentalCar();

            // Assert
            Assert.Equal("BMW", car.Manufacturer);
            Assert.Equal("Series 5", car.Model);
            Assert.Equal("Premium", car.BodyType);
            Assert.Equal("Registration", car.RegistrationNumber);
            Assert.Equal("CAR001", car.AssetTag);
            Assert.Equal(350.00, car.Price);
            Assert.False(car.Borrowed);
        }

        [Theory]
        [InlineData("", "Series 3", "Premium", "252D53245", "CAR001", 300.00)]
        [InlineData(" ", "Series 3", "Premium", "252D53245", "CAR001", 300.00)]
        [InlineData(null, "Series 3", "Premium", "252D53245", "CAR001", 300.00)]
        public void Constructor_WithInvalidManufacturer_ThrowsArgumentException(
            string manufacturer, string model, string bodyType, string registrationNumber, string assetTag, double price)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new global::RentalCar.Core.Models.RentalCar(manufacturer, model, bodyType, registrationNumber, assetTag, price, false));
        }

        [Theory]
        [InlineData(" Skoda", "", "Economy", "212D3334", "CAR002", 100.00)]
        [InlineData(" Skoda", null, "Economy", "212D3334", "CAR002", 100.00)]
        public void Constructor_WithInvalidModel_ThrowsArgumentException(
            string manufacturer, string model, string bodyType, string registrationNumber, string assetTag, double price)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new global::RentalCar.Core.Models.RentalCar(manufacturer, model, bodyType, registrationNumber, assetTag, price, false));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        [InlineData(-0.01)]
        public void Constructor_WithNonPositivePrice_ThrowsArgumentException(double price)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new global::RentalCar.Core.Models.RentalCar("BMW", "Series 5", "Premium", "252D53245", "CAR001", price, false));
        }

        [Fact]
        public void Borrow_WhenAvailable_SetsBorrowToTrue()
        {
            // Arrange
            var car = CreateValidRentalCar();

            // Act
            car.Borrow();

            // Assert
            Assert.True(car.CheckBorrowed());
        }


    }
}
