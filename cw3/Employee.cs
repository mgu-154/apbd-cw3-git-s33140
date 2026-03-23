namespace cw3;

public class Employee : Person
{
    public string job { get; set; }
    public bool isRemote { get; set; }

    public Employee(string name, int age, string gender, bool isRemote, string job) : base(name, age, gender)
    {
        this.job = job;
        this.isRemote = isRemote;
    }

    public override int limit => 5;

    public override string ToString()
    {
        return $"{base.ToString()}, job: {job}, isRemote: {isRemote}";
    }
}