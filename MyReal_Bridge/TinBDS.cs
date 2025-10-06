// -----------------------------
// 2️⃣ Abstraction – loại tin
// -----------------------------
public class TinBDS
{
    protected HienThi hienThi;

    public HienThi HienThi
    {
        set { hienThi = value; }
    }

    public virtual void Show(string tin)
    {
        hienThi.Operation();
    }
}
