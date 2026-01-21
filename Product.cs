namespace Dz14._1
{
    public abstract class Product
    {
        protected decimal BasePrice;

        protected Product(decimal basePrice)
        {
            BasePrice = basePrice;
        }
        public abstract decimal Price { get; }

        public abstract string Name { get; }

        public virtual string GetInfo()
        {
            return $"{Name} - Price: {Price} uah";
        }
    }
}
