using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Bai1.Models
{
    public class SanPham
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string DuongDan { get; set; }
        public int Gia { get; set; }
        public string MoTa { get; set; }

        // Quan hệ hướng đối tượng: mỗi SP có 1 loại
        public LoaiSanPham Loai { get; set; }
    }
}
