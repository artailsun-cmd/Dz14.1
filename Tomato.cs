
namespace Dz14._1
{
    internal class Tomato : Product

    {
        public Tomato(decimal basePrice) : base(basePrice) { }
        public override decimal price => basePrice ;
        public override string name => "Tomato";   
    }
}
