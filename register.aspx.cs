using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Net;
using System.IO;
using PdfToImage;
using System.Diagnostics;
using System.Xml;
using System.Text.RegularExpressions;
using System.Data.Common;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;
using System.Reflection;

public partial class register : System.Web.UI.Page
{
    Encryption encryption = new Encryption();
   
    protected void Page_Load(object sender, EventArgs e)
    {

    }



    [WebMethod]
    public static string BindAcadmicyear()
    {
        string Returnvalue = "";
        OperationClass op = new OperationClass();

        Returnvalue = op.ExecuteScalar4Command(string.Format(@" select top 1 acadmicyear from tblcompanymaster order by CompanyCode desc"));


        string year = op.ExecuteScalar4Command(string.Format(@" select top 1 CompanyCode from tblcompanymaster order by CompanyCode desc"));

        HttpContext.Current.Session["OnlineYear"] = year;

        return Returnvalue;
    }


    [WebMethod]
    public static string registernew(string UserName, string mobile, string StudentPassword, string RePassword)
    {
        string Returnvalue="";
         OperationClass opration = new OperationClass();
         Encryption encryption = new Encryption();
        try
        {
            string password = "",pass1="", mobi = "" ;
            string ChangeEnPassword="", NewSaltValue = "";

            pass1=UserName.Substring(1,3);
           // mobi=mobile.Substring(5,3);
            mobi = mobile.Substring(mobile.Length - 4, 4);

          //  password = "On"+pass1+"ad"+mobi+"";
            password = "" + StudentPassword + "";

            if (password != "")
            {
                NewSaltValue = encryption.CreateSalt(5);
                ChangeEnPassword = encryption.CreatePasswordHash(password, NewSaltValue);
            }

            string academicyear = opration.ExecuteScalar4Command(string.Format(@"select MAX(CompanyCode)as academicyear from tblcompanymaster"));

            string insert = opration.ExecuteScalar4Command(string.Format(@"IF NOT EXISTS( SELECT Username,mobile FROM tblstudentuser
 	          WHERE Username= '{0}' AND mobile= '{1}' )
              BEGIN
              insert into tblstudentuser(UserName,Mobile,PasswordOG,Password,Createdon,Createdby,Status,SaltValue,LoginStatus,ProfileStatus,IsInterviewd,Admission,Password1,RePassword) 
              values ('{0}','{1}','{2}','{3}',getdate(),1,1,'{4}',1,1,0,0,'{5}','{6}')   select 10
                end else 
                begin 
                select 20
                end", UserName, mobile, password, ChangeEnPassword, NewSaltValue, StudentPassword, RePassword, academicyear));
                        
            Returnvalue = insert;                           
            if (insert == "10")
            {
               
              //newaddTOSessionMobile(UserName,password, mobile);
                Returnvalue = UserName + ' ' + password;     
             // string userpswd = UserName + " " + password;
            //  Returnvalue = userpswd;

            }

        }
        catch (Exception ex)
        {
 
        }
        

        return Returnvalue;
    }

    [WebMethod]
    public static string newaddTOSessionMobile(string username1,string password, string mobile)
    {
        string result = "";
        OperationClass operation = new OperationClass();
        try
        {
            //string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            //string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            //string username = ConfigurationManager.AppSettings["SMSID"].ToString();


            string SMSUSER = "IRISNL";//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = "123456"; //"signum123"; // sender password here…

            string username = "mishra";


         
            string msg1 = "Your Login Details are UserName:"+username1+" \n Register Mobile No:"+mobile+" \n Password:"+password+".";
            //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = mobile;
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            //string url = string.Format(@"http://sms1.businesslead.co.in:/sendSMS?username=Signum&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

            //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);

            string url = string.Format(@"http://103.233.79.246//submitsms.jsp?user=EDUSOFT&key=c25eb5aea9XX&mobile={1}&message={0}&senderid=VICTOR&accusage=1", msg1, msg2);

            WebRequest req = null;
            WebResponse res = null;
            req = WebRequest.Create(url);
            res = req.GetResponse();

         

        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending", ex.Message);
        }
        return result;
    }
}