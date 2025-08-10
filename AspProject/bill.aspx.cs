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
    public partial class bill : System.Web.UI.Page
    {
        ConnectionCls obj = new ConnectionCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            string s = "select [user].user_name,[user].user_address,sum([order].order_quantity) as TotalQuantity,sum([order].order_subtotal) as TotalSubtotal,bill.bill_grandtotal from [order] join [user] on [order].user_id=[user].user_id join bill on bill.user_id=[user].user_id where [user].user_id=" + Session["uid"]+ " and order_status='pending' group by [user].user_id, [user].user_name, [user].user_address,bill.bill_grandtotal";
            SqlDataReader dr = obj.Fn_DataReader(s);
            while (dr.Read())
            {
                Label19.Text = dr["user_name"].ToString();
                Label20.Text = dr["user_address"].ToString();
                Label7.Text = dr["TotalQuantity"].ToString();
                Label10.Text = dr["TotalSubtotal"].ToString();
                Label18.Text = dr["bill_grandtotal"].ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            Response.Redirect("pay.aspx");
        }
    }
}