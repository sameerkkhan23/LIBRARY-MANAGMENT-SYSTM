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
    public partial class new_stud : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        protected void Page_Load(object sender, EventArgs e)
        {
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();
            DataSet ds = new DataSet();
            string query1;
            query1 = "SELECT STUDENT_ID FROM lms  ORDER BY STUDENT_ID DESC";
            da = new SqlDataAdapter(query1, con);
            da.Fill(ds);
            int id;
            
            if (ds.Tables[0].Rows.Count == 0) 
            {
                id = 101;
            }
            else
            {
                id = Convert.ToInt32(ds.Tables[0].Rows[0][0]) + 1;
                TextBox1.Text = id.ToString();
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string fname, p;
            fname = FileUpload1.FileName;
            p = Server.MapPath("images/" + fname);
            FileUpload1.SaveAs(p);


            string query;
            query = "INSERT INTO lms VALUES("+TextBox1.Text+",'"+TextBox2.Text+"','"+TextBox3.Text+"','"+TextBox4.Text+"','"+TextBox5.Text+"','"+TextBox6.Text+"','"+TextBox7.Text+"','"+fname+"')";
            cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();

            TextBox1.Text = (Convert.ToInt32(TextBox1.Text) + 1).ToString();
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            TextBox7.Text = "";
            TextBox2.Focus();
            Response.Write("<script> alert('NEW STUDENT REGISTERED SUCCESSFULLY') </script>");

           
        }
    }
}