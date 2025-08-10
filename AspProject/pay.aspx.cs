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
    public partial class pay : System.Web.UI.Page
    {
        ConnectionCls obj = new ConnectionCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            //string accNo = TextBox1.Text.Trim();
            //PaymentService.ServiceClient serObj = new PaymentService.ServiceClient();
            //string checkAcc = serObj.MakePayment(TextBox1.Text.Trim());
            PaymentGatewayService.ServiceClient payObj = new PaymentGatewayService.ServiceClient();
            string result = payObj.PaymentProcces(TextBox1.Text);
            Label2.Visible = true;
            Label2.Text = "Payment Completed";


            List<int> lstpro_id = new List<int>();
            string s = "select pro_id from [order] where user_id=" + Session["uid"] + " and order_status='pending'";
            SqlDataReader dr = obj.Fn_DataReader(s);
            while (dr.Read())
            {
                lstpro_id.Add(Convert.ToInt32(dr["pro_id"]));
            }
            foreach (int pid in lstpro_id)
            {
                string updateOrder = "update [order] set order_status='Paid' where user_id=" + Session["uid"] + " and order_status='pending' and pro_id='" + pid + "'";
                int i = obj.Fn_Nonquery(updateOrder);
            }

            string lst = "select pro_id,order_quantity from [order] where user_id=" + Session["uid"] + " and order_status='paid'";
            SqlDataReader dr1 = obj.Fn_DataReader(lst);
            List<(int proId, int quantity)> paidOrders = new List<(int, int)>();
            int qty = 0, p_id = 0, remStock = 0;
            while (dr1.Read())
            {
                p_id = Convert.ToInt32(dr1["pro_id"]);
                qty = Convert.ToInt32(dr1["order_quantity"]);
                paidOrders.Add((p_id, qty));
            }
            foreach (var item in paidOrders)
            {
                int pid = item.proId;
                qty = item.quantity;
                string stock = "select product_stock from product where product_id='" + pid + "'";
                string pstock = obj.Fn_Scalar(stock);
                int st = Convert.ToInt32(pstock);
                remStock = st - qty;
                string updateStock = "update product set product_stock='" + remStock + "' where product_id = '" + pid + "'";
                int j = obj.Fn_Nonquery(updateStock);
            }
        }
    }
}