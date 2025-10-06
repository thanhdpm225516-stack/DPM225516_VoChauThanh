// -----------------------------
// 3️⃣ Adapter – chuyển đổi API cũ sang chuẩn MyReal
// -----------------------------
public class AdapterTinBDS : TinBDS
{
    private TinBDSAPIcu _apiCu = new TinBDSAPIcu();

    public override void HienThi()
    {
        // Có thể làm thêm thao tác trước/sau
        _apiCu.HienThiCu();
    }
}
