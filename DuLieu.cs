 
public class DuLieu  
{  
    private static string strcon;  
    private SqlConnection con;  
    public List<SanPham> dsSanPham;  
    public List<LoaiSanPham> dsLoaiSanPham; // Added this property to fix the error  

    public void SanPham() { }  
    public void LoaiSanPham() { }  
    public bool ThemSanPham(LoaiSanPham loaiSanPham) { return false; }  
    public bool XoaSanPham(int MaLoai) { return false; }  
    public List<SanPham> DanhSachSanPhamTheoMaSP(int maSP) { return null; }  
}  
