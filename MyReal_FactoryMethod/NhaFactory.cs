// -----------------------------
// 3️⃣ Concrete Creators (Factory cụ thể)
// -----------------------------
class NhaFactory : TinBDSFactory
{
    public override TinBDS TaoTinBDS()
    {
        return new Nha();
    }
}
