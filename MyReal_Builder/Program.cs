using System;
using System.Text;
class Program
{
    static void Main()
    {
        // đảm bảo console dùng UTF-8
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        DauBep dauBep = new DauBep();

        BuaAnBuilder buaAnChay = new BuaAnChayBuilder();
        BuaAnBuilder buaAnThit = new BuaAnThitBuilder();

        dauBep.LamBuaAn(buaAnChay);
        BuaAn monChay = buaAnChay.LayKetQua();
        monChay.HienThi();

        dauBep.LamBuaAn(buaAnThit);
        BuaAn monThit = buaAnThit.LayKetQua();
        monThit.HienThi();

        Console.ReadKey();
    }
}