

namespace Dz14._1
{
    public class Carrot : Product
    {
        public Carrot(decimal basePrice) : base(basePrice) { }

        public override decimal Price => BasePrice;

        public override string Name => "Carrot";
    }
}