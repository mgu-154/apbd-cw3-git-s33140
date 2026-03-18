namespace cw3;

public abstract class Person
{
    public string name { get; set; }
    public int age { get; set; }
    public string gender { get; set; }

    public Person(string name, int age, string gender)
    {
        this.name = name;
        this.age = age;
        this.gender = gender;
        BorrowedItems = new List<Borrowed>();
    }
    
    public List<Borrowed> BorrowedItems { get; set; }
    
    public abstract int limit {get;}
    public override string ToString()
    {
        return $"Name: {name}, Age: {age}, Gender: {gender}";
    }
}