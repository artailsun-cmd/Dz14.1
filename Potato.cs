
namespace Dz14._1
{
    internal class Potato : Product
    {
        public decimal Count { get; }

        public Potato(decimal basePrice, decimal count) : base(basePrice)
        {
            Count = count;
        }

        public override decimal Price => BasePrice * Count;
        public override string Name => "Potato";
        
        public override string GetInfo()
        {
            return $"{Name} - Count: {Count} kg * {BasePrice} uah = {Price}  uah";
        }
    }
}
