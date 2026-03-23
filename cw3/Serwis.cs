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
        else
        {
            Console.WriteLine($"{borrowed.name} has been borrowed by {person.name}");
        }

        if (person.BorrowedItems.Count >= person.limit)
        {
            Console.WriteLine($"Person {person.name} is unable to borrow {borrowed.name}, because has already borrowed {person.limit} items");
            return;
        }
        
        borrowed.isBorrowed = true;
        person.BorrowedItems.Add(borrowed);
    }

    public void Return(Person person, Borrowed borrowed, int days)
    {
        Console.WriteLine($"{person.name} wants to return {borrowed.name}");
        if (borrowed.isBorrowed && days <= returnTerm)
        {
            Console.WriteLine($"{person.name} returned {borrowed.name}");
        }

        if (days > returnTerm)
        {
            int count = days - returnTerm;
            double toPay = count * penalty;
            
            Console.WriteLine($"{person.name} has to pay {toPay} for returning {borrowed.name} too late");
        }
    }
}