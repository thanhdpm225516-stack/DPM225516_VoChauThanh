// -----------------------------
// 3️⃣ Decorator – trừu tượng
// -----------------------------
public abstract class TinDecorator : TinBDS
{
    protected TinBDS tin;

    public void SetTin(TinBDS tin)
    {
        this.tin = tin;
    }

    public override void HienThi()
    {
        tin?.HienThi();
    }
}