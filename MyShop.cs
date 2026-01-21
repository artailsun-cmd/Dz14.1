
namespace Dz14._1
{
    internal class MyShop
    {
        private readonly List<Product> _products = new List<Product>();

        public void AddProducts(IEnumerable<Product> products)
        {
            _products.AddRange(products);
        }

        public void PrintProductsInfo()
        {
            decimal totalPrice = 0;

            Console.WriteLine("Shop list:");
            ;

            foreach (var product in _products)
            {
                Console.WriteLine(product.GetInfo());
                totalPrice += product.Price;
            }

           ;
            Console.WriteLine($"ЗTotal price: {totalPrice} uah");
        }
    }
}