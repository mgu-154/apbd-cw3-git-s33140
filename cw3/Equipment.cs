namespace cw3;

public class Equipment
{
    public string name { get; set; }
    public double price { get; set; }
    
    public Equipment(string name, double price)
    {
        this.name = name;
        this.price = price;
    }

    public override string ToString()
    {
        return $"{name}: {price}";
    }
}