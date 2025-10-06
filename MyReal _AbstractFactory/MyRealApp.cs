
// -----------------------------
// 6. Client
// -----------------------------
class MyRealApp
{
    private readonly PropertyCard _card;
    private readonly UIButton _button;

    public MyRealApp(MyRealUIFactory factory)
    {
        _card = factory.CreatePropertyCard();
        _button = factory.CreateButton();
    }

    public void RenderUI()
    {
        _card.Display();
        _button.Render();
    }
}
