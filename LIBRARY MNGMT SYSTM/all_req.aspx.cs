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
    public partial class all_req : System.Web.UI.Page
    {
        SqlConnection con;
        SqlDataAdapter da;
        protected void Page_Load(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            con = new SqlConnection(@"Data Source=SAMEER12\SQLEXPRESS;Initial Catalog=""Library Managemnt system"";Integrated Security=True;");
            con.Open();

            string query;
            query = "SELECT * FROM request";
            da = new SqlDataAdapter(query, con);
            da.Fill(ds);

            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void LinkButton1_Command(object sender, CommandEventArgs e)
        {
            string rid = e.CommandName;
            Response.Redirect("response.aspx?R_ID="+rid);
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}