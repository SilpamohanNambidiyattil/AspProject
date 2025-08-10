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
    public partial class ViewCart : System.Web.UI.Page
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
            string s = "select cart.cart_id,product.product_name,product.price,cart.cart_quantity,cart.cart_subtotal,purchase_status from product join cart on product.product_id = cart.pro_id";
            DataSet ds = obj.Fn_ExeAdapter(s);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int i = e.RowIndex;
            int get_id = Convert.ToInt32(GridView1.DataKeys[i].Value);
            string del = "delete from cart where cart_id=" + get_id + "";
            int j = obj.Fn_Nonquery(del);
            Bind_Grid();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            Bind_Grid();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            Bind_Grid();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int get_id = Convert.ToInt32(GridView1.DataKeys[i].Value);
            GridViewRow row = GridView1.Rows[i];
            //TextBox txt = (TextBox)row.Cells[3].Controls[0];
            //TextBox txt = (TextBox)row.FindControl("txt");
            //int q = Convert.ToInt32(txt.Text);
            TextBox txt = (TextBox)row.FindControl("txtQuantity");
            int q = Convert.ToInt32(txt.Text);
            int p = Convert.ToInt32(Session["product_price"]);
            int sub = q * p;
            string up = "update cart set cart_quantity=" + q + ",cart_subtotal=" + sub + " where cart_id=" + get_id + "";
            int j = obj.Fn_Nonquery(up);
            GridView1.EditIndex = -1;
            Bind_Grid();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            List<int> lstcart_id = new List<int>();
            string s = "select cart_id from cart where user_id="+Session["uid"]+" and purchase_status='No'";
            SqlDataReader dr = obj.Fn_DataReader(s);
            while (dr.Read())
            {
                lstcart_id.Add(Convert.ToInt32(dr["cart_id"]));
            }
            //dr.Close();
            foreach (int cid in lstcart_id)
            {
                string sel = "select * from cart where cart_id="+cid+" and user_id="+Session["uid"]+" and purchase_status='No'";
                SqlDataReader dr1 =obj.Fn_DataReader(sel);
                int  q = 0, p_id = 0,sub=0;
                string d = "";
                while (dr1.Read())
                {
                    p_id = Convert.ToInt32(dr1["pro_id"]);
                    q = Convert.ToInt32(dr1["cart_quantity"]);
                    sub = Convert.ToInt32(dr1["cart_subtotal"]);
                    d = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                }
                //dr1.Close();
                string ins = "insert into [order] values("+Session["uid"] +","+p_id+","+q+ ",'" + d + "'," + sub+",'pending') ";
                obj.Fn_Nonquery(ins);
                string dele = "delete from cart where cart_id="+cid+"";
                obj.Fn_Nonquery(dele);
            }
            string grandTotal = "select sum(order_subtotal) from [order] where user_id="+Session["uid"]+ " and order_status='pending'";
            string i=obj.Fn_Scalar(grandTotal);
            int total = 0;
            //if (!string.IsNullOrEmpty(grandTotal))
            //{
            //    total = Convert.ToInt32(grandTotal);
            //}
            total = Convert.ToInt32(i);
            //int g_total = string.IsNullOrEmpty(grandTotal) ? 0 : Convert.ToInt32(grandTotal);
            //auto generate bill id
            string b = "select max(bill_id) from bill";
            string maxbillid = obj.Fn_Scalar(b);
            int b_id = 0;
            if (maxbillid == "")
            {
                b_id = 1;
            }
            else
            {
                int newbillid = Convert.ToInt32(maxbillid);
                b_id = newbillid + 1;
            }
            string bill_date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string billins = "insert into bill values("+ b_id + ","+Session["uid"]+ ",'" + bill_date + "',"+ total + ")";
            int j=obj.Fn_Nonquery(billins);
            Bind_Grid();
            //Response.Redirect("bill.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("bill.aspx");
        }
    }
}