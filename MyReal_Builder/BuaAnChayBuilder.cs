// 3️⃣ Concrete Builder 1 – xây dựng bữa ăn chay
class BuaAnChayBuilder : BuaAnBuilder
{
    private BuaAn _buaAn = new BuaAn();

    public override void ChuanBiMonChinh()
    {
        _buaAn.ThemMon("Cơm rau củ xào");
    }

    public override void ChuanBiDoUong()
    {
        _buaAn.ThemMon("Nước ép cam");
    }

    public override BuaAn LayKetQua()
    {
        return _buaAn;
    }
}