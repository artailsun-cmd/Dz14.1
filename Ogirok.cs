namespace Dz14._1
{
    internal class Ogirok : Product
    {
        public decimal Count { get; }

        public Ogirok(decimal basePrice, decimal count) : base(basePrice)
        {
            Count = count;
        }
        public override decimal price => basePrice * Count;
        public override string name => "Ogirok";
        public override string GetInfo()
        {
            return $"{name} - Count: {Count} kg * {basePrice} uah = {price}  uah";
        }
    }
}
