using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace AspProject
{
    public partial class reply : System.Web.UI.Page
    {
        ConnectionCls obj = new ConnectionCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind_Grid();
            }
        }
        public void Bind_Grid()
        {
            string g = "select * from feedback where feedback_status = 'send'";
            DataSet ds = obj.Fn_ExeAdapter(g);
            GridView1.DataSource = ds;
            GridView1.DataBind();

        }

        protected void Button1_Command(object sender, CommandEventArgs e)
        {
            string fid = e.CommandArgument.ToString();
            Response.Redirect("mail.aspx?feedback_id=" + fid);
            //Response.Redirect("mail.aspx");
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Reply")
            {
                string fid = e.CommandArgument.ToString();
                Response.Redirect("mail.aspx?feedback_id=" + fid);
            }
        }
    }
}