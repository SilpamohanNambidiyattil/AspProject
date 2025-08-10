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
    public partial class account : System.Web.UI.Page
    {
        ConnectionCls obj = new ConnectionCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string s = "insert into account values(" + Session["uid"] + ",'" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "')";
            int i = obj.Fn_Nonquery(s);
            Response.Redirect("bill.aspx");
        }

        protected void TextBox2_TextChanged(object sender, EventArgs e)
        {
            string accEx = "select count(account_id) from account where account_number='"+TextBox2.Text+"'";
            string accid = obj.Fn_Scalar(accEx).ToString();
            if (accid == "1")
            {
                Label5.Visible = true;
                Label5.Text = "Already exsist";
            }
            
            
        }
    }
}