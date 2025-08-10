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
    public partial class viewProducts : System.Web.UI.Page
    {
        ConnectionCls obj = new ConnectionCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string s = "select * from product where cat_id="+Session["cat_id"]+" and product_status='Available'";
                DataSet ds = obj.Fn_ExeAdapter(s);
                DataList1.DataSource = ds;
                DataList1.DataBind();
            }
        }

        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {
            int p_id = Convert.ToInt32(e.CommandArgument);
            Session["pro_id"] = p_id;
            Response.Redirect("viewOneProduct.aspx");
        }
    }
}