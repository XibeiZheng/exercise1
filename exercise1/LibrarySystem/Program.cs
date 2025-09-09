// File: Program.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibrarySystem
{
    #region Core enum + abstract base class
    public enum ItemType { Novel, Magazine, TextBook }

    public abstract class LibraryItem
    {
        public int    Id    { get; }
        public string Title { get; }
        public ItemType Type { get; }

        protected LibraryItem(int id, string title, ItemType type)
        {
            Id    = id;
            Title = title;
            Type  = type;
        }

        public abstract string GetDetails();
    }
    #endregion

    #region Concrete items
    public class Novel : LibraryItem
    {
        public string Author { get; }
        public Novel(int id, string title, string author)
            : base(id, title, ItemType.Novel) => Author = author;

        public override string GetDetails() => $"[Novel] {Title} by {Author}";
    }

    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; }
        public Magazine(int id, string title, int issue)
            : base(id, title, ItemType.Magazine) => IssueNumber = issue;

        public override string GetDetails() => $"[Magazine] {Title}, Issue #{IssueNumber}";
    }

    public class TextBook : LibraryItem
    {
        public string Publisher { get; }
        public TextBook(int id, string title, string publisher)
            : base(id, title, ItemType.TextBook) => Publisher = publisher;

        public override string GetDetails() => $"[TextBook] {Title}, Publisher: {Publisher}";
    }
    #endregion

    #region Member
    public class Member
    {
        public string Name { get; }
        private readonly List<LibraryItem> _borrowedItems = new();

        public Member(string name) => Name = name;

        public string BorrowItem(LibraryItem item)
        {
            if (_borrowedItems.Count >= 3)
                return "You cannot borrow more than 3 items.";

            _borrowedItems.Add(item);
            return $"\"{item.Title}\" has been added to {Name}'s borrowed list.";
        }

        public string ReturnItem(LibraryItem item)
        {
            if (!_borrowedItems.Contains(item))
                return "The item was not in the list of borrowed items.";

            _borrowedItems.Remove(item);
            return $"\"{item.Title}\" has been successfully returned.";
        }

        public IReadOnlyList<LibraryItem> GetBorrowedItems() => _borrowedItems;
    }
    #endregion

    #region Library manager
    public class LibraryManager
    {
        private readonly List<LibraryItem> _catalog = new();
        private readonly List<Member> _members = new();

        public void AddItem(LibraryItem item) => _catalog.Add(item);
        public void RegisterMember(Member member) => _members.Add(member);

        public void ShowCatalog()
        {
            Console.WriteLine("=== Library Catalog ===");
            if (!_catalog.Any())
            {
                Console.WriteLine("Catalog is empty.");
                return;
            }
            foreach (var item in _catalog) Console.WriteLine(item.GetDetails());
        }

        public LibraryItem? FindItemById(int id) => _catalog.Find(i => i.Id == id);
        public Member?       FindMemberByName(string name) => _members.Find(m => m.Name == name);
    }
    #endregion

    #region Program entry-point
    internal class Program
    {
        private static void Main()
        {
            LibraryManager library = new();

            // 1. Populate catalog
            library.AddItem(new Novel(1, "The Hobbit", "J. R. R. Tolkien"));
            library.AddItem(new Magazine(2, "National Geographic", 202));
            library.AddItem(new TextBook(3, "Introduction to Algorithms", "MIT Press"));

            // 2. Register members
            Member alice = new("Alice");
            Member bob   = new("Bob");
            library.RegisterMember(alice);
            library.RegisterMember(bob);

            // 3. Display catalog
            library.ShowCatalog();

            // 4. Alice borrows first 3 items
            for (int id = 1; id <= 3; id++)
            {
                var item = library.FindItemById(id);
                if (item != null) Console.WriteLine(alice.BorrowItem(item));
            }

            // 5. Alice tries to borrow a 4th item → rejection
            var extraNovel = new Novel(4, "Dune", "Frank Herbert");
            Console.WriteLine(alice.BorrowItem(extraNovel));

            // 6. List Alice's current loans
            Console.WriteLine("\nAlice's borrowed items:");
            foreach (var bi in alice.GetBorrowedItems()) Console.WriteLine(bi.GetDetails());
        }
    }
    #endregion
}