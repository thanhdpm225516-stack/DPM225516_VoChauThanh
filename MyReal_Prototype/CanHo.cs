// -----------------------------
// 3️⃣ Concrete Prototype 2 – Căn hộ
// -----------------------------
public class CanHo : TinBDSPrototype
{
    public CanHo(string title) : base(title) { }

    public override TinBDSPrototype Clone()
    {
        return (TinBDSPrototype)this.MemberwiseClone();
    }
}