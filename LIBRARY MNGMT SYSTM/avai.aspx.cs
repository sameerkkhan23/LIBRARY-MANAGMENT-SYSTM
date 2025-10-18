using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Reflection.Emit;


namespace LIBRARY_MNGMT_SYSTM
{
    public partial class avai : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;

        protected void Page_Load(object sender, EventArgs e)
        {
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();
            DataSet ds1 = new DataSet();
            string q4 = "SELECT * FROM request WHERE R_ID=" + Request.QueryString["R_ID"];
            da = new SqlDataAdapter(q4, con);
            da.Fill(ds1);
            if (ds1.Tables[0].Rows.Count == 0)
            {
                Label1.Text = "";
                Label2.Text = "";
                
                Label3.Text = "";
                Label4.Text = "";
                Label5.Text = "";
                Response.Write("<script> alert('Record Not Found') </script>");
            }
            else
            {
                Label1.Text = ds1.Tables[0].Rows[0][0].ToString();
                Label2.Text = ds1.Tables[0].Rows[0][1].ToString();
                //Label3.Text = ds.Tables[0].Rows[0][2].ToString();
                Label3.Text = ds1.Tables[0].Rows[0][3].ToString();
                Label4.Text = ds1.Tables[0].Rows[0][4].ToString();
                Label4.Text = ds1.Tables[0].Rows[0][5].ToString();
            }

            DataSet ds = new DataSet();
            string q3;
            q3 = "SELECT BOOK_ID FROM lms01 ORDER BY BOOK_ID DESC";
            da = new SqlDataAdapter(q3, con);
            da.Fill(ds);
            int id;
            if (ds.Tables[0].Rows.Count == 0)
            {
                id = 101;
            }
            else
            {
                id = Convert.ToInt32(ds.Tables[0].Rows[0][0]) + 1;

            }
            Label7.Text = id.ToString();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

           
            string query;
            query = "INSERT INTO lms01 VALUES("+Label7.Text+",'"+Label3.Text+"','"+Label4.Text+"','"+Label5.Text+"')";
            cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            Label7.Text = (Convert.ToInt32(Label7.Text) + 1).ToString();

            string query1;
            query1 = "UPDATE request SET STATUS='Available at "+Label7.Text+"' WHERE R_ID="+Request.QueryString["R_ID"];
            cmd = new SqlCommand(query1, con);
            cmd.ExecuteNonQuery();
        }
    }
}