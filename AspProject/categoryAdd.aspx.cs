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
    public partial class categoryAdd : System.Web.UI.Page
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
            string g = "select * from category";
            DataSet ds = obj.Fn_ExeAdapter(g);
            GridView1.DataSource = ds;
            GridView1.DataBind();
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string path = "~/photos/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(path));
            
            string s = "insert into category values('"+TextBox1.Text+"','"+path+"','"+TextBox2.Text+"','"+TextBox3.Text+"')";
            int i = obj.Fn_Nonquery(s);

           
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
            TextBox txt1 = (TextBox)GridView1.Rows[i].Cells[5].Controls[0];
            TextBox txt2 = (TextBox)GridView1.Rows[i].Cells[2].Controls[0];
            TextBox txt3 = (TextBox)GridView1.Rows[i].Cells[4].Controls[0];
            
            string u = "update category set category_name = '"+txt2.Text+"',description='"+txt3.Text+"',category_status = '"+txt1.Text+"' where category_id="+get_id+"";
            int j = obj.Fn_Nonquery(u);
            Bind_Grid();
        }
    }
}