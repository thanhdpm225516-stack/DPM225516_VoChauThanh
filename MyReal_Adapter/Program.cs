using System;
using System.Text;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Client chỉ gọi HienThi() chuẩn MyReal
        TinBDS tin = new AdapterTinBDS();
        tin.HienThi();

        Console.ReadKey();
    }
}