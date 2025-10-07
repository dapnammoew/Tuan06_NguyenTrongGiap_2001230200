using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tuan06_NguyenTrongGiap_2001230200.Models;
using Tuan06_NguyenTrongGiap_2001230200.ViewModels;

namespace Tuan06_NguyenTrongGiap_2001230200.Controllers
{
    public class HomeController : Controller
    {
        DuLieu csdl = new DuLieu();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string phone, string password)
        {
            KhachHang khachHang = new KhachHang();
            khachHang = csdl.Login(phone, password);
            int maKH = khachHang.MaKhachHang;
            if (khachHang.MaKhachHang != 0)
            {
                return Redirect("/Home/HienThiDanhSachSanPham?maLoai=-1");
            }
            else
            {
                ViewBag.Message = "FAILURE";
                return View();
            }
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpGet]
        public ActionResult HienThiDanhSachSanPham(int maLoai)
        {
            SanPham_Loai_ViewModel sanPham_Loai_ViewModel = new SanPham_Loai_ViewModel();
            //List<SanPham> sanpham = maLoai != -1 ? csdl.LoadSanPhamTheoMaLoai(maLoai) : csdl.dsSP;
            List<SanPham> sanpham = maLoai != -1 ? csdl.LocDanhSachSanPhamTheoLoai_WithProcedure(maLoai) : csdl.dsSP;
            //List<Loai> loai = csdl.dsLoai;
            List<Loai> loai = csdl.ThietLap_LoaiSanPham_WithProcedure();
            sanPham_Loai_ViewModel.sanPhams = sanpham;
            sanPham_Loai_ViewModel.loais = loai;
            return View(sanPham_Loai_ViewModel);
        }

        [HttpGet]
        public ActionResult ChiTietSachSanPham(int maSanPham)
        {
            SanPham sanpham = csdl.ChiTietSanPham(maSanPham);
            return View(sanpham);
        }

    }
}