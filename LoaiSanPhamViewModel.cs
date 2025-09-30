using Bai1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Bai1.ViewModels
{
    public class LoaiSanPhamViewModel
    {
        public LoaiSanPham LoaiSanPham { get; set; }
        public List<SanPham> SanPhams { get; set; }
    }
}