using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        TinBDS tin = new TinChiTiet();

        // Hiển thị ngang
        tin.HienThi = new HienThiNgang();
        tin.Show("Nhà riêng 3 phòng ngủ, giá 2 tỷ");

        // Hiển thị dọc
        tin.HienThi = new HienThiDoc();
        tin.Show("Căn hộ cao cấp 2 phòng ngủ, giá 1.5 tỷ");

        Console.ReadKey();
    }
}