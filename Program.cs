namespace lophinhchunhat
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Nhap chieu dai: ");
            if (!double.TryParse(Console.ReadLine(), out double chieuDai))
            {
                Console.WriteLine("Gia tri khong hop le. Vui long nhap lai.");
                return;
            }
            Console.WriteLine("Nhap chieu rong: ");
           if (!double.TryParse(Console.ReadLine(), out double chieuRong))
            {
                Console.WriteLine("Gia tri khong hop le. Vui long nhap lai.");
                return;
            }
            var hcn = new HinhChuNhat(chieuDai, chieuRong);
            Console.WriteLine(hcn.HienThi());
            Console.WriteLine("Dien tich: " + hcn.TinhDienTich());
            Console.WriteLine("Chu vi: " + hcn.TinhChuVi());
        }
    }
    public class HinhChuNhat
    {
        private readonly double chieuDai, chieuRong;
        public HinhChuNhat()
        {
        }
        public HinhChuNhat(double chieuDai, double chieuRong)
        {
            this.chieuDai = chieuDai;
            this.chieuRong = chieuRong;
        }

        public double TinhChuVi()
        {
            return (chieuDai + chieuRong) * 2;
        }

        public double TinhDienTich()
        {
            return chieuDai * chieuRong;
        }
        public string HienThi()
        {
            return $"Hinh chu nhat co chieu dai: {chieuDai}, chieu rong: {chieuRong}, ";
        }
    }

}
