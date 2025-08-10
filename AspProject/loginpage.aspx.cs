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
    public partial class loginpage : System.Web.UI.Page
    {
        ConnectionCls obj = new ConnectionCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string sel = "select count(register_id) from login where username='"+TextBox1.Text+"' and password='"+TextBox2.Text+"'";
            string id = obj.Fn_Scalar(sel);
            int L_id = Convert.ToInt32(id);
            if (L_id == 1)
            {
                string s1 = "select register_id from login where username='"+TextBox1.Text+"'and password='"+TextBox2.Text+"'";
                string regid = obj.Fn_Scalar(s1);
                Session["uid"] = regid;
                string s2 = "select log_type from login where username='"+TextBox1.Text+"' and password='"+TextBox2.Text+"'";
                string logged = obj.Fn_Scalar(s2);
                
                if (logged == "admin")
                {
                    Response.Redirect("categoryAdd.aspx");
                }
                else if (logged == "user")
                {
                    Response.Redirect("userHomepage.aspx");
                }
            }
        }
    }
}