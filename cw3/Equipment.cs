namespace cw3;

public class Equipment : Borrowed
{
    public string name { get; set; }
    public double price { get; set; }
    
    public bool isBorrowed { get; set; }
    public DateTime dataOd { get; set; }
    public DateTime dataDo { get; set; }
    
    public Equipment(string name, double price)
    {
        this.name = name;
        this.price = price;
        isBorrowed = false;
    }

    public void showInfo()
    {
        Console.WriteLine(ToString());
    }

    public override string ToString()
    {
        return $"{name}: {price}, isBorrowed: {isBorrowed}";
    }
}