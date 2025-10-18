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
    public partial class request : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        int id;

        protected void Page_Load(object sender, EventArgs e)
        {
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();
            Label1.Text = Session["S_ID"].ToString();

            DataSet ds = new DataSet();
            string q = "SELECT R_ID FROM request ORDER BY R_ID DESC";
            da = new SqlDataAdapter(q, con);
            da.Fill(ds);
            
            if (ds.Tables[0].Rows.Count==0)
            {
                id = 101;
            }
            else
            {
                id = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString()) + 1;
            }
                Label2.Text = id.ToString();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            
            string query;
            query = "INSERT INTO request VALUES("+id+","+Label1.Text+",'"+TextBox1.Text+"','"+TextBox2.Text+"','"+TextBox3.Text+"','Pending')";
            cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();

            Label2.Text = (Convert.ToInt32(Label2.Text) + 1).ToString();
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox1.Focus();
            Response.Write("<script> alert('Your Request Are Submitted') </script>");

        }
    }
}