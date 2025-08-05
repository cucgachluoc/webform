using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webthi
{
    public partial class web1 : System.Web.UI.Page
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
                LoadSinhVien();
                LoadLop();
                Loadkhoa();            }
        }
        
        private void LoadLop()
        {
            string query = "SELECT MaLop FROM Lop";
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                DropDownList1.DataSource = reader;
                DropDownList1.DataTextField = "Malop";
                DropDownList1.DataValueField = "MaLop";
                DropDownList1.DataBind();
            }
        }
        private void Loadkhoa()
        {
            string query = "SELECT MaKhoa FROM Khoa";
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                DropDownList3.DataSource = reader;
                DropDownList3.DataTextField = "MaKhoa";
                DropDownList3.DataValueField = "MaKhoa";
                DropDownList3.DataBind();
            }
        }
        private void LoadData()
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter daKhoa = new SqlDataAdapter("SELECT * FROM Khoa", conn);
                DataTable dtKhoa = new DataTable();
                daKhoa.Fill(dtKhoa);
                GridView2.DataSource = dtKhoa;
                GridView2.DataBind();

                SqlDataAdapter daLop = new SqlDataAdapter("SELECT * FROM Lop", conn);
                DataTable dtLop = new DataTable();
                daLop.Fill(dtLop);
                GridView3.DataSource = dtLop;
                GridView3.DataBind();
            }
        }


       
        private void LoadSinhVien(string masinhvien = "")
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM SinhVien";
                if (!string.IsNullOrEmpty(masinhvien))
                {
                    query += " WHERE MaSV = @masinhvien";
                }
                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrEmpty(masinhvien))
                {
                    cmd.Parameters.AddWithValue("@masinhvien", masinhvien);
                }
                conn.Open();
               GridView1.DataSource = cmd.ExecuteReader();
                GridView1.DataBind();
                conn.Close();
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string masv = TextBoxMasv.Text;
                if (IsMasvExists(masv))
                {
                    Label15.Text = "Mã sv đã tồn tại. Vui lòng chọn mã sv khác.";
                }
                else
                {
                    string query = "INSERT INTO SinhVien (MaSV,HoTen, NgaySinh, GioiTinh, MaLop,Sodt,Diachi) VALUES (@masinhvien, @tensinhvien, @ngaysinh, @gioitinh, @malop,@sodt,@diachi)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@masinhvien", TextBoxMasv.Text);
                    cmd.Parameters.AddWithValue("@tensinhvien", TextBoxTensv.Text);
                    cmd.Parameters.AddWithValue("@ngaysinh", TextBoxNgaysinh.Text);
                    cmd.Parameters.AddWithValue("@gioitinh", TextBoxGioitinh.Text);
                    cmd.Parameters.AddWithValue("@sodt", TextBoxSdt.Text);
                    cmd.Parameters.AddWithValue("@diachi", TextBoxDiachi.Text);
                    cmd.Parameters.AddWithValue("@malop", DropDownList1.SelectedValue);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    LoadSinhVien();
                }
            }
        }


        private bool IsMasvExists(string masv)
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";

            string query = "SELECT COUNT(*) FROM SinhVien WHERE MaSV = @MaSV";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSV", masv);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

            TextBoxMasv.ReadOnly = true;
            ClearCachedClientID();
            GridViewRow row = GridView1.SelectedRow;
            int t = GridView1.SelectedIndex;
            TextBoxMasv.Text = HttpUtility.HtmlDecode((string)GridView1.Rows[t].Cells[0].Text);
            TextBoxTensv.Text = HttpUtility.HtmlDecode((string)GridView1.Rows[t].Cells[1].Text);
            TextBoxNgaysinh.Text = row.Cells[2].Text;
            TextBoxGioitinh.Text = row.Cells[3].Text;
            TextBoxSdt.Text = HttpUtility.HtmlDecode((string)GridView1.Rows[t].Cells[5].Text);
            TextBoxDiachi.Text = HttpUtility.HtmlDecode((string)GridView1.Rows[t].Cells[6].Text); 
            DropDownList1.SelectedValue = row.Cells[4].Text;
                
           
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE SinhVien SET HoTen = @tensinhvien, NgaySinh = @ngaysinh, GioiTinh = @gioitinh, MaLop = @malop,Sodt=@sodt,Diachi=@diachi WHERE MaSV = @masinhvien";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@masinhvien", TextBoxMasv.Text);
                cmd.Parameters.AddWithValue("@tensinhvien", TextBoxTensv.Text);
                cmd.Parameters.AddWithValue("@ngaysinh", TextBoxNgaysinh.Text);
                cmd.Parameters.AddWithValue("@gioitinh", TextBoxGioitinh.Text);
                cmd.Parameters.AddWithValue("@sodt", TextBoxSdt.Text);
                cmd.Parameters.AddWithValue("@diachi", TextBoxDiachi.Text);
                cmd.Parameters.AddWithValue("@malop", DropDownList1.SelectedValue);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadSinhVien();
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM SinhVien WHERE MaSV = @masinhvien";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@masinhvien", TextBoxMasv.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadSinhVien();
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            TextBoxMasv.Text = string.Empty;
            TextBoxTensv.Text = string.Empty;
            TextBoxNgaysinh.Text = string.Empty;
            TextBoxGioitinh.Text = string.Empty;
            TextBoxMasv.ReadOnly = false;
            TextBoxMasv.Focus();
        }

        protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
        {
            int t = GridView2.SelectedIndex;
            GridViewRow row = GridView2.SelectedRow;
            TextBox5.Text = HttpUtility.HtmlDecode((string)GridView2.Rows[t].Cells[0].Text);
            TextBox1.Text = HttpUtility.HtmlDecode((string)GridView2.Rows[t].Cells[1].Text);
            TextBox5.ReadOnly = true;
            
        }

        protected void Button5_Click1(object sender, EventArgs e)
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string makhoa = TextBox5.Text;
                if (IsMakhoaExists(makhoa))
                {
                    Label14.Text = "Mã khoa đã tồn tại. Vui lòng chọn mã khoa khác.";
                    TextBox5.Focus();
                    TextBox1.Text = "";

                    TextBox5.Text = "";
                }
                else
                {
                    string query = "INSERT INTO Khoa (MaKhoa, TenKhoa) VALUES (@MaKhoa, @TenKhoa)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaKhoa", TextBox5.Text);
                    cmd.Parameters.AddWithValue("@TenKhoa", TextBox1.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            LoadData();
            Loadkhoa();
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                
                    string query = "UPDATE Khoa SET TenKhoa = @TenKhoa WHERE MaKhoa = @MaKhoa";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaKhoa", TextBox5.Text);
                    cmd.Parameters.AddWithValue("@TenKhoa", TextBox1.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                
            }
            LoadData();
            TextBox5.ReadOnly = false;
            Loadkhoa();
        }
        private bool IsMakhoaExists(string makhoa)
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            string query = "SELECT COUNT(*) FROM Khoa WHERE MaKhoa = @MaKhoa";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKhoa", makhoa);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }


        protected void GridView3_SelectedIndexChanged(object sender, EventArgs e)
        {
            int t = GridView3.SelectedIndex;
            GridViewRow row = GridView3.SelectedRow;
            TextBox2.Text = HttpUtility.HtmlDecode((string)GridView3.Rows[t].Cells[0].Text);
            TextBox3.Text = HttpUtility.HtmlDecode((string)GridView3.Rows[t].Cells[1].Text);
            TextBox4.Text = HttpUtility.HtmlDecode((string)GridView3.Rows[t].Cells[2].Text);
            DropDownList3.SelectedValue = row.Cells[3].Text;
            TextBox2.ReadOnly = true;
        }

        protected void Button9_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string maLop = TextBox2.Text;
                if (IsMaLopExists(maLop))
                {
                    Label13.Text = "Mã lớp đã tồn tại. Vui lòng chọn mã lớp khác.";
                    TextBox2.Focus();
                    TextBox3.Text = "";
                    TextBox4.Text = "";
                    TextBox2.Text = "";
                }
                else
                {
                    string query = "INSERT INTO Lop (MaLop, TenLop, SiSo, MaKhoa) VALUES (@MaLop, @TenLop, @SiSo, @MaKhoa)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaLop", TextBox2.Text);
                    cmd.Parameters.AddWithValue("@TenLop", TextBox3.Text);
                    cmd.Parameters.AddWithValue("@SiSo", TextBox4.Text);
                    cmd.Parameters.AddWithValue("@MaKhoa", DropDownList3.SelectedValue);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            LoadData();
            LoadLop();
        }
        private bool IsMaLopExists(string maLop)
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            string query = "SELECT COUNT(*) FROM Lop WHERE MaLop = @MaLop";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLop", maLop);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        protected void Button10_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Lop SET TenLop = @TenLop, SiSo = @SiSo WHERE MaLop = @MaLop";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLop", TextBox2.Text);
                cmd.Parameters.AddWithValue("@TenLop", TextBox3.Text);
                cmd.Parameters.AddWithValue("@SiSo", TextBox4.Text);
                cmd.Parameters.AddWithValue("@MaKhoa", DropDownList3.SelectedValue);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            LoadLop(); LoadData();
        }

        

        protected void Button12_Click(object sender, EventArgs e)
        {
            TextBox2.Focus();
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox2.ReadOnly = false;
        }

        protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Buttkitim_Click(object sender, EventArgs e)
        {
            string maSV = TextBoxMasv.Text;
            if (!string.IsNullOrEmpty(maSV))
            {
                SearchSinhVien(maSV);
            }
            else
            {
                Label15.Text = "Vui lòng nhập mã sinh viên.";
            }
        }
        private void SearchSinhVien(string maSV)
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            string query = "SELECT MaSV,HoTen,NgaySinh, GioiTinh,Malop,Sodt,Diachi from SinhVien WHERE MaSV = @MaSV";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSv", maSV);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView4.DataSource = dt;
                GridView4.DataBind();
            }
        }
    }
}
