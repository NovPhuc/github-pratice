using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Bai1.Models;
using Bai1.ViewModels;

namespace Bai1.Controllers
{
    public class HomeController : Controller
    {
        //
        // GET: /Home/
        DuLieu csdl = new DuLieu();
        private List<SanPham> dssp;

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult SanPham ()
        {
            List<SanPham> dssp = csdl.dsSanPham;
            return View(dssp);
        }
        public ActionResult HienThiSanPham()
        {
            // Corrected the type of the list to match the property being accessed.  
            List<LoaiSanPham> ds = csdl.dsLoaiSP;
            return View(ds);
        }
        [HttpGet]
        public ActionResult DanhSachSanPhamTheoMaSP(int id)
        {
            LoaiSanPhamViewModel loaiSanPham = new LoaiSanPhamViewModel();
            List<SanPham> ds = csdl.DanhSachSanPhamTheoMaSP(id); // Corrected type to List<SanPham>  
           
            loaiSanPham.LoaiSanPham = ds; // Assuming this is the intended property  
            loaiSanPham.SanPhams = dssp;
            return View(loaiSanPham);
        }
        [HttpGet]
        public ActionResult AddNew_LoaiSanPham()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddNew_LoaiSanPham(string MaLoai, string TenLoai)
        {
            LoaiSanPham loaiSanPham = new LoaiSanPham();
            loaiSanPham.MaLoai = int.Parse(MaLoai);
            loaiSanPham.TenLoai = TenLoai;
            bool result = csdl.ThemSanPham(loaiSanPham);
            ViewBag.Message = result == true ? "SUCCESS" : "FAILURE";
            return View();
        }

        [HttpGet]
        public ActionResult Edit_LoaiSanPham(int maLoai)
        {
            // Fetch the LoaiSanPham object from the list based on maLoai.  
            LoaiSanPham loaiSanPham = csdl.dsLoaiSP.FirstOrDefault(l => l.MaLoai == maLoai);
            return View(loaiSanPham);
        }

        [HttpPost]
        public ActionResult Edit_LoaiSanPham(string MaLoai, string TenLoai)
        {
            LoaiSanPham loaiSanPham = new LoaiSanPham();
            loaiSanPham.MaLoai = int.Parse(MaLoai);
            loaiSanPham.TenLoai = TenLoai;

            // Corrected method call to use the appropriate method from DuLieu class  
            bool result = csdl.ThemSanPham(loaiSanPham);

            ViewBag.Message = result == true ? "SUCCESS" : "FAILURE";
            return View(loaiSanPham);
        }

        [HttpGet]
        public ActionResult Delete_SanPham(int MaLoai)
        {
            bool result = csdl.XoaSanPham(MaLoai);

        //    ViewBag.Message = result == true ? "SUCCESS" : "FAILURE";
            return RedirectToAction("HienThiLoaiSanPham","Home");
        }
    }
}
