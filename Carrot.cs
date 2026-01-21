

namespace Dz14._1
{
    public class Carrot : Product
    {
        public Carrot(decimal basePrice) : base(basePrice) { }

        public override decimal price => basePrice;

        public override string name => "Carrot";
    }
}