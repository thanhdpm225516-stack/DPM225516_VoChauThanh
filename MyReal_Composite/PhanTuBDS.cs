// -----------------------------
// 1️⃣ Component – trừu tượng
// -----------------------------
public abstract class PhanTuBDS
{
    protected string name;

    public PhanTuBDS(string name)
    {
        this.name = name;
    }

    public abstract void Add(PhanTuBDS p);
    public abstract void Remove(PhanTuBDS p);
    public abstract void Display(int depth);
}
