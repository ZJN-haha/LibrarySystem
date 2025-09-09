public enum ItemType
{
    Novels,
    Magazine,
    TextBook
}

public abstract class LibraryItem
{
    private readonly int _id;
    private readonly string _title;
    public ItemType Type { get; }

    public int Id => _id;
    public string Title => _title;

    public LibraryItem(int id, string title, ItemType type)
    {
        _id = id;
        _title = title;
        Type = type;
    }

    public abstract string GetDetails();
}

public class Novel : LibraryItem
{
    private readonly string _author;
    public string Author => _author;

    public Novel(int id, string title, string author)
        : base(id, title, ItemType.Novels)
    {
        _author = author;
    }

    public override string GetDetails()
    {
        return $"Novel: {Title} by {Author}";
    }
}

public class Magazine : LibraryItem
{
    private readonly int _issueNumber;
    public int IssueNumber => _issueNumber;

    public Magazine(int id, string title, int issueNumber)
        : base(id, title, ItemType.Magazine)
    {
        _issueNumber = issueNumber;
    }

    public override string GetDetails()
    {
        return $"Magazine: {Title}, Issue #{IssueNumber}";
    }
}

public class TextBook : LibraryItem
{
    private readonly string _publisher;
    public string Publisher => _publisher;

    public TextBook(int id, string title, string publisher)
        : base(id, title, ItemType.TextBook)
    {
        _publisher = publisher;
    }

    public override string GetDetails()
    {
        return $"TextBook: {Title}, Published by {Publisher}";
    }
}

public class Member
{
    private readonly string _name;
    private readonly List<LibraryItem> _borrowedItems = new List<LibraryItem>();

    public string Name => _name;

    public Member(string name)
    {
        _name = name;
    }

    public string BorrowItem(LibraryItem item)
    {
        if (_borrowedItems.Count >= 3)
        {
            return "You cannot borrow more than 3 items.";
        }
        _borrowedItems.Add(item);
        return $"{item.Title} has been added to {_name}'s borrowed items.";
    }

    public string ReturnItem(LibraryItem item)
    {
        if (_borrowedItems.Contains(item))
        {
            _borrowedItems.Remove(item);
            return $"{item.Title} has been successfully returned.";
        }
        return $"{item.Title} was not in {_name}'s borrowed items.";
    }

    public List<LibraryItem> GetBorrowedItems()
    {
        return _borrowedItems;
    }
}

public class LibraryManager
{
    private readonly List<LibraryItem> _catalog = new List<LibraryItem>();
    private readonly List<Member> _members = new List<Member>();

    public void AddItem(LibraryItem item)
    {
        _catalog.Add(item);
    }

    public void RegisterMember(Member member)
    {
        _members.Add(member);
    }

    public void ShowCatalog()
    {
        Console.WriteLine("Library Catalog:");
        foreach (var item in _catalog)
        {
            Console.WriteLine(item.GetDetails());
        }
    }

    public LibraryItem? FindItemById(int id) => _catalog.Find(i => i.Id == id);

    public Member? FindMemberByName(string name) => _members.Find(m => m.Name == name);
}

class Program
{
    static void Main(string[] args)
    {
        // 创建图书馆管理器
        LibraryManager library = new LibraryManager();

        // 添加物品到目录
        library.AddItem(new Novel(1, "The Great Gatsby", "F. Scott Fitzgerald"));
        library.AddItem(new Magazine(2, "National Geographic", 2023));
        library.AddItem(new TextBook(3, "C# Programming", "O'Reilly Media"));

        // 创建并注册成员
        Member alice = new Member("Alice");
        Member bob = new Member("Bob");
        library.RegisterMember(alice);
        library.RegisterMember(bob);

        // 显示目录
        library.ShowCatalog();

        // Alice借阅物品
        LibraryItem? item1 = library.FindItemById(1);
        if (item1 != null) Console.WriteLine(alice.BorrowItem(item1));

        LibraryItem? item2 = library.FindItemById(2);
        if (item2 != null) Console.WriteLine(alice.BorrowItem(item2));

        LibraryItem? item3 = library.FindItemById(3);
        if (item3 != null) Console.WriteLine(alice.BorrowItem(item3));

        // 尝试借阅第4个物品（触发限制）
        Novel newNovel = new Novel(4, "1984", "George Orwell");
        library.AddItem(newNovel);
        Console.WriteLine(alice.BorrowItem(newNovel)); // 应提示无法借阅超过3个
    }
}