using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Net;
using System.IO;
using System.Text;
using System.Net.Mail;


public partial class SMS_Send_by_Group : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (HttpContext.Current.Session["phonedata"] != "")
        {
            txtemail.Text = Convert.ToString(HttpContext.Current.Session["phonedata"]);
            HttpContext.Current.Session["phonedata"] = "";

        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string to = txtemail.Text;
        string subj = txtSubject.Text;
        string body = txtmessage.Text;

        string senderID = ConfigurationManager.AppSettings["FromEmailAddress"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

        string senderPassword = ConfigurationManager.AppSettings["FromEmailPassword"].ToString(); //"signum123"; // sender password here…

        var smtpHost = ConfigurationManager.AppSettings["SMTPHost"].ToString();
        int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);

        try
        {
            SmtpClient smtp = new SmtpClient
            {
                Host = smtpHost, // smtp server address here…
                Port = smtpPort,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Credentials = new System.Net.NetworkCredential(senderID, senderPassword),
                Timeout = 30000,

            };
            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage(senderID, to, subj, body);//add ur receiver id
            smtp.Send(message);
            Label1.Text = "mail send Sucessfully";
            txtmessage.Text = "";
            txtemail.Text = "";
            txtSubject.Text = "";
        }
        catch (Exception ex)
        {
            Label1.Text = "" + ex.ToString();
        }

        txtmessage.Text = "";
        txtemail.Text = "";
    }


    
}
