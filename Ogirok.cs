namespace Dz14._1
{
    internal class Ogirok : Product
    {
        public decimal Count { get; }

        public Ogirok(decimal basePrice, decimal count) : base(basePrice)
        {
            Count = count;
        }
        public override decimal Price => BasePrice * Count;
        public override string Name => "Ogirok";
        public override string GetInfo()
        {
            return $"{Name} - Count: {Count} kg * {BasePrice} uah = {Price}  uah";
        }
    }
}
