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
    public partial class stu_info : System.Web.UI.Page
    {
        SqlConnection con;
        SqlDataAdapter da;
        protected void Page_Load(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();

            string S_ID = Request.QueryString["S_ID"].ToString();
            string query;
            query = "SELECT * FROM lms WHERE STUDENT_ID="+S_ID+"";
            da = new SqlDataAdapter(query, con);
            da.Fill(ds);

            if (ds.Tables[0].Rows.Count==0)
            {
               
            }
            else
            {
                Label6.Text = ds.Tables[0].Rows[0][0].ToString();
                Label7.Text = ds.Tables[0].Rows[0][1].ToString();
                Label8.Text = ds.Tables[0].Rows[0][2].ToString();
                Label9.Text = ds.Tables[0].Rows[0][3].ToString();
                Label10.Text = ds.Tables[0].Rows[0][4].ToString();
            }
        }
    }
}