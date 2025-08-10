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
    public partial class userHomepage : System.Web.UI.Page
    {
        ConnectionCls obj = new ConnectionCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string s = "select * from category where category_status='Available'";
                DataSet ds = obj.Fn_ExeAdapter(s);
                DataList1.DataSource = ds;
                DataList1.DataBind();
            }
            
        }

        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            Session["cat_id"] = id;
            Response.Redirect("viewProducts.aspx");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("displayForFeedback.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string searchText = "select * from product where product_name like '%"+TextBox1.Text+ "%' or product_description like '%"+TextBox1.Text+"%'";
            Panel1.Visible = true;
            DataSet ds = obj.Fn_ExeAdapter(searchText);
            DataList2.DataSource = ds;
            DataList2.DataBind();
        }

        protected void ImageButton2_Command(object sender, CommandEventArgs e)
        {
            int p_id = Convert.ToInt32(e.CommandArgument);
            Session["pro_id"] = p_id;
            Response.Redirect("viewOneProduct.aspx");
        }

        
    }
}