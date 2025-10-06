using System;
using System.Text;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        MyRealConfig config1 = MyRealConfig.Instance();
        MyRealConfig config2 = MyRealConfig.Instance();

        // Kiểm tra 2 instance có cùng địa chỉ không
        if (config1 == config2)
        {
            Console.WriteLine("Hai đối tượng cùng một instance.");
        }

        // Hiển thị cấu hình
        config1.ShowConfig();

        Console.ReadKey();
    }
}