// -----------------------------
// 1. Abstract Factory
// -----------------------------
abstract class MyRealUIFactory
{
    public abstract PropertyCard CreatePropertyCard();
    public abstract UIButton CreateButton();
}