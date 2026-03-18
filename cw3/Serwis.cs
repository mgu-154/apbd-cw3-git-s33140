namespace cw3;

public class Serwis
{
    public int returnTerm = 14;
    public double penalty = 4.49;
    public void Borrow(Person person, Borrowed borrowed)
    {
        Console.WriteLine($"{person.name} wants to borrow {borrowed.name}");
        if (borrowed.isBorrowed)
        {
            Console.WriteLine($"{borrowed.name} is already borrowed");
            return;
        }

        if (person.BorrowedItems.Count >= person.limit)
        {
            Console.WriteLine($"Person {person.name} is unable to borrow {borrowed.name}, because has already borrowed {person.limit} items");
            return;
        }
    }
}