using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace LIBRARY_MNGMT_SYSTM
{
    public partial class search01 : System.Web.UI.Page
    {
        SqlConnection con;
        SqlDataAdapter da;
        protected void Page_Load(object sender, EventArgs e)
        {
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            string query;
            query = "SELECT * FROM lms01 WHERE BOOK_ID=" + TextBox2.Text + "";
            da = new SqlDataAdapter(query, con);
            da.Fill(ds);

            if (ds.Tables[0].Rows.Count == 0)
            {
                Label5.Text = "";
                Label6.Text = "";
                Label7.Text = "";
                Label8.Text = "";
                Label5.Focus();
                Response.Write("<script> alert('NO BOOK FOUND') </script>");
            }
            else
            {
                Label5.Text = ds.Tables[0].Rows[0][0].ToString();
                Label6.Text = ds.Tables[0].Rows[0][1].ToString();
                Label7.Text = ds.Tables[0].Rows[0][2].ToString();
                Label8.Text = ds.Tables[0].Rows[0][3].ToString();

            }
        }
    }
}