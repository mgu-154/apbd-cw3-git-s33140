namespace cw3;

public class Laptop : Equipment
{
    public bool isTouch;
    
    public Laptop(string name, double price, bool isTouch) : base(name, price)
    {
        this.isTouch = isTouch;
    }

    public override string ToString()
    {
        return $"Laptop: {base.ToString()}, isTouch: {isTouch}";
    }
    
}