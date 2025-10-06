// 4️⃣ Concrete Builder 2 – xây dựng bữa ăn mặn
class BuaAnThitBuilder : BuaAnBuilder
{
    private BuaAn _buaAn = new BuaAn();

    public override void ChuanBiMonChinh()
    {
        _buaAn.ThemMon("Cơm sườn nướng");
    }

    public override void ChuanBiDoUong()
    {
        _buaAn.ThemMon("Coca Cola");
    }

    public override BuaAn LayKetQua()
    {
        return _buaAn;
    }
}