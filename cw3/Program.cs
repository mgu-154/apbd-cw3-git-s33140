namespace cw3;

public class Program
{ 
    static void Main(string[] args)
    {   
        Serwis serwis = new Serwis();
        List<Person> persons = new List<Person>();
        List<Equipment> equipments = new List<Equipment>();
        while (true)
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("Service");
            Console.WriteLine("==================================");
            Console.WriteLine("1 - Add new person");
            Console.WriteLine("2 - Add new item to the magazine");
            Console.WriteLine("3 - Show list of clients");
            Console.WriteLine("4 - Show available equipment");
            Console.WriteLine("5 - Borrow equipment");
            Console.WriteLine("6 - Return equipment");
            Console.WriteLine("0 - Close");
            Console.WriteLine("==================================");
            Console.Write("Enter your choice: ");
            
            String input = Console.ReadLine();

            if (input == "0")
            {
                Console.WriteLine("Closing.");
                break;
            }
            
            switch (input)
            {
                case "1":
                    Console.Write("Which type of client do you want to add? (1 - student, 2 - employee): ");
                    string type = Console.ReadLine();
                    Console.Write("Enter name: ");
                    string name = Console.ReadLine();
                    Console.Write("Enter age: ");
                    int age = int.Parse(Console.ReadLine());
                    Console.Write("Enter gender: ");
                    string gender = Console.ReadLine();

                    if (type == "1" || type == "student")
                    {
                        Console.Write("Enter id: ");
                        string id = Console.ReadLine();
                        Console.Write("Enter year: ");
                        int year = int.Parse(Console.ReadLine());

                        persons.Add(new Student(name, age, gender, id, year));
                        Console.WriteLine("Student added successfully.");
                    }
                    else if (type == "2" || type == "employee")
                    {
                        Console.Write($"Is {name} working remotely? (true, false): ");
                        bool isRemote = bool.Parse(Console.ReadLine());
                        Console.Write("Enter job: ");
                        string job = Console.ReadLine();

                        persons.Add(new Employee(name, age, gender, isRemote, job));
                        Console.WriteLine("Employee added successfully.");

                    }
                    else
                        Console.WriteLine("Invalid input. Try again.");

                    break;
                case "2":
                    Console.Write("Enter type of item (laptop, camera, projector): ");
                    string item = Console.ReadLine();
                    Console.Write("Enter name: ");
                    string itemName = Console.ReadLine();
                    Console.Write("Enter price: ");
                    int price = int.Parse(Console.ReadLine());

                    switch (item)
                    {
                        case "laptop":
                            Console.Write("Does your laptop have a touch screen? (true, false): ");
                            bool isTouch = bool.Parse(Console.ReadLine());
                            equipments.Add(new Laptop(itemName, price, isTouch));
                            Console.WriteLine("Laptop added successfully.");
                            break;
                        case "camera":
                            Console.Write("What is the main usage of your camera? : ");
                            string usage = Console.ReadLine();
                            equipments.Add(new Camera(itemName, price, usage));
                            Console.WriteLine("Camera added successfully.");
                            break;
                        case "projector":
                            Console.WriteLine("What is the type of your projector? : ");
                            string projType = Console.ReadLine();
                            equipments.Add(new Projector(itemName, price, projType));
                            Console.WriteLine("Projector added successfully");
                            break;
                        default:
                            Console.WriteLine("Invalid input. Try again.");
                            break;
                    }

                    break;
                case "3":
                    if (persons.Count == 0) Console.WriteLine("List of persons is empty.");
                    foreach (Person person in persons) Console.WriteLine(person.ToString());
                    break;
                case "4":
                    if (equipments.Count == 0) Console.WriteLine("List of equipment is empty.");
                    foreach (Equipment equipment in equipments) Console.WriteLine(equipment.ToString());
                    break;
                case "5":
                    if (persons.Count == 0 || equipments.Count == 0)
                    {
                        Console.WriteLine("Add person or equipment to the list.");
                        break;
                    }
                    Console.WriteLine("Select person by index: ");
                    for (int i = 0; i < persons.Count; i++) 
                    {
                        Console.WriteLine($"{i + 1}. {persons[i]}");
                    }
                    Console.Write("Person index: ");
                    int index1 = int.Parse(Console.ReadLine());
                    
                    Console.WriteLine("Select equipment by index: ");
                    for (int i = 0; i < equipments.Count; i++) 
                    {
                        Console.WriteLine($"{i + 1}. {equipments[i]}");
                    }
                    Console.Write("Equipment index:");
                    int index2 = int.Parse(Console.ReadLine());
                    
                    Console.Write("Enter borrowing date: ");
                    DateTime borrowDate = DateTime.Parse(Console.ReadLine());
                    
                    serwis.Borrow(persons[index1], equipments[index2], borrowDate,  borrowDate.AddDays(14));
                    break;
                case "6":
                    if (persons.Count == 0)
                    {
                        Console.WriteLine("List of persons is empty.");
                        break;
                    }
                    
                    Console.WriteLine("Select person by index: ");
                    for (int i = 0; i < persons.Count; i++) 
                    {
                        Console.WriteLine($"{i}. {persons[i]}");
                    }
                    Console.Write("Person index:");
                    int returnIndex = int.Parse(Console.ReadLine());

                    if (persons[returnIndex].BorrowedItems.Count == 0)
                    {
                        Console.WriteLine("Nothing is borrowed.");
                        break;
                    }
                    
                    Console.WriteLine($"Select item to return from {persons[returnIndex].name} list: ");
                    for (int i = 0; i < persons[returnIndex].BorrowedItems.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {persons[returnIndex].BorrowedItems[i]}");
                    }

                    Console.Write("Item number: ");
                    int itemNumber = int.Parse(Console.ReadLine());
                    Console.Write("Enter return date: ");
                    DateTime returnDate = DateTime.Parse(Console.ReadLine());
                    
                    Borrowed itemToReturn  = persons[returnIndex].BorrowedItems[itemNumber];
                    int daysKept = (returnDate - itemToReturn.dataOd).Days;
                    
                    if (daysKept < 0) daysKept = 0;
                    
                    serwis.Return(persons[returnIndex], itemToReturn, daysKept);
                    
                    break;
            }
        }
    }
}

