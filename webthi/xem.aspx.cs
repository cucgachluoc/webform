using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;


namespace webthi
{
    public partial class xem : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            TexBoxMasv.ReadOnly = true;
            TextBoxGioitinh.ReadOnly = true;
            TextBoxMalop.ReadOnly = true;
            TextBoxNgaysinh.ReadOnly = true;
            TextBoxTensv.ReadOnly = true;
            TextBoxSdt.ReadOnly = true;
            TextBoxDiachi.ReadOnly = true;
            if (!IsPostBack)
            {
                if (Session["userid"] != null)
                {
                    string userid = Session["userid"].ToString();
                    
                    LoadStudentInfo(userid);
                }
                else
                {
                    Response.Redirect("dn.aspx");
                }
            }
        }
        private void LoadStudentInfo(string userid)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True"))
            {
                string query = "SELECT sv.MaSV,sv.HoTen, sv.NgaySinh, sv.GioiTinh, sv.Sodt, sv.Diachi, l.MaLop " +"FROM SinhVien sv " +"JOIN Lop l ON sv.MaLop = l.MaLop " +"WHERE sv.userid = @userid";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userid", userid);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    TexBoxMasv.Text = reader["MaSV"].ToString();
                    TextBoxTensv.Text = reader["HoTen"].ToString();
                    TextBoxNgaysinh.Text = reader["NgaySinh"].ToString();
                    TextBoxGioitinh.Text = reader["GioiTinh"].ToString();
                    TextBoxMalop.Text = reader["MaLop"].ToString();
                   TextBoxSdt.Text=reader["Sodt"].ToString();
                    TextBoxDiachi.Text = reader["Diachi"].ToString() ;
                }
                reader.Close();
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();

                conn.Close();

            }
        }
            protected void Button1_Click(object sender, EventArgs e)
        {
           
        }

        protected void TexBoxMasv_TextChanged(object sender, EventArgs e)
        {

        }

        protected void Buttonxuat_Click(object sender, EventArgs e)
        {
            {
                
                Document pdfDoc = new Document(PageSize.A4);
                PdfWriter.GetInstance(pdfDoc, new FileStream(Server.MapPath("~/StudentInfo.pdf"), FileMode.Create));
                pdfDoc.Open();

                pdfDoc.Add(new Paragraph("Mã SV: " + TexBoxMasv.Text));
                pdfDoc.Add(new Paragraph("Họ Tên: " + TextBoxTensv.Text));
                pdfDoc.Add(new Paragraph("Ngày Sinh: " + TextBoxNgaysinh.Text));
                pdfDoc.Add(new Paragraph("Giới Tính: " + TextBoxGioitinh.Text));
                pdfDoc.Add(new Paragraph("Mã Lớp: " + TextBoxMalop.Text));
                pdfDoc.Add(new Paragraph("Số điện thoại" + TextBoxSdt.Text));
                pdfDoc.Add(new Paragraph("Địa chỉ" + TextBoxDiachi.Text));
                pdfDoc.Close();
                string filePath = @"C:\Users\heoko\source\repos\webthi\webthi\StudentInfo.pdf";
                Response.ContentType = "application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=StudentInfo.pdf");
                Response.TransmitFile(filePath);
                Response.End();

            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}