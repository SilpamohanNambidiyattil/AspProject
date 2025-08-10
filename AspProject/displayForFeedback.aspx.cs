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
    public partial class displayForFeedback : System.Web.UI.Page
    {
        ConnectionCls obj = new ConnectionCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string dFR = "select product.product_id,product.product_name,product.image,product.product_description,[order].order_id from product join [order] on product.product_id=[order].pro_id and [order].order_status='Paid'";
                DataSet ds = obj.Fn_ExeAdapter(dFR);
                DataList1.DataSource = ds;
                DataList1.DataBind();
            }
        }

        

        protected void DataList1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName == "SelectProduct")
            {
                int pid = Convert.ToInt32(e.CommandArgument);
                Session["pro_id"] = pid;           // Store product ID
                Response.Redirect("feedback.aspx"); // Navigate to feedback page
            }
        }
    }
}