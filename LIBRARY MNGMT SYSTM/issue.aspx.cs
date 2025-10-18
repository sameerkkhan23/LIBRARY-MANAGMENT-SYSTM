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
    public partial class issue : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        protected void Page_Load(object sender, EventArgs e)
        {
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();
            Label1.Text = DateTime.Now.ToShortDateString();
            Label2.Text = DateTime.Now.AddDays(15).ToShortDateString();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            DataSet ds1 = new DataSet();
            string query1;
            query1 = "SELECT * FROM lms WHERE STUDENT_ID="+TextBox1.Text+"";
            da = new SqlDataAdapter(query1,con);
            da.Fill(ds1);
            if (ds1.Tables[0].Rows.Count != 0)
            {
                DataSet ds2 = new DataSet();
                string query2;
                query2 = "SELECT * FROM lms01 WHERE BOOK_ID="+TextBox2.Text+"";
                da = new SqlDataAdapter(query2, con);
                da.Fill(ds2);
                if (ds2.Tables[0].Rows.Count !=0)
                {
                    DataSet ds3 = new DataSet();
                    string query3;
                    query3 = "SELECT * FROM issue WHERE BOOK_ID="+TextBox2.Text+"";
                    da= new SqlDataAdapter(query3, con);
                    da.Fill(ds3);
                    if (ds3.Tables[0].Rows.Count == 0)
                    {
                        string query;
                        query = "INSERT INTO issue VALUES(" + TextBox1.Text + "," + TextBox2.Text + ",'" + Label1.Text + "','" + Label2.Text + "')";
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                        TextBox1.Text = "";
                        TextBox2.Text = "";
                        Label1.Text = "";
                        Label2.Text = "";
                        TextBox1.Focus();
                        Response.Write("<script> alert('BOOK ISSUED SUCCESSFULLY') </script>");
                    }
                    else
                    {
                        Response.Write("<script> alert('BOOK ALREADY ISSUED ') </script>");

                    }

                }
                else
                {
                    Response.Write("<script> alert('BOOK NOT FOUND') </script>");

                }
            }
            else
            {
                    Response.Write("<script> alert('STUDENT NOT FOUND') </script>");

            }
        }
    }
}