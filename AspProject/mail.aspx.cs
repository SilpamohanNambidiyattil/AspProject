using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace AspProject
{
    public partial class mail : System.Web.UI.Page
    {
        ConnectionCls obj = new ConnectionCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                if (Session["uid"] == null)
                {
                    Response.Write("Session admin_id is NULL<br>");
                    return;
                }

                if (Request.QueryString["feedback_id"] == null)
                {
                    Response.Write("QueryString fid is NULL<br>");
                    return;
                }

                fetchEmail();
                TextBox3.Text = "Subject";
                TextBox4.Text = "Content";
            }
        }

        public  void fetchEmail()
        {
            
            int adminId = Convert.ToInt32(Session["uid"]);
            int feedbackId = Convert.ToInt32(Request.QueryString["feedback_id"]);

            //string fetch = $@"select admin.admin_email,[user].user_email from feedback join [user] on feedback.user_id = [user].user_id join admin on admin.admin_id = {adminId} where feedback.feedback_id = {feedbackId}";
            string fetch= "SELECT admin.admin_email, [user].user_email " + "FROM feedback " + "JOIN [user] ON feedback.user_id = [user].user_id " + "JOIN admin ON admin.admin_id = " + adminId + " " + "WHERE feedback.feedback_id = " + feedbackId;
            SqlDataReader dr = obj.Fn_DataReader(fetch);
            string uemail = "";
            string aemail = "";
            if (dr.Read())
            {
                aemail = dr["admin_email"].ToString();
                uemail = dr["user_email"].ToString();
            }
            TextBox1.Text = aemail;
            TextBox2.Text = uemail;
        }

        protected void TextBox3_TextChanged(object sender, EventArgs e)
        {
            if (TextBox3.Text == "Subject")
            {
                TextBox3.Text = "";
            }
        }

        protected void TextBox4_TextChanged(object sender, EventArgs e)
        {
            if (TextBox4.Text == "Content")
            {
                TextBox4.Text = "";
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string fromEmail = TextBox1.Text;
            string toEmail = TextBox2.Text;
            string subject = TextBox3.Text;
            string body = TextBox4.Text;

            //string gmailUser = "sillpamohan97@gmail.com";
            string gmailPass = "xhoy ppdy ogyd ksja";

            try
            {
                SendEmail2("Admin", fromEmail, gmailPass, "User", toEmail, subject, body);
                Label1.Text = "Email sent successfully!";
            }
            catch (Exception ex)
            {
                Label1.Text = "Error sending email: " + ex.Message;
            }
            int feedId = Convert.ToInt32(Request.QueryString["feedback_id"]);
            string feedUpdate = "update feedback set feedback_status = 'replied', reply = 'send' where feedback_id = "+feedId+"";
            int i = obj.Fn_Nonquery(feedUpdate);
        }

        public static void SendEmail2(string yourName, string yourGmailUserName, string yourGmailPassword, string toName, string toEmail, string subject, string body)
        {
            string to = toEmail; //To address
            string from = yourGmailUserName; //From address
            MailMessage message = new MailMessage(from, to);

            string mailbody = body;
            message.Subject = subject;
            message.Body = mailbody;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            SmtpClient client = new SmtpClient("smtp.gmail.com", 587); //Gmailsmtp

            System.Net.NetworkCredential basicCredential1 = new System.Net.NetworkCredential(yourGmailUserName, yourGmailPassword);
            client.EnableSsl = true;
            client.UseDefaultCredentials = true;
            client.Credentials = basicCredential1;
            try
            {
                client.Send(message);
            }

            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}