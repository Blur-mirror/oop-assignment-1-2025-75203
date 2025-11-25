namespace RentalCar.Core.Utilities
{

    /// Helper class for validation operations

    public static class ValidationHelper
    {

        /// Validates that a string is not null, empty, or just a blank
        public static void ValidateNonEmptyString(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    $"{parameterName} cannot be null, empty, or whitespace.",
                    parameterName);
            }
        }

        /// Validates that the price is positive
        public static void ValidatePositivePrice(double price, string parameterName)
        {
            if (price <= 0)
            {
                throw new ArgumentException(
                    $"{parameterName} must be greater than zero. Provided value: {price}",
                    parameterName);
            }
        }
    }
}
