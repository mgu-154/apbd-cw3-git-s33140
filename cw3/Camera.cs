namespace cw3;

public class Camera : Equipment
{
    public string usage { get; set; }
    
    public Camera(string name, double price, string usage) : base(name, price)
        {
        this.usage = usage;
        }
    
    public override string ToString()
    {
        return $"Camera: {base.ToString()}, usage: {usage}";
    }
}