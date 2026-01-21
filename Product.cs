namespace Dz14._1
{
    public abstract class Product
    {
        protected decimal basePrice;

        protected Product(decimal basePrice)
        {
            basePrice = basePrice;
        }
        public abstract decimal price { get; }

        public abstract string name { get; }

        public virtual string GetInfo()
        {
            return $"{name} - Price: {price} uah";
        }
    }
}
