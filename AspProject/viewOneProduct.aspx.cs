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
    public partial class viewOneProduct : System.Web.UI.Page
    {
        ConnectionCls obj = new ConnectionCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            string s = "select * from product where product_id="+Session["pro_id"]+"";
            SqlDataReader dr = obj.Fn_DataReader(s);
            while (dr.Read())
            {
                Label1.Text = dr["product_name"].ToString();
                Label2.Text = dr["product_description"].ToString();
                Label3.Text = dr["price"].ToString();
                Session["product_price"] = Convert.ToInt32(dr["price"]);
                //string fileName = dr["image"].ToString();
                //Image1.ImageUrl = "~/photos" + fileName;
                Image1.ImageUrl = dr["image"].ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string id = "select max(cart_id) from cart";
            string maxcartid = obj.Fn_Scalar(id);
            int cart_id = 0;
            if (maxcartid == "")
            {
                cart_id = 1;
            }
            else
            {
                int newcartid = Convert.ToInt32(maxcartid);
                cart_id = newcartid+1;
            }
            int q = Convert.ToInt32(TextBox1.Text);
            int p = Convert.ToInt32(Session["product_price"]);
            int Sub = p * q;

            string s = "insert into cart values("+cart_id+","+Session["pro_id"]+","+Session["uid"]+","+TextBox1.Text+","+Sub+",'No')";
            int i = obj.Fn_Nonquery(s);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("userHomepage.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewCart.aspx");
        }
    }
}