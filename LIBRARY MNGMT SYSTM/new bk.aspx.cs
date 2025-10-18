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
    public partial class new_bk : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        protected void Page_Load(object sender, EventArgs e)
        {
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();
            DataSet ds = new DataSet();
            string q = "SELECT BOOK_ID FROM lms01 ORDER BY BOOK_ID DESC ";
            da = new SqlDataAdapter(q, con);
            da.Fill(ds);
            int id;
            if (ds.Tables[0].Rows.Count==0)
            {
                id = 101;
            }
            else
            {
                id = Convert.ToInt32(ds.Tables[0].Rows[0][0])+1;
                
            }
            TextBox1.Text = id.ToString();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string query;
            query = "INSERT INTO lms01 VALUES("+TextBox1.Text+",'"+TextBox2.Text+"','"+TextBox3.Text+"','"+TextBox4.Text+"')";
            cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();

            TextBox1.Text = (Convert.ToInt32(TextBox1.Text) + 1).ToString();
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox1.Focus();
            Response.Write("<script> alert('NEW BOOK ADDED SUCCESSFULLY') </script>");
        }
    }
}