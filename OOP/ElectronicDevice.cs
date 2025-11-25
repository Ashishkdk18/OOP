public abstract class ElectronicDevice
{
    private string brand;
    private double price;

    public string Brand
    {
        get { return brand; }
    }

    public double Price
    {
        get { return price; }
    }

    public ElectronicDevice(string brand, double price)
    {
        this.brand = brand;
        this.price = price;
    }

    public abstract void ShowInfo();
}
