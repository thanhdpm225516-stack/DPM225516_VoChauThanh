using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Tạo cây danh mục
        DanhMuc root = new DanhMuc("Tất cả tin bất động sản");

        root.Add(new TinBDS("Nhà riêng 3PN – 2 tỷ"));
        root.Add(new TinBDS("Căn hộ 2PN – 1.5 tỷ"));

        DanhMuc datNen = new DanhMuc("Đất nền");
        datNen.Add(new TinBDS("Đất nền Quận 9 – 5 triệu/m2"));
        datNen.Add(new TinBDS("Đất nền Thủ Đức – 4.5 triệu/m2"));

        root.Add(datNen);

        root.Add(new TinBDS("Nhà phố 4PN – 3.2 tỷ"));

        // Thêm và xóa thử
        TinBDS tinMoi = new TinBDS("Biệt thự Quận 2 – 15 tỷ");
        root.Add(tinMoi);
        root.Remove(tinMoi);

        // Hiển thị toàn bộ danh mục
        root.Display(1);

        Console.ReadKey();
    }
}