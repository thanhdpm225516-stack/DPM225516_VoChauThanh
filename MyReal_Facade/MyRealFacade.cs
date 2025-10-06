public class MyRealFacade
{
    private QuanLyTin tin;
    private QuanLyNguoiDung nguoiDung;
    private QuanLyThanhToan thanhToan;
    private ThongKe thongKe;

    public MyRealFacade()
    {
        tin = new QuanLyTin();
        nguoiDung = new QuanLyNguoiDung();
        thanhToan = new QuanLyThanhToan();
        thongKe = new ThongKe();
    }

    public void TaoTinVIP()
    {
        Console.WriteLine("\nTạo tin VIP ----");
        tin.TaoTinMoi();
        thanhToan.ThanhToanVIP();
    }

    public void DangKyNguoiDungMoi()
    {
        Console.WriteLine("\nĐăng ký người dùng mới ----");
        nguoiDung.DangKyNguoiDung();
        nguoiDung.CapQuyen();
    }

    public void BaoCaoDoanhThu()
    {
        Console.WriteLine("\nBáo cáo doanh thu ----");
        thongKe.BaoCaoDoanhThu();
    }
}
