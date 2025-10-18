using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;



namespace LIBRARY_MNGMT_SYSTM
{
    public partial class status : System.Web.UI.Page
    {
        SqlConnection con;
        SqlDataAdapter da;
        protected void Page_Load(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();

            string query;
            query = "SELECT * FROM request WHERE STU_ID=" + Session["S_ID"] +"";
            da = new SqlDataAdapter(query, con);
            da.Fill(ds);

            GridView1.DataSource = ds;
            GridView1.DataBind();
           
        }
    }
}