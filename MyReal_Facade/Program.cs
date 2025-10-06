using System;
using System.Text;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        MyRealFacade facade = new MyRealFacade();

        facade.TaoTinVIP();
        facade.DangKyNguoiDungMoi();
        facade.BaoCaoDoanhThu();

        Console.ReadKey();
    }
}