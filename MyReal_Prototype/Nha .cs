// -----------------------------
// 2️⃣ Concrete Prototype 1 – Nhà riêng
// -----------------------------
public class Nha : TinBDSPrototype
{
    public Nha(string title) : base(title) { }

    public override TinBDSPrototype Clone()
    {
        return (TinBDSPrototype)this.MemberwiseClone();
    }
}