// -----------------------------
// 2️⃣ ConcreteComponent – tin cơ bản
// -----------------------------
public class TinBDSCoBan : TinBDS
{
    private string title;

    public TinBDSCoBan(string title)
    {
        this.title = title;
    }

    public override void HienThi()
    {
        Console.WriteLine($"Tin: {title}");
    }
}
