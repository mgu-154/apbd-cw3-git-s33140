namespace cw3;

public class Projector : Equipment
{   
    public string type { get; set; }

    public Projector(string name, double price, string type) : base(name, price)
    {
        this.type = type;
    }

    public override string ToString()
    {
        return $"Projector: {base.ToString()}, type: {type}";
    }
}