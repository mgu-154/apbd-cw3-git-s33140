namespace cw3;

public class Equipment
{
    public string name { get; set; }
    public double price { get; set; }
    
    public bool isBorrowed { get; set; }
    
    public Equipment(string name, double price)
    {
        this.name = name;
        this.price = price;
        isBorrowed = false;
    }

    public override string ToString()
    {
        return $"{name}: {price}, isBorrowed: {isBorrowed}";
    }
}