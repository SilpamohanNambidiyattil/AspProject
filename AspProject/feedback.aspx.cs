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
    public partial class feedback : System.Web.UI.Page
    {
        ConnectionCls obj = new ConnectionCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            //string s = "select * from product where product_id = "+Session["pro_id"]+"";
            //SqlDataReader dr = obj.Fn_DataReader(s);
            //int p_id = 0;
            //while (dr.Read())
            //{
            //    p_id = Convert.ToInt32(dr["product_id"]);

            //}
            int uid = Convert.ToInt32(Session["uid"]);
            int pid = Convert.ToInt32(Session["pro_id"]);
            string feedbackText = TextBox1.Text.Replace("'", "''");
            //string d = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string d = "";
            d = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string feed_ins = "insert into feedback values(" + Session["uid"] + "," + pid + ",'"+feedbackText+"',null,'" + d + "','send') ";
            obj.Fn_Nonquery(feed_ins);
            Response.Write("Thank you for your feedback!");
        }
    }
}