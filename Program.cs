using System;

class Program
{
    static void Main(string[] args)
    {
        // 1. Create LibraryManager object
        LibraryManager library = new LibraryManager();

        // 2. Add items to the library
        library.AddItem(new Novel(1, "The Great Gatsby", "F. Scott Fitzgerald"));
        library.AddItem(new Magazine(2, "National Geographic", 256));
        library.AddItem(new TextBook(3, "Introduction to Algorithms", "MIT Press"));
        library.AddItem(new Novel(4, "1984", "George Orwell"));

        // 3. Create members
        Member alice = new Member("Alice");
        Member bob = new Member("Bob");

        // 4. Register members
        library.RegisterMember(alice);
        library.RegisterMember(bob);

        // 5. Show catalog
        library.ShowCatalog();

        // 6. Borrow items for Alice
        var item1 = library.FindItemById(1);
        var item2 = library.FindItemById(2);
        var item3 = library.FindItemById(3);
        var item4 = library.FindItemById(4);

        if (item1 != null)
            Console.WriteLine(alice.BorrowItem(item1));
        
        if (item2 != null)
            Console.WriteLine(alice.BorrowItem(item2));
        
        if (item3 != null)
            Console.WriteLine(alice.BorrowItem(item3));

        // 7. Try to borrow fourth item (should fail)
        if (item4 != null)
            Console.WriteLine(alice.BorrowItem(item4));

        // 8. Show borrowed items for Alice
        Console.WriteLine($"\nAlice's borrowed items:");
        foreach (var item in alice.GetBorrowedItems())
        {
            Console.WriteLine($"- {item.GetDetails()}");
        }

        // 9. Test returning an item
        if (item1 != null)
            Console.WriteLine(alice.ReturnItem(item1));

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}