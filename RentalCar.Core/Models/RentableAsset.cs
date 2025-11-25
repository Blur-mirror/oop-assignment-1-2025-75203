namespace RentalCar.Core.Models
{

    /// Abstract base class for all rentable assets

    public abstract class RentableAsset
    {
        public string AssetTag { get; protected set; }

        public bool Borrowed { get; protected set; }

        protected RentableAsset(string assetTag)
        {
            if (string.IsNullOrWhiteSpace(assetTag))
            {
                throw new ArgumentException("Asset Tag cannot be empty or whitespace.", nameof(assetTag));

            }

            AssetTag = assetTag;
            Borrowed = false;
        }
        //borrows the asset making it unavailable and checks if it's already borrowed
        public virtual void Borrow()
        {
            if (Borrowed)
            {
                Console.WriteLine($"Error: Asset {AssetTag} is already borrowed and unavailable.");
                return;
            }
            Borrowed = true;
            Console.WriteLine($"Asset {AssetTag} has been successfully borrowed.");
        }
        //returns the asset to make it available
        public virtual void returnRentalCar()
        {
            Borrowed = false;
            Console.WriteLine($"Asset {AssetTag} has been returned and is now available.");
        }

        //check if the asset is borrowed
        public bool CheckBorrowed() => Borrowed;

        //This displays basic asset information.
        public abstract void Display();
    }
}
