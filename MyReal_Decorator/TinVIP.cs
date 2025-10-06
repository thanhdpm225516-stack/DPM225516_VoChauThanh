// -----------------------------
// 4️⃣ ConcreteDecoratorA – Tin VIP
// -----------------------------
public class TinVIP : TinDecorator
{
    public override void HienThi()
    {
        base.HienThi();
        Console.WriteLine("⭐ Đây là tin VIP!");
    }
}
