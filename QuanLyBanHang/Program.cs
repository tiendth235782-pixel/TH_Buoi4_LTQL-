using QuanLyBanHang.Forms;

namespace QuanLyBanHang
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            //Buổi 1
            //Application.Run(new frmLoaiSanPham());
            //Application.Run(new frmHangSanXuat());

            //Buổi 2
            //Application.Run(new frmKhachHang());
            //Application.Run(new frmNhanVien());

            //Buổi 3
            //Application.Run(new frmSanPham());

            //Buổi 4
            Application.Run(new frmHoaDon());
            //Application.Run(new frmHoaDon_ChiTiet());
        }
    }
}