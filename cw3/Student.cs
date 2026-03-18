namespace cw3;

public class Student : Person
{
    public string id { get; set; }
    public int year { get; set; }
    
    public Student(string name, int age, string gender, string id, int year) : base(name, age, gender)
    {
        this.id = id;
        this.year = year;
    }

    public override int limit => 2;

    public override string ToString()
    {
        return $"{base.ToString()}, id: {id}, Year: {year}";
    }
    
    
}