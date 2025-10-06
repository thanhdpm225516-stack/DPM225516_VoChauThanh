// -----------------------------
// 2. Concrete Factories
// -----------------------------
class BasicUIFactory : MyRealUIFactory
{
    public override PropertyCard CreatePropertyCard() => new BasicPropertyCard();
    public override UIButton CreateButton() => new BasicButton();
}