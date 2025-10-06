using System;
using System.Text;
// -----------------------------
// 7. Main Entry
// -----------------------------
    class Program
    {
        static void Main()
        {
            // đảm bảo console dùng UTF-8
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

        // Factory 1: Basic theme
        MyRealUIFactory basicFactory = new BasicUIFactory();
            MyRealApp app1 = new MyRealApp(basicFactory);
            Console.WriteLine("=== Giao diện BASIC ===");
            app1.RenderUI();

            Console.WriteLine();

            // Factory 2: Premium theme
            MyRealUIFactory premiumFactory = new PremiumUIFactory();
            MyRealApp app2 = new MyRealApp(premiumFactory);
            Console.WriteLine("=== Giao diện PREMIUM ===");
            app2.RenderUI();

            Console.ReadKey();
        }
    }