using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.IO;
public partial class Reports_StudentAttendanceReport : System.Web.UI.Page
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
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentDetails2()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
          //  DateTime dt = new DateTime(2018, 7, 24);
            /*DateTime dateend = new DateTime();
            dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateend.ToString("dd/MM/yyyy");*/

            DataTable dtmain = new DataTable();
            string m1 = "June";
            decimal i1 = 6;
            String a = operation.ExecuteScalar4Command(string.Format(@"select Class_Name from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"]))
                
                );
            string ap = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1}  and datepart(MM,AttendenceDate)='6' and Present='P'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));

            string am = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where Class_name='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='6' and StudentCode='{2}'", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string aa = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1}  and datepart(MM,AttendenceDate)='6' and Present='a'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            decimal aav = 0;
            if (Convert.ToDecimal(am) != 0)
            {
                decimal aav0 = ((Convert.ToDecimal(ap) * 100) / Convert.ToDecimal(am));
                 aav = decimal.Round(aav0, 0); 
            }
            
            
            dtmain.Columns.AddRange(new DataColumn[]
                                   {
                                    new DataColumn("id"),
                                    new DataColumn("Month"),
                                    new DataColumn("Total_Days"),
                                    new DataColumn("Present"),
                                    new DataColumn("Absent"), //1 
                                    new DataColumn("Average"),
                                    



                                   });
            DataRow rowm = dtmain.NewRow();
            rowm["id"] = i1;
            rowm["Month"] = m1;
            rowm["Total_Days"] = am; rowm["Present"] = ap; rowm["Absent"] = aa; rowm["Average"] = aav;
          //  int yourPosition = 0;
            dtmain.Rows.Add(rowm);
           // DataTable dta = operation.GetTable4Command(a);
            string m2 = "July";
            decimal i2 = 7;
            string bp = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='7' and Present='P'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string bm = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where Class_name='{0}' and datepart(MM,AttendenceDate)='7' and acadmic_year={1} and StudentCode='{2}' ", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string ba = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='7' and Present='a'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
           // decimal dv = (Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm);
           // decimal bav = decimal.Round(/*((Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm))*/ dv, 0);
            decimal bav = 0;
            if (Convert.ToDecimal(bm) != 0)
            {
                decimal bav0 = ((Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm));
                bav = decimal.Round(bav0, 0);
            }
            DataRow rowma = dtmain.NewRow();
            rowma["id"] = i2;
            rowma["Month"] = m2;
            rowma["Total_Days"] = bm; rowma["Present"] = bp; rowma["Absent"] = ba; rowma["Average"] = bav;
            dtmain.Rows.Add(rowma);
            string m3 = "August";
            decimal i3 = 8;
            string cp = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='8' and Present='P'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string cm = operation.ExecuteScalar4Command(string.Format(@"select  isnull(count(Present),0) from tblstudentattendencedetails where Class_name='{0}' and datepart(MM,AttendenceDate)='8' and acadmic_year={1} and StudentCode='{2}'", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string ca = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='8' and Present='a'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            // decimal dv = (Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm);
            // decimal bav = decimal.Round(/*((Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm))*/ dv, 0);
            decimal cav = 0;
            if (Convert.ToDecimal(cm) != 0)
            {
                cav = decimal.Round(((Convert.ToDecimal(cp) * 100) / Convert.ToDecimal(cm)),0);   
            }
            DataRow rowmb = dtmain.NewRow();
            rowmb["id"] = i3;
            rowmb["Month"] = m3;
            rowmb["Total_Days"] = cm; rowmb["Present"] = cp; rowmb["Absent"] = ca; rowmb["Average"] = cav;
            dtmain.Rows.Add(rowmb);
            string m4 = "September";
            decimal i4 = 9;
            string dp = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='9' and Present='P'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string dm = operation.ExecuteScalar4Command(string.Format(@"select  isnull(count(Present),0) from tblstudentattendencedetails where Class_name='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='9' and StudentCode='{2}'", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string da = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='9' and Present='a'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            // decimal dv = (Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm);
            // decimal bav = decimal.Round(/*((Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm))*/ dv, 0);
            decimal dav = 0;
            if (Convert.ToDecimal(dm) != 0)
            {
                dav = decimal.Round(((Convert.ToDecimal(dp) * 100) / Convert.ToDecimal(dm)), 0);
            }
            DataRow rowmc = dtmain.NewRow();
            rowmc["id"] = i4;
            rowmc["Month"] = m4;
            rowmc["Total_Days"] = dm; rowmc["Present"] = dp; rowmc["Absent"] = da; rowmc["Average"] = dav;
            dtmain.Rows.Add(rowmc);
            string m5 = "October";
            decimal i5 = 10;
            string ep = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='10' and Present='P'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string em = operation.ExecuteScalar4Command(string.Format(@"select  isnull(count(Present),0) from tblstudentattendencedetails where Class_name='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='10' and StudentCode='{2}'", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string ea = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='10' and Present='a'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            // decimal dv = (Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm);
            // decimal bav = decimal.Round(/*((Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm))*/ dv, 0);
            decimal eav = 0;
            
            if (Convert.ToDecimal(em) != 0)
            {
                eav = decimal.Round(((Convert.ToDecimal(ep) * 100) / Convert.ToDecimal(em)), 0);
            }
            DataRow rowmd = dtmain.NewRow();
            rowmd["id"] = i5;
            rowmd["Month"] = m5;
            rowmd["Total_Days"] = em; rowmd["Present"] = ep; rowmd["Absent"] = ea; rowmd["Average"] = eav;
            dtmain.Rows.Add(rowmd);
            string m6 = "November";
            decimal i6 = 11;
            string fp = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='11' and Present='P'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string fm = operation.ExecuteScalar4Command(string.Format(@"select  isnull(count(Present),0) from tblstudentattendencedetails where Class_name='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='11' and StudentCode='{2}'", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string fa = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='11' and Present='a'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            // decimal dv = (Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm);
            // decimal bav = decimal.Round(/*((Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm))*/ dv, 0);
            decimal fav = 0;
            if (Convert.ToDecimal(fm) != 0)
            {
                fav = decimal.Round(((Convert.ToDecimal(fp) * 100) / Convert.ToDecimal(fm)), 0);
            }
            DataRow rowme = dtmain.NewRow();
            rowme["id"] = i6;
            rowme["Month"] = m6;
            rowme["Total_Days"] = fm; rowme["Present"] = fp; rowme["Absent"] = fa; rowme["Average"] = fav;
            dtmain.Rows.Add(rowme);
            string m7 = "December";
            decimal i7 = 12;
            string gp = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='12' and Present='P'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string gm = operation.ExecuteScalar4Command(string.Format(@"select  isnull(count(Present),0) from tblstudentattendencedetails where Class_name='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='12' and StudentCode='{2}'", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string ga = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='12'  and Present='a'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            // decimal dv = (Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm);
            // decimal bav = decimal.Round(/*((Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm))*/ dv, 0);
            decimal gav = 0;
            if (Convert.ToDecimal(gm) != 0)
            {
                gav = decimal.Round(((Convert.ToDecimal(gp) * 100) / Convert.ToDecimal(gm)), 0);
            }
            DataRow rowmf = dtmain.NewRow();
            rowmf["id"] = i7;
            rowmf["Month"] = m7;
            rowmf["Total_Days"] = gm; rowmf["Present"] = gp; rowmf["Absent"] = ga; rowmf["Average"] = gav;
            dtmain.Rows.Add(rowmf);
            string m8 = "January";
            decimal i8 = 1;
            string hp = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='1'  and Present='P'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string hm = operation.ExecuteScalar4Command(string.Format(@"select  isnull(count(Present),0) from tblstudentattendencedetails where Class_name='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='1' and StudentCode='{2}'", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string ha = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='1' and Present='a'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            // decimal dv = (Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm);
            // decimal bav = decimal.Round(/*((Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm))*/ dv, 0);
            decimal hav = 0;
            if (Convert.ToDecimal(hm) != 0)
            {
                hav = decimal.Round(((Convert.ToDecimal(hp) * 100) / Convert.ToDecimal(hm)), 0);
            }
            DataRow rowmg = dtmain.NewRow();
            rowmg["id"] = i8;
            rowmg["Month"] = m8;
            rowmg["Total_Days"] = hm; rowmg["Present"] = hp; rowmg["Absent"] = ha; rowmg["Average"] = hav;
            dtmain.Rows.Add(rowmg);
            string m9 = "February";
            decimal i9 = 2;
            string ip = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='2' and Present='P'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string im = operation.ExecuteScalar4Command(string.Format(@"select  isnull(count(Present),0) from tblstudentattendencedetails where Class_name='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='2' and StudentCode='{2}'", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string ia = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='2' and Present='a'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            // decimal dv = (Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm);
            // decimal bav = decimal.Round(/*((Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm))*/ dv, 0);
            decimal iav = 0;
            if (Convert.ToDecimal(im) != 0)
            {
                iav = decimal.Round(((Convert.ToDecimal(ip) * 100) / Convert.ToDecimal(im)), 0);
            }
            DataRow rowmh = dtmain.NewRow();
            rowmh["id"] = i9;
            rowmh["Month"] = m9;
            rowmh["Total_Days"] = im; rowmh["Present"] = ip; rowmh["Absent"] = ia; rowmh["Average"] = iav;
            dtmain.Rows.Add(rowmh);
            string m10 = "March";
            decimal i10 = 3;
            string jp = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='3'  and Present='P'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string jm = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where Class_name='{0}' and acadmic_year={1}  and datepart(MM,AttendenceDate)='3' and StudentCode='{2}'", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string ja = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and datepart(MM,AttendenceDate)='3'  and Present='a'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            // decimal dv = (Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm);
            // decimal bav = decimal.Round(/*((Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm))*/ dv, 0);
            decimal jav = 0;
            if (Convert.ToDecimal(jm) != 0)
            {
                jav = decimal.Round(((Convert.ToDecimal(jp) * 100) / Convert.ToDecimal(jm)), 0);
            }
            DataRow rowmi = dtmain.NewRow();
            rowmi["id"] = i10;
            rowmi["Month"] = m10;
            rowmi["Total_Days"] = jm; rowmi["Present"] = jp; rowmi["Absent"] = ja; rowmi["Average"] = jav;
            dtmain.Rows.Add(rowmi);
            string m11 = "April";
            decimal i11 = 4;
            string kp = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1}  and datepart(MM,AttendenceDate)='4' and Present='P'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string km = operation.ExecuteScalar4Command(string.Format(@"select  isnull(count(Present),0) from tblstudentattendencedetails where Class_name='{0}' and acadmic_year={1}  and datepart(MM,AttendenceDate)='4' and StudentCode='{2}'", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string ka = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1}  and datepart(MM,AttendenceDate)='4' and Present='a'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            // decimal dv = (Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm);
            // decimal bav = decimal.Round(/*((Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm))*/ dv, 0);
            decimal kav = 0;
            if (Convert.ToDecimal(km) != 0)
            {
                kav = decimal.Round(((Convert.ToDecimal(kp) * 100) / Convert.ToDecimal(km)), 0);
            }
            DataRow rowmj = dtmain.NewRow();
            rowmj["id"] = i11;
            rowmj["Month"] = m11;
            rowmj["Total_Days"] = km; rowmj["Present"] = kp; rowmj["Absent"] = ka; rowmj["Average"] = kav;
            dtmain.Rows.Add(rowmj);
            string m12 = "May";
            decimal i12 = 5;
            string lp = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1}  and datepart(MM,AttendenceDate)='5' and Present='P'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string lm = operation.ExecuteScalar4Command(string.Format(@"select  isnull(count(Present),0) from tblstudentattendencedetails where Class_name='{0}' and acadmic_year={1}  and datepart(MM,AttendenceDate)='5' and StudentCode='{2}'", a, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(HttpContext.Current.Session["StudentCode"])));
            string la = operation.ExecuteScalar4Command(string.Format(@"select isnull(count(Present),0) from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1}  and datepart(MM,AttendenceDate)='5' and Present='a'", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
            // decimal dv = (Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm);
            // decimal bav = decimal.Round(/*((Convert.ToDecimal(bp) * 100) / Convert.ToDecimal(bm))*/ dv, 0);
            decimal lav = 0;
            if (Convert.ToDecimal(lm) != 0)
            {
                lav = decimal.Round(((Convert.ToDecimal(lp) * 100) / Convert.ToDecimal(lm)), 0);
            }
            DataRow rowmk = dtmain.NewRow();
            rowmk["id"] = i12;
            rowmk["Month"] = m12;
            rowmk["Total_Days"] = lm; rowmk["Present"] = lp; rowmk["Absent"] = la; rowmk["Average"] = lav;
            dtmain.Rows.Add(rowmk);
            //dtmain.Rows.InsertAt(dtmain.Rows[1], 1);
            foreach (DataRow row in dtmain.Rows)
            {
                BusinessEntities bus = new BusinessEntities();
                bus.totalcardAmount = Convert.ToDecimal(row["id"]);
                bus.institute = Convert.ToString(row["Month"]);
                bus.GrandUniform = Convert.ToDecimal(row["Total_Days"] == DBNull.Value ? 0 : row["Total_Days"]);
                bus.SingleMonthFee = Convert.ToDecimal(row["Present"]);
                bus.GrandBook = Convert.ToDecimal(row["Absent"]);
                bus.ComputerMonth = Convert.ToDecimal(row["Average"]);
                ilist.Add(bus);
            }
            
            
           /* DataTable dtb = operation.GetTable4Command(b);
            string c = string.Format(@"select * from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and attendenceMonth='Aug'", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtc = operation.GetTable4Command(c);
            string d = string.Format(@"select * from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and attendenceMonth='Sep'", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtd = operation.GetTable4Command(d);
            string e = string.Format(@"select * from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and attendenceMonth='Oct'", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dte = operation.GetTable4Command(e);
            string f = string.Format(@"select * from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and attendenceMonth='Nov'", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtf = operation.GetTable4Command(f);
            string g = string.Format(@"select * from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and attendenceMonth='Dec'", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtg = operation.GetTable4Command(g);
            string h = string.Format(@"select * from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and attendenceMonth='Jan'", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dth = operation.GetTable4Command(h);
            string i = string.Format(@"select * from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and attendenceMonth='Feb'", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dti = operation.GetTable4Command(i);
            string j = string.Format(@"select * from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and attendenceMonth='March'", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtj = operation.GetTable4Command(j);
            string k = string.Format(@"select * from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and attendenceMonth='April'", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtk = operation.GetTable4Command(k);
            string l = string.Format(@"select * from tblstudentattendencedetails where StudentCode='{0}' and acadmic_year={1} and attendenceMonth='May'", studentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtl = operation.GetTable4Command(l);
            string sql = string.Format(@"select * from tblstudentattendencedetails where DATEDIFF(d,convert(varchar,a.AttendenceDate,103),'" + enddate + "') =0");*/

        }
        catch (Exception e)
        {
            return null;

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentattendenceDetails2(string val)
    {
         OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        try
        {
            DataTable dt = new DataTable();
            dt = operation.GetTable4Command(string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
as Date , upper(present) present from tblstudentattendencedetails where StudentCode='{0}'
and Acadmic_year={1}
and datepart(MM,AttendenceDate)='{2}' order by AttendenceDate", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), val));

            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities bus = new BusinessEntities();
                bus.state = Convert.ToString(row["Date"].ToString()==""? "0": row["Date"]);
                bus.AM = Convert.ToString(row["present"].ToString() == "" ? "0" : row["present"]);
                ilist.Add(bus);
            }     
        
        }
        catch (Exception e)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentpresentattendenceDetails2(string val)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        try
        {
            DataTable dt = new DataTable();
            dt = operation.GetTable4Command(string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
as Date , upper(present) present from tblstudentattendencedetails where StudentCode='{0}'
and Acadmic_year={1} and present='P'
and datepart(MM,AttendenceDate)='{2}' order by AttendenceDate", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), val));

            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities bus = new BusinessEntities();
                bus.state = Convert.ToString(row["Date"].ToString() == "" ? "0" : row["Date"]);
                bus.AM = Convert.ToString(row["present"].ToString() == "" ? "0" : row["present"]);
                ilist.Add(bus);
            }

        }
        catch (Exception e)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentabsentattendenceDetails2(string val)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        try
        {
            DataTable dt = new DataTable();
            dt = operation.GetTable4Command(string.Format(@"select Convert(varchar(10),AttendenceDate,103) 
as Date , upper(present) present from tblstudentattendencedetails where StudentCode='{0}'
and Acadmic_year={1} and present='a'
and datepart(MM,AttendenceDate)='{2}' order by AttendenceDate", Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), val));

            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities bus = new BusinessEntities();
                bus.state = Convert.ToString(row["Date"].ToString() == "" ? "0" : row["Date"]);
                bus.AM = Convert.ToString(row["present"].ToString() == "" ? "0" : row["present"]);
                ilist.Add(bus);
            }

        }
        catch (Exception e)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetStudentDetails(string studentCode, string startdate, string enddate)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "", condition1 = "", condtnstdcode = "", con="";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

            string batchcode = operation.ExecuteScalar4Command(string.Format(@"select distinct(Batch_Code) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string Class = operation.ExecuteScalar4Command(string.Format(@"select distinct(Class_Name) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string Division = operation.ExecuteScalar4Command(string.Format(@"select distinct(Division) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string date = startdate + " - " + enddate;
            HttpContext.Current.Session["date"] = date;
            if (studentCode != "")
            {
                if (studentCode.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + studentCode.ToLower().Trim() + "'";
                }
                orderClause = "  order by a.batch_id asc";

            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and convert(varchar,a.batch_code) in (select BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }
            if (Class != "" && Class != "0" && Class != "Select")
            {
                condition += " and a.class_name='" + Class + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')=0";

                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + enddate + "')>=0";

                orderClause = " order by a.created_on asc";
            }
            DataTable dtdate = operation.GetTable4Command(
            string.Format(@"select distinct right('000' +convert(varchar(2), day(AttendenceDate)),2) as 'AttendenceDate'
from tblstudentAttendencedetails a,tblstudentmaster b where  a.studentcode = b.student_code and a.acadmic_year={0} {5} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition, orderClause, batchcode, condtnstdcode));

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct isnull(a.Roll_Number,0) Roll_Number,convert(varchar,Student_Code) as studentcode,
isnull(Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 'Father_Mobile',
Name +' '+Father_Name+' '+ Surname as 'Name',upper('YYY') batchcode,batch_for BatchFor,upper(division) div,
Ltrim(Rtrim(present)) present,day(a.AttendenceDate) as 'days',Month(a.AttendenceDate) as 'MM',
upper (LEFT(DATENAME(MONTH,[AttendenceDate]),3) ) + '-' + CAST(YEAR(AttendenceDate) AS VARCHAR(4)) MONTH,day_status
from tblstudentAttendencedetails a,tblstudentmaster b,tblbatchmaster c 
where a.acadmic_year=c.acadmic_year and  a.studentcode = b.student_code and batch_for=class_name and a.acadmic_year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition, orderClause));

            DataTable dtmain = new DataTable();
            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                {
                     new DataColumn("RN"),
                     new DataColumn("Name"),
                 });
                if (dtdate.Rows.Count > 0)
                {
                    var i = 0;
                    foreach (DataRow rr2 in dtdate.Rows)
                    {
                        dtmain.Columns.AddRange(new DataColumn[] { new DataColumn(dtdate.Rows[i]["AttendenceDate"].ToString()) });
                        i++;
                    }
                    dtmain.Columns.AddRange(new DataColumn[]
                {
                     new DataColumn("Present"),
                     new DataColumn("Working"),
                     new DataColumn("%(Atnd)"),
                });
                }
                var pre = "";
                DataView dvfilter = new DataView(dtadmission);
                DataTable dt = dvfilter.ToTable(true, "studentcode");
                foreach (DataRow rows in dt.Rows)
                {

                    foreach (DataRow rr2 in dtdate.Rows)
                    {

                        float TP = 0; float TW = 0;
                        var z = 2;

                        DataView dvstudentwise = new DataView(dtadmission, "studentcode=" + Convert.ToString(rows["studentcode"]) + " ", "days", DataViewRowState.OriginalRows);
                        DataRow row = dtmain.NewRow();
                        foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                        {
                            Hashtable BatchDetails = new Hashtable();

                            BatchDetails.Add("div", rr["div"]);
                            BatchDetails.Add("BatchFor", rr["BatchFor"]);
                            BatchDetails.Add("MONTH", rr["MONTH"]);
                            HttpContext.Current.Session["BatchFor"] = BatchDetails;

                            row[0] = rr["Roll_Number"];
                            row[1] = rr["Name"];
                            if (dtdate.Rows.Count > 0)
                            {
                                row[z] = rr["present"];
                                if (row[z].ToString() == "P" || row[z].ToString() == "p")
                                {
                                    TP = TP + 1;
                                    TW = TW + 1;
                                }
                                else if (row[z].ToString() != "H" && row[z].ToString() != "U")
                                {
                                    TW = TW + 1;
                                }
                                z++;
                            }
                            row[z + 0] = TP;
                            row[z + 1] = TW;
                            row[z + 2] = Math.Round((TP / TW) * 100);
                        }
                        if (pre != row[1])
                        {
                            dtmain.Rows.Add(row);
                            pre = row[1].ToString();
                        }
                    }

                }

                if (dtadmission.Rows.Count > 0)
                {
                    int cnt = 0;
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["studentcode"]);
                        bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                        bussiness.FatherMobile = Convert.ToString(row["Father_Mobile"]);
                        bussiness.SelfMobile = Convert.ToString(row["Self_Mobile"]);
                        bussiness.Present = Convert.ToString(row["present"]);
                        bussiness.Date = Convert.ToString(row["days"]) + "/" + Convert.ToString(row["mm"]);
                        ilist.Add(bussiness);
                    }
                }

                HttpContext.Current.Session["dt"] = dtmain;
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
    [WebMethod]
    public static void ViewFile()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            DataTable dtadmission = (DataTable)(HttpContext.Current.Session["dt"]);
            //if (dtadmission.Rows.Count > 0)
                operation.createhtml(dtadmission, "AttendanceRegister", "Attendance Register", 0);
            //operation.creatExcel(dtadmission, "AttendanceRegister", "Attendance Register", 0);
        }
        catch (Exception)
        {
            throw;
        }        
    }
    [WebMethod]
    public static List<BusinessEntities> GetDate(string startdate, string enddate, string studentCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string batchcode = operation.ExecuteScalar4Command(string.Format(@"select distinct(Batch_Code) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string Class = operation.ExecuteScalar4Command(string.Format(@"select distinct(Class_Name) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string Division = operation.ExecuteScalar4Command(string.Format(@"select distinct(Division) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string condition = "", orderClause = "", condition1 = "", condtnstdcode = "", con = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (studentCode != "YYY" && studentCode != "yyy")
            {
                condtnstdcode = " and Student_Code='" + studentCode + "'";
            }
            if (batchcode != "" && batchcode.ToUpper() != "YYY")
            {
                condition1 = " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
            }
            if (Division != "0" && Division.ToLower() != "select")
            {
                con = " and division='"+Division.Trim()+"'";
            }
            if (Class != "0" && Class.ToLower() != "select" && Class !="Select")
            {
                con = " and class_name='" + Class.Trim() + "'";
            }
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')=0";

                // orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + "and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + enddate + "')>=0";

                //orderClause = " order by a.created_on asc";
            }
            DataTable dtadmission = operation.GetTable4Command(
                     string.Format(@"select distinct day(a.AttendenceDate) as 'days',Month(a.AttendenceDate) as 'MM',day_status
from tblstudentAttendencedetails a,tblstudentmaster b where  a.studentcode = b.student_code and a.batch_code in(select distinct batchcode from tblbatchmaster where  acadmic_year={0} {1} ) and a.acadmic_year={0} {5} {2} {3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition, orderClause, batchcode, condtnstdcode, Class, con));
            if (dtadmission.Rows.Count > 0)
            {
                // createhtml(dtadmission);
                // operation.createhtml(dtadmission, "AttendenceRegister", "Attendence Register");
                //HttpContext.Current.Session["dtdatedetails"] = dtadmission;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.Date = Convert.ToString(row["days"]) + "/" + Convert.ToString(row["mm"]);
                    bussiness.Day = Convert.ToInt32(row["days"]);
                    int DyStatus = Convert.ToInt32(row["day_status"]);
                    if (DyStatus == 1)
                    {
                        bussiness.DayStatus = "W";
                    }
                    else if (DyStatus == 2)
                    {
                        bussiness.DayStatus = "H";
                    }
                    else
                    {
                        bussiness.DayStatus = "U";
                    }
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetStudents(string startdate, string enddate, string studentCode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string batchcode = operation.ExecuteScalar4Command(string.Format(@"select distinct(Batch_Code) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string Class = operation.ExecuteScalar4Command(string.Format(@"select distinct(Class_Name) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string Division = operation.ExecuteScalar4Command(string.Format(@"select distinct(Division) from tblstudentattendencedetails where StudentCode={0} and Acadmic_year={1}", studentCode, HttpContext.Current.Session["Year"]));
            string condition = "", orderClause = "", condition1 = "", condtnstdcode = "",con="";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (studentCode != "YYY" && studentCode != "yyy")
            {
                condtnstdcode = " and Student_Code='" + studentCode + "'";
            }
            if (Division != "" && Division.ToLower() != "select" && Division.ToLower() != "Select")
            {
                con = " and a.division='"+Division.Trim()+"'";
            }
            if (Class != "" && Class.ToLower() != "select" && Class.ToLower() != "Select")
            {
                con = " and a.class_name='" + Class.Trim() + "'";
            }
            if (batchcode != "" && batchcode != "YYY" && batchcode != "YYY")
            {
                condition1 = "  rtrim(ltrim(lower(batch_code)))='" + batchcode.ToLower().Trim() + "'";
            }
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')=0";
                // orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.AttendenceDate,101),'" + enddate + "')>=0";

                //orderClause = " order by a.created_on asc";
            }
            DataTable dtadmission = operation.GetTable4Command(
                     string.Format(@"select distinct isnull(a.Roll_Number,0) Roll_Number,
convert(varchar,Student_Code) as code,
Name +' '+
Father_Name+' '+ Surname as 'Name',
upper('{4}') batchcode,
b.GR_Number
from tblstudentAttendencedetails a,tblstudentmaster b where  a.studentcode = b.student_code and a.batch_code in(select distinct batchcode from tblbatchmaster where  acadmic_year={0} and {1}  ) and a.acadmic_year={0} {5} {2} {3} {6}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition, orderClause, batchcode, condtnstdcode, con));
            if (dtadmission.Rows.Count > 0)
            {
                // createhtml(dtadmission);
                // operation.createhtml(dtadmission, "AttendenceRegister", "Attendence Register");
                //HttpContext.Current.Session["dtGetStudent"] = dtadmission;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.StudentCode = Convert.ToString(row["code"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string addTOSession(string data)
    {
        string returnStr = "a";
        try
        {
            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }

    [WebMethod]
    public static string addTOSessionMobile(string data)
    {
        string returnStr = "a";
        try
        {
            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }
}
