class PremiumUIFactory : MyRealUIFactory
{
    public override PropertyCard CreatePropertyCard() => new PremiumPropertyCard();
    public override UIButton CreateButton() => new PremiumButton();
}