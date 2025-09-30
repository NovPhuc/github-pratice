using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace Bai1.Models
{
    public class DuLieu
    {
        static string strcon = "Data Source=DESKTOP-P6LU28S; Database=SanPham; Integrated Security=True; TrustServerCertificate=true;";
        SqlConnection con = new SqlConnection(strcon);
        public List<SanPham> dsSanPham = new List<SanPham>();
        public List<LoaiSanPham> dsLoaiSP = new List<LoaiSanPham>();
        public DuLieu()
        {
            SanPham();
            LoaiSanPham();
        }
        public void SanPham()
        {
            dsSanPham.Clear();
            using (SqlConnection conn = new SqlConnection(strcon))
            {
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM SanPham", conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);


                    foreach (DataRow dr in dt.Rows)
                    {
                        var sp = new SanPham();
                        sp.MaSP = int.Parse(dr["MaSP"].ToString());
                        sp.TenSP = dr["TenSP"].ToString();
                        sp.DuongDan = dr["DuongDan"].ToString();
                        sp.Gia = int.Parse(dr["Gia"].ToString());
                        sp.MoTa = dr["MoTa"].ToString();
                      

                        dsSanPham.Add(sp);
                    }
                }
            }
        }
        public void LoaiSanPham()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM LoaiSanPham", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                var LoaiSP = new LoaiSanPham();
                LoaiSP.MaLoai = int.Parse(dr["MaLoai"].ToString());
                LoaiSP.TenLoai = dr["TenLoai"].ToString();

                dsLoaiSP.Add(LoaiSP);
            }
        }



        public bool ThemSanPham(LoaiSanPham loaiSanPham)
        {
            bool result = false;
            string sqlScript = "INSERT INTO SanPham (MaLoai, TenLoai) VALUES(@MaLoai, @TenLoai)";

            try
            {
                SqlCommand cmd = new SqlCommand(sqlScript, con);
                cmd.Parameters.AddWithValue("@MaLoai", loaiSanPham.MaLoai); // Fixed: Use the parameter 'loaiSanPham' instead of 'LoaiSanPham'  
                cmd.Parameters.AddWithValue("@TenLoai", loaiSanPham.TenLoai); // Fixed: Corrected parameter name  

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    result = true;
                }
                catch (Exception ex)
                {
                    // Handle exception (optional logging)  
                }
                finally
                {
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }
           
        public bool XoaSanPham(int MaLoai)
        {
            bool result = false;
            string sqlScript = "DELETE FROM LoaiSanPham WHERE MaLoai = @MaLoai";

            try
            {
                SqlCommand cmd = new SqlCommand(sqlScript, con);
                cmd.Parameters.AddWithValue("@MaLoai", MaLoai);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    result = true;
                }
                catch (Exception ex)
                {

                }
                finally
                {
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<SanPham> DanhSachSanPhamTheoMaSP(int maSP)
        {
            List<SanPham> sanPham = new List<SanPham>();
            string sqlScript = String.Format("SELECT * FROM SanPham WHERE MaSP = {0}", maSP);
            SqlDataAdapter da = new SqlDataAdapter(sqlScript, con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                var sp = new SanPham();
                sp.MaSP = int.Parse(dr["MaSP"].ToString());
                sp.TenSP = dr["TenSP"].ToString();
                sp.DuongDan = dr["DuongDan"].ToString();
                sp.Gia = int.Parse(dr["Gia"].ToString());
                sp.MoTa = dr["MoTa"].ToString();

                sanPham.Add(sp);
            }
            return sanPham;
        }
    }
}