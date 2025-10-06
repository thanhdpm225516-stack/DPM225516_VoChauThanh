// -----------------------------
// 3️⃣ Leaf – Tin bất động sản
// -----------------------------
public class TinBDS : PhanTuBDS
{
    public TinBDS(string name) : base(name) { }

    public override void Add(PhanTuBDS p)
    {
        Console.WriteLine("Không thể thêm vào tin BDS");
    }

    public override void Remove(PhanTuBDS p)
    {
        Console.WriteLine("Không thể xóa tin BDS");
    }

    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + name);
    }
}
