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
    public partial class Profile : System.Web.UI.Page
    {
        SqlConnection con;
        SqlDataAdapter da;
        protected void Page_Load(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();

           string s= " SELECT * FROM lms WHERE STUDENT_ID= " + Session["S_ID"] + "";
            da = new SqlDataAdapter(s, con);
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count == 0)
            {
                
            }
            else
            {
                Label7.Text = ds.Tables[0].Rows[0][0].ToString();
                Label8.Text = ds.Tables[0].Rows[0][1].ToString();
                Label9.Text = ds.Tables[0].Rows[0][2].ToString();
                Label10.Text = ds.Tables[0].Rows[0][3].ToString();
                Label11.Text = ds.Tables[0].Rows[0][4].ToString();
                Label12.Text = ds.Tables[0].Rows[0][5].ToString();
                Label13.Text = ds.Tables[0].Rows[0][6].ToString();
            }
        }
    }
}  