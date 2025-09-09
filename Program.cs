// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public enum ItemType
    {
        Novels,
        Magazine,
        TextBook
    }
    public abstract class LibraryItem
    {
        private readonly int id;
        private readonly string title;
        private readonly ItemType itemType;

        public int Id => id;
        public string Title => title;
        public ItemType ItemType => itemType;

        protected LibraryItem(int id, string title, ItemType itemType)
        {
            this.id = id;
            this.title = title;
            this.itemType = itemType;
        }

        public abstract string GetDetails();
    }

    public class Novel : LibraryItem
    {
        private readonly string author;

        public string Author => author;

        public Novel(int id, string title, string author) 
            : base(id, title, ItemType.Novels)
        {
            this.author = author;
        }

        public override string GetDetails()
        {
            return $"Title: {Title}, Author: {Author}";
        }
    }

    public class Magazine : LibraryItem
    {
        private readonly int issueNumber;

        public int IssueNumber => issueNumber;

        public Magazine(int id, string title, int issueNumber) 
            : base(id, title, ItemType.Magazine)
        {
            this.issueNumber = issueNumber;
        }

        public override string GetDetails()
        {
            return $"Title: {Title}, Issue Number: {IssueNumber}";
        }
    }

    public class TextBook : LibraryItem
    {
        private readonly string publisher;

        public string Publisher => publisher;

        public TextBook(int id, string title, string publisher) 
            : base(id, title, ItemType.TextBook)
        {
            this.publisher = publisher;
        }

        public override string GetDetails()
        {
            return $"Title: {Title}, Publisher: {Publisher}";
        }
    }

    public class Member
    {
        private readonly string name;
        private readonly List<LibraryItem> borrowedItems;

        public string Name => name;

        public Member(string name)
        {
            this.name = name;
            borrowedItems = new List<LibraryItem>();
        }

        public string BorrowItem(LibraryItem item)
        {
            if (borrowedItems.Count >= 3)
            {
                return "You cannot borrow more than 3 items.";
            }

            borrowedItems.Add(item);
            return $"{item.Title} has been added to the member's list of borrowed books.";
        }

        public string ReturnItem(LibraryItem item)
        {
            if (borrowedItems.Contains(item))
            {
                borrowedItems.Remove(item);
                return $"{item.Title} has been successfully returned.";
            }
            else
            {
                return "The item was not in the list of borrowed items.";
            }
        }

        public List<LibraryItem> GetBorrowedItems()
        {
            return borrowedItems;
        }
    }

    public class LibraryManager
    {
        private List<LibraryItem> catalog;
        private List<Member> members;

        public LibraryManager()
        {
            catalog = new List<LibraryItem>();
            members = new List<Member>();
        }

        public void AddItem(LibraryItem item)
        {
            catalog.Add(item);
        }

        public void RegisterMember(Member member)
        {
            members.Add(member);
        }

        public void ShowCatalog()
        {
            Console.WriteLine("=== Library Catalog ===");
            foreach (var item in catalog)
            {
                Console.WriteLine(item.GetDetails());
            }
            Console.WriteLine("=======================");
        }

        public LibraryItem? FindItemById(int id)
        {
            return catalog.Find(i => i.Id == id);
        }

        public Member? FindMemberByName(string name)
        {
            return members.Find(m => m.Name == name);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            LibraryManager library = new LibraryManager();

            Novel novel1 = new Novel(1, "Journey to The West", "Cheng'en Wu");
            Novel novel2 = new Novel(2, "To Kill a Mockingbird", "Harper Lee");
            Magazine magazine1 = new Magazine(3, "National Geographic", 256);
            TextBook textbook1 = new TextBook(4, "Introduction to Algorithms", "MIT Press");

            library.AddItem(novel1);
            library.AddItem(novel2);
            library.AddItem(magazine1);
            library.AddItem(textbook1);

            Member alice = new Member("Alice");
            Member bob = new Member("Bob");

            library.RegisterMember(alice);
            library.RegisterMember(bob);

            Console.WriteLine("Showing catalog:");
            library.ShowCatalog();

            Console.WriteLine("\nBorrowing items for Alice:");
            LibraryItem? item1 = library.FindItemById(1);
            if (item1 != null)
                Console.WriteLine(alice.BorrowItem(item1));

            LibraryItem? item2 = library.FindItemById(2);
            if (item2 != null)
                Console.WriteLine(alice.BorrowItem(item2));

            LibraryItem? item3 = library.FindItemById(3);
            if (item3 != null)
                Console.WriteLine(alice.BorrowItem(item3));

            Console.WriteLine("\nTrying to borrow a fourth item:");
            Novel newNovel = new Novel(5, "1984", "George Orwell");
            library.AddItem(newNovel);
            Console.WriteLine(alice.BorrowItem(newNovel));

            Console.WriteLine($"\nItems borrowed by Alice:");
            foreach (var item in alice.GetBorrowedItems())
            {
                Console.WriteLine($"- {item.GetDetails()}");
            }

            Console.WriteLine("\nReturning an item:");
            if (item1 != null)
                Console.WriteLine(alice.ReturnItem(item1));

            Console.WriteLine("\nProgram completed successfully!");
        }
    }
}
