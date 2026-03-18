namespace cw3;

public class Serwis
{

    public void Borrow(Person person, Borrowed borrowed)
    {
        Console.WriteLine($"{person.name} has borrowed {borrowed.name}");
        if (borrowed.isBorrowed)
        {
            Console.WriteLine($"{borrowed.name} is already borrowed");
            return;
        }
    }
}