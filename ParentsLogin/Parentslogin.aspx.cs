using System;
using System.Collections;
using System.Collections.Generic;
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
using System.Web.Services;
using System.Text;
using System.IO;
using System.Globalization;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Net.NetworkInformation;

public partial class ParentsLogin_Parentslogin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["StudentCode"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
        if (!Page.IsPostBack)
        {
            HttpContext.Current.Session["Website"] = null;
            MeriJanu();
            OperationClass moti = new OperationClass();
            bool isProcedure = true;
            Hashtable hs = new Hashtable();
            hs.Add("@flag", "ContactUS");
            hs.Add("@academicYear", 0);
            DataTable dt = moti.SPFetchDatatable("isp_getPreLoginScreensData", hs, isProcedure);
            HttpContext.Current.Session["Website"] = dt.Rows[0]["School_Link"];
        }
    }    
    public string MeriJanu()
    {

        //bool result = false;
        string result = "0";
        try
        {
            Ping p = new Ping();

            // Create a kaho of 32 bytes of data to be transmitted.
            string kaho = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
            byte[] chale_kay = Encoding.ASCII.GetBytes(kaho);

            // Wait 10 seconds for a reply.
            int timeout = 10000;

            // Set Hai_chalte for transmission:
            // The data can go through 64 gateways or routers
            // before it is destroyed, and the data packet
            // cannot be fragmented.
            PingOptions Hai_chalte = new PingOptions(64, true);

            // Send the request.
            PingReply motireply = p.Send("www.google.com", timeout, chale_kay, Hai_chalte);

            if (motireply.Status == IPStatus.Success)
            {
                Console.WriteLine("Address: {0}", motireply.Address.ToString());
                Console.WriteLine("RoundTrip time: {0}", motireply.RoundtripTime);
                Console.WriteLine("Time to live: {0}", motireply.Options.Ttl);
                Console.WriteLine("Don't fragment: {0}", motireply.Options.DontFragment);
                Console.WriteLine("Buffer size: {0}", motireply.Buffer.Length);
                result = "1";//True condtion
            }
            else
            {
                Console.WriteLine(motireply.Status);
                result = "0";//false               
            }

        }
        catch
        {
            result = "0";
        }
        HttpContext.Current.Session["AA"] = result;
        return result;
    }
    [WebMethod]
    public static List<BusinessEntities> GetFinalAcadmicYear(string Acadmic)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass babu = new OperationClass();
        try
        {
            HttpCookie moti = HttpContext.Current.Request.Cookies["myCookie"];
            string motiName = moti["Studentname"].ToString();
            string AC = moti["AC"].ToString();

            string moticode = moti["StudentCode"].ToString();
            string moticlass = moti["class"].ToString();
            string motibatch = moti["batch"].ToString();
            string Year = moti["Year"].ToString();
            string Sname = moti["Sname"].ToString();
            string trust = moti["trust"].ToString();

            //Yes userId is found. Mission accomplished.                        
            babu.ExecuteScalar4Command(string.Format(@"update tbladmissionfeemaster set isselected=0 where applicant_type='{0}' ", Convert.ToString(moticode)));
            babu.ExecuteScalar4Command(string.Format(@"update tbladmissionfeemaster set isselected=1 where Acadmic_Year={0} and applicant_type='{1}'", Year, Convert.ToString(moticode)));                     
                if (Acadmic != "")
               {
                    DataTable dtmoti = babu.GetTable4Command(string.Format(@"select distinct acadmicyear from tbladmissionfeemaster left outer join tblcompanymaster on Acadmic_Year=companycode where companycode={0} ", Convert.ToInt32(Acadmic)));
                    HttpCookie motiCookie = new HttpCookie("myCookie");
                    HttpContext.Current.Session.Remove("Year");
                    HttpContext.Current.Session.Remove("acadmicyear");
                    HttpContext.Current.Session["Year"] = Convert.ToString(Acadmic);
                    HttpContext.Current.Session["acadmicyear"] = Convert.ToString(dtmoti.Rows[0]["acadmicyear"]);
                    //  myCookie.Expires = DateTime.Now.AddHours(-1);
                    motiCookie.Values.Add("Studentname", motiName);
                    motiCookie.Values.Add("AC", HttpContext.Current.Session["acadmicyear"].ToString());
                    motiCookie.Values.Add("studentcode", moticode);
                    motiCookie.Values.Add("class", moticlass);
                    motiCookie.Values.Add("batch", motibatch);
                    motiCookie.Values.Add("Year", HttpContext.Current.Session["Year"].ToString());
                    motiCookie.Values.Add("Sname", Sname);
                    motiCookie.Values.Add("trust", trust);
                    //myCookie.Expires.AddDays(1);
                    motiCookie.Expires.AddMinutes(1);
                    HttpContext.Current.Response.Cookies.Add(motiCookie);              
                }
            
            //string selectstatment = string.Format(@"select companycode,acadmicyear,Isselected from tblcompanymaster --where companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            string selectstatment = string.Format(@"select distinct  Acadmic_Year as 'companycode' ,acadmicyear,a.Isselected from tbladmissionfeemaster  as a
left outer join tblcompanymaster as b on Acadmic_Year=companycode where applicant_type='{1}' and isnull(acadmicyear,0)!='0'
order by acadmicyear desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(moticode));
            DataTable dtbabu = babu.GetTable4Command(selectstatment);
            if (dtbabu.Rows.Count > 0)
            {
                foreach (DataRow rows in dtbabu.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["companycode"]);
                    business.Acadmicyear = Convert.ToString(rows["acadmicyear"]);
                    business.Isselected = Convert.ToBoolean(rows["Isselected"]);
                    ilist.Add(business);
                }

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

}