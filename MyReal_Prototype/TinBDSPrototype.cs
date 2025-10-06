// -----------------------------
// 1️⃣ Prototype (Tin bất động sản)
// -----------------------------
public abstract class TinBDSPrototype
{
    protected string title;

    public TinBDSPrototype(string title)
    {
        this.title = title;
    }

    public string Title
    {
        get { return title; }
    }

    public abstract TinBDSPrototype Clone();
}