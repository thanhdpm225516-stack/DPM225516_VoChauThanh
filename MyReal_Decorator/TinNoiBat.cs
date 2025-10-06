// -----------------------------
// 5️⃣ ConcreteDecoratorB – Tin Nổi bật
// -----------------------------
public class TinNoiBat : TinDecorator
{
    public override void HienThi()
    {
        base.HienThi();
        Console.WriteLine("🔥 Đây là tin nổi bật!");
    }
}
