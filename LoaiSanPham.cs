using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Bai1.Models
{
    public class LoaiSanPham
    {
        public int MaLoai { get; set; }
        public string TenLoai { get; set; }

        public static implicit operator LoaiSanPham(List<SanPham> v)
        {
            throw new NotImplementedException();
        }
    }
}
