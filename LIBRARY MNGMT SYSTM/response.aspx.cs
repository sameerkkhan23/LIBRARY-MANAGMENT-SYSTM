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
    public partial class response : System.Web.UI.Page
    {
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommand cmd;
        protected void Page_Load(object sender, EventArgs e)
        {
            
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();
            DataSet ds = new DataSet(); 
            string s = "SELECT * FROM request WHERE R_ID=" + Request.QueryString["R_ID"];
            da = new SqlDataAdapter(s, con);
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count==0)
            {
                Label1.Text = "";
                Label2.Text = "";
                Label3.Text = "";
                Label4.Text = "";
                Label5.Text = "";
                Label6.Text = "";
                Response.Write("<script> alert('Record Not Found') </script>");
            }
            else
            {
                Label1.Text = ds.Tables[0].Rows[0][0].ToString();
                Label2.Text = ds.Tables[0].Rows[0][1].ToString();
                Label3.Text = ds.Tables[0].Rows[0][2].ToString();
                Label4.Text = ds.Tables[0].Rows[0][3].ToString();
                Label5.Text = ds.Tables[0].Rows[0][4].ToString();
                Label6.Text = ds.Tables[0].Rows[0][5].ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string query2;
            query2 = "UPDATE request SET STATUS='Request Accepted' WHERE R_ID=" + Request.QueryString["R_ID"];
            cmd = new SqlCommand(query2, con);
            cmd.ExecuteNonQuery();
            Response.Redirect("all_req.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string query3;
            query3 = "UPDATE request SET STATUS='Request Rejected' WHERE R_ID=" + Request.QueryString["R_ID"];
            cmd = new SqlCommand(query3, con);
            cmd.ExecuteNonQuery();
            Response.Redirect("all_req.aspx");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string query4;
            query4 = "UPDATE request SET STATUS='Request Ordered' WHERE R_ID=" + Request.QueryString["R_ID"];
            cmd = new SqlCommand(query4, con);
            cmd.ExecuteNonQuery();
            Response.Redirect("all_req.aspx");
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Response.Redirect("avai.aspx?R_ID="+Label1.Text);
        }
    }
}  