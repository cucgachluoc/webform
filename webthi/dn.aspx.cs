using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webthi
{
    public partial class dn : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string username = TextBoxUsername.Text;
            string password = TextBoxPasswords.Text;
            string connectionString = "Data Source=zenbookoled;Initial Catalog=QLSinhVien;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT Role,userid FROM Users WHERE Username = @username AND Passwords = @password";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password",
         password);

                    SqlDataReader result = command.ExecuteReader();
                    if (result.Read())
                    {
                        string role = result["role"].ToString();
                        string userid = result["userid"].ToString();
                        if (role == "1")
                        {
                            
                            Response.Redirect("web1.aspx");
                        }
                        else if (role == "2")
                        {
                            Session["userid"] = userid;
                            Response.Redirect("xem.aspx");
                        }
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Sai mật khẩu hoặc tên đăng nhập.');", true);
                        TextBoxUsername.Focus();
                        TextBoxUsername.Text = "";
                        TextBoxPasswords.Text = "";

                    }
                }
            }
        }
    }
}