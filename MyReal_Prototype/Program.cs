using System;   
class Program
{
    static void Main()
    {

        // Tạo prototype gốc
        Nha nhaGoc = new Nha("Nhà riêng 3 phòng ngủ");
        CanHo canHoGoc = new CanHo("Căn hộ cao cấp 2 phòng ngủ");

        // Clone từ prototype
        TinBDSPrototype nhaClone = nhaGoc.Clone();
        TinBDSPrototype canHoClone = canHoGoc.Clone();

        Console.WriteLine("Đã clone: {0}", nhaClone.Title);
        Console.WriteLine("Đã clone: {0}", canHoClone.Title);

        Console.ReadKey();
    }
}