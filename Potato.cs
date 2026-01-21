
namespace Dz14._1
{
    internal class Potato : Product
    {
        public decimal Count { get; }

        public Potato(decimal basePrice, decimal count) : base(basePrice)
        {
            Count = count;
        }

        public override decimal price => basePrice * Count;
        public override string name => "Potato";
        
        public override string GetInfo()
        {
            return $"{name} - Count: {Count} kg * {basePrice} uah = {price}  uah";
        }
    }
}
