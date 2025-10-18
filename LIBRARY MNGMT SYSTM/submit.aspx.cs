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
    public partial class submit : System.Web.UI.Page
    {
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommand cmd;
        protected void Page_Load(object sender, EventArgs e)
        {
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();
           
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();

            string query;
            query = "SELECT * FROM issue WHERE BOOK_ID =" + TextBox1.Text + "";
            da = new SqlDataAdapter(query, con);
            da.Fill(ds);

            if (ds.Tables[0].Rows.Count == 0)
            {
                TextBox1.Text = "";
                LinkButton1.Text = "";
                LinkButton2.Text = "";
                Label3.Text = "";
                Label4.Text = "";
                TextBox1.Focus();
                Response.Write("<script> alert('BOOK NOT FOUND') </script>");
            }
            else
            {
                LinkButton1.Text = ds.Tables[0].Rows[0][0].ToString();
                LinkButton2.Text = ds.Tables[0].Rows[0][1].ToString();
                Label3.Text = ds.Tables[0].Rows[0][2].ToString();
                Label4.Text = ds.Tables[0].Rows[0][3].ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string query;
            query = "DELETE FROM issue WHERE BOOK_ID="+TextBox1.Text+"";
            cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            LinkButton1.Text = "";
            LinkButton2.Text = "";
            Label3.Text = "";
            Label4.Text = "";
            TextBox1.Focus();
            Response.Write("<script> alert('DATA SUBMITTED') </script>");
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("stu_info.aspx?S_ID="+LinkButton1.Text);
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Response.Redirect("bk_info.aspx?B_ID=" + LinkButton2.Text);

        }
    }
}