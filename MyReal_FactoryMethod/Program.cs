using System;
using System.Text;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Tạo mảng các factory
        TinBDSFactory[] factories = new TinBDSFactory[2];
        factories[0] = new NhaFactory();
        factories[1] = new CanHoFactory();

        // Tạo và hiển thị tin
        foreach (var factory in factories)
        {
            TinBDS tin = factory.TaoTinBDS();
            tin.HienThiThongTin();
        }

        Console.ReadKey();
    }
}