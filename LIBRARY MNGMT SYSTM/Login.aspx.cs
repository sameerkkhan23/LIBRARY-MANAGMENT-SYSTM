using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

namespace LIBRARY_MNGMT_SYSTM
{
    public partial class Login : System.Web.UI.Page
    {
        SqlConnection con;
        SqlDataAdapter da;
        protected void Page_Load(object sender, EventArgs e)
        {  
            
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            string query;
            query = "SELECT * FROM login WHERE username='"+TextBox1.Text+"'AND password='"+TextBox2.Text+"'";
            da = new SqlDataAdapter(query, con);
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count == 0)
            {

                DataSet ds1 = new DataSet();
                string query1;
                query1 = " SELECT * FROM lms WHERE USER_ID='" + TextBox1.Text + "' AND USER_PASSWORD='" + TextBox2.Text + "'";
                da = new SqlDataAdapter(query1, con);
                da.Fill(ds1);
                if (ds1.Tables[0].Rows.Count == 0)
                {
                   
                    Response.Write("<script> alert('Username & Password Invalid') </script>");

                }
                else
                {
                    Session["S_ID"] = ds1.Tables[0].Rows[0][0].ToString();
                    Response.Redirect("Profile.aspx");
                }
            }
            else
            {
                Response.Redirect("Home.aspx");
            }
        }
    }
}