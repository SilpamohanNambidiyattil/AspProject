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
    public partial class productAdd : System.Web.UI.Page
    {
        ConnectionCls obj = new ConnectionCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string d = "select category_id,category_name from category";
                DataSet ds = obj.Fn_ExeAdapter(d);
                DropDownList1.DataSource = ds;
                DropDownList1.DataTextField = "category_name";
                DropDownList1.DataValueField = "category_id";
                DropDownList1.DataBind();

                Bind_Grid();
            }
        }
        public void Bind_Grid()
        {
            string g = "select * from product";
            DataSet ds = obj.Fn_ExeAdapter(g);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string path = "~/photos/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(path));

            string s = "select category_id from category where category_name = '"+DropDownList1.SelectedItem+"'";
            string c_id = obj.Fn_Scalar(s);
            int cat_id = Convert.ToInt32(c_id);
            string s1 = "insert into product values("+cat_id+",'"+TextBox1.Text+"','"+path+ "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "')";
            int i = obj.Fn_Nonquery(s1);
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
            TextBox txt1 = (TextBox)GridView1.Rows[i].Cells[8].Controls[0];
            string u = "update product set product_status='"+txt1.Text+"' where product_id="+get_id+"";
            int j = obj.Fn_Nonquery(u);
            Bind_Grid();

        }
    }
}