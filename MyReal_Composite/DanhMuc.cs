// -----------------------------
// 2️⃣ Composite – Danh mục
// -----------------------------
public class DanhMuc : PhanTuBDS
{
    List<PhanTuBDS> children = new List<PhanTuBDS>();

    public DanhMuc(string name) : base(name) { }

    public override void Add(PhanTuBDS p)
    {
        children.Add(p);
    }

    public override void Remove(PhanTuBDS p)
    {
        children.Remove(p);
    }

    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + name);
        foreach (var child in children)
        {
            child.Display(depth + 2);
        }
    }
}