using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace Tuan06_NguyenTrongGiap_2001230200.Models
{
    public class DuLieu
    {
        static string connStr = ConfigurationManager.ConnectionStrings["ShopConnection"].ConnectionString;
        SqlConnection conn = new SqlConnection(connStr);
        public List<SanPham> dsSP = new List<SanPham>();
        public List<Loai> dsLoai = new List<Loai>();
        public DuLieu()
        {
            ThietLap_DanhSachSanPham();
            ThietLap_LoaiSanPham();
        }

        public void ThietLap_DanhSachSanPham()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tbl_SanPham", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                Console.WriteLine(dr["TenSP"]);

                var sp = new SanPham();
                sp.MaSanPham = Convert.ToInt32(dr["MaSanPham"]);
                sp.TenSP = dr["TenSP"].ToString();
                sp.Gia = Convert.ToDecimal(dr["Gia"]);
                sp.Hinh = dr["Hinh"].ToString();
                dsSP.Add(sp);
            }
        }

        public void ThietLap_LoaiSanPham()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tbl_Loai", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                var sp = new Loai();
                sp.MaLoai = Convert.ToInt32(dr["MaLoai"]);
                sp.TenLoai = dr["TenLoai"].ToString();

                dsLoai.Add(sp);
            }
        }

        public List<Loai> ThietLap_LoaiSanPham_WithProcedure()
        {
            List<Loai> loaiSP = new List<Loai>();
            string sqlScript = "[Pro_DanhSachLoaiSanPham]";
            SqlCommand command = new SqlCommand(sqlScript, conn);

            command.CommandType = CommandType.StoredProcedure;
            try
            {
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var sp = new Loai();
                        sp.MaLoai = Convert.ToInt32(reader["MaL"]);
                        sp.TenLoai = reader["TenL"].ToString();
                        loaiSP.Add(sp);
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return loaiSP;
        }

        public List<SanPham> LoadSanPhamTheoMaLoai(int maLoai)
        {
            List<SanPham> sanPhams = new List<SanPham>();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tbl_SanPham WHERE MaL = " + maLoai, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                var sp = new SanPham();
                sp.MaSanPham = Convert.ToInt32(dr["MaSanPham"]);
                sp.TenSP = dr["TenSP"].ToString();
                sp.Gia = Convert.ToDecimal(dr["Gia"]);
                sp.Hinh = dr["Hinh"].ToString();

                sanPhams.Add(sp);
            }
            return sanPhams;
        }
        public SanPham ChiTietSanPham(int maSP)
        {
            SanPham sanPham = new SanPham();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tbl_SanPham WHERE MaSanPham = " + maSP, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            sanPham.MaSanPham = Convert.ToInt32(dt.Rows[0]["MaSanPham"]);
            sanPham.TenSP = dt.Rows[0]["TenSP"].ToString();
            sanPham.Gia = Convert.ToDecimal(dt.Rows[0]["Gia"]);
            sanPham.GhiChu = dt.Rows[0]["GhiChu"].ToString();
            sanPham.Hinh = dt.Rows[0]["Hinh"].ToString();
            return sanPham;
        }

        public List<SanPham> LocDanhSachSanPhamTheoLoai_WithProcedure(int maloai)
        {
            List<SanPham> dsSPTheoLoai = new List<SanPham>();

            string sqlScript = "Pro_LocDanhSachSanPhamTheoLoai";
            SqlCommand command = new SqlCommand(sqlScript, conn);

            command.CommandType = CommandType.StoredProcedure;
            try
            {
                command.Parameters.Add(new SqlParameter("@Maloai", maloai));
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var sp = new SanPham();
                        sp.MaSanPham = Convert.ToInt32(reader["MaSanPham"]);
                        sp.TenSP = reader["TenSP"].ToString();
                        sp.GhiChu = reader["GhiChu"].ToString();
                        sp.Gia = Convert.ToDecimal(reader["Gia"]);
                        sp.Hinh = reader["Hinh"].ToString();
                        sp.MaLoai = Convert.ToInt32(reader["MaL"]);
                        dsSPTheoLoai.Add(sp);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return dsSPTheoLoai;
        }

        public KhachHang Login(string phone, string password)
        {
            KhachHang khachHang = new KhachHang();
            string sqlString = String.Format("SELECT * FROM tbl_KhachHang WHERE SoDienThoai = '{0}' AND MatKhau = '{1}'", phone, password);
            SqlDataAdapter da = new SqlDataAdapter(sqlString, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                khachHang.MaKhachHang = Convert.ToInt32(dt.Rows[0]["MaKhachHang"]);
                khachHang.TenKhachHang = dt.Rows[0]["TenKhachHang"].ToString();
                khachHang.SoDienThoai = dt.Rows[0]["SoDienThoai"].ToString();
            }
            return khachHang;
        }
    }
}