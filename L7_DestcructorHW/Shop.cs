enum ShopType
{
    Grocery,
    Electronics,
    Clothing,
    Shoes
}

internal class Shop : IDisposable
{
    private string _shopName;
    private string _location;
    private ShopType _shopType;

    public Shop(string shopName, string location, ShopType shopType)
    {
        _shopName = shopName;
        _location = location;
        _shopType = shopType;
        System.Console.WriteLine($"Constructor called: {_shopName}, {_location}, {_shopType} ");
    }
    ~Shop()
    {
        System.Console.WriteLine($"Destructor called: {_shopName}, {_location}, {_shopType}");
    }
    public void Dispose()
    {
        System.Console.WriteLine($"Disposing resources for: {_shopName}, {_location}, {_shopType}");
    }

}
