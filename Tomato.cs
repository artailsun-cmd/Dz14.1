
namespace Dz14._1
{
    internal class Tomato : Product

    {
        public Tomato(decimal basePrice) : base(basePrice) { }
        public override decimal Price => BasePrice ;
        public override string Name => "Tomato";   
    }
}
