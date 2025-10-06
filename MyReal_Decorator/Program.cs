using System;
using System.Text;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Tin cơ bản
        TinBDS tin = new TinBDSCoBan("Nhà riêng 3PN – 2 tỷ");

        // Thêm decorator VIP và Nổi bật
        TinVIP vip = new TinVIP();
        vip.SetTin(tin);

        TinNoiBat noiBat = new TinNoiBat();
        noiBat.SetTin(vip);

        // Hiển thị tin với các decorator
        noiBat.HienThi();

        Console.ReadKey();
    }
}