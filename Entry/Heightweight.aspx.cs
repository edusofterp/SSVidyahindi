using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;

public partial class Entry_Heightweight : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookie = Request.Cookies["myCookie"];

        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string UName = myCookie["UName"].ToString();
            string AC = myCookie["AC"].ToString();

            string UI = myCookie["UI"].ToString();
            string Name = myCookie["Name"].ToString();
            string GroupID = myCookie["GroupID"].ToString();
            string GroupName = myCookie["GroupName"].ToString();
            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();
            string Access = myCookie["Access"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
            HttpContext.Current.Session["Access"] = Access;
        }

    }

    [WebMethod]
    public static List<BusinessEntities> getstudent(string batch, string standard, string division, string studentcode, string isupdate)
    // public static List<BusinessEntities> getstudent()
    {
        OperationClass operation = new OperationClass();
        string insertstate = "";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = "";
        try
        {

            if (batch != "Select" && batch != "" && batch != "YYY")
            {
                condition += "and b.batch_Code='" + batch + "'";
            }
            if (standard != "Select" && standard != "")
            {
                condition += "and b.class_name='" + standard + "'";
            }
            if (division != "Select" && division != "")
            {
                condition += "and b.division='" + division + "'";
            }
            //  if (studentcode != "" && studentcode != "YYY")
            //  {
            //     condition += "a.studentcode='" + studentcode + "'";
            // }
            if (studentcode != "" && studentcode != "YYY")
            {
                condition += "and a.student_code='" + studentcode + "'";
            }

            if (isupdate == "1")
            {
                //Standard
                //                insertstate = string.Format(@"select Batch_code,a.Roll_Number,student_Code, (a.name + ' ' + a.SurName)name,
                //(Class_name + '/' + Division) as 'Std/div' ,a.weight,a.height
                //      from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} and height = '0' {1} and convert(varchar,a.Student_Code)=b.Applicant_type order by a.Roll_Number", HttpContext.Current.Session["year"], condition); }

                insertstate = string.Format(@"select Batch_code,b.Roll_Number,student_Code, (a.name + ' ' + a.SurName)name,
(Class_name + '/' + Division) as 'Std/div' ,a.weight,a.height
      from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} and height= ' ' {1} and convert(varchar,a.Student_Code)=b.Applicant_type order by b.Roll_Number", HttpContext.Current.Session["year"], condition);
            }




            else
            {

                //Standard,
                //                insertstate = string.Format(@"select Batch_code,a.Roll_Number,student_Code, (a.name + ' ' + a.SurName)name,
                //(Class_name + '/' + Division) as 'Std/div' ,a.weight,a.height
                //from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0}{1} and a.Height !='NULL' and Height !=''  and a.Weight !='NULL' and Weight !=''and  convert(varchar,a.Student_Code)=b.Applicant_type order by a.Roll_Number  ", HttpContext.Current.Session["year"], condition);
                insertstate = string.Format(@"select distinct student_Code, (a.name + ' ' + a.SurName)name,Batch_code,b.Roll_Number,
(Class_name + '/' + Division) as 'Std/div' ,a.weight,a.height
      from tblstudentmaster a,tbladmissionfeemaster b 
      where b.Acadmic_Year=2 
      and height = '' and b.batch_Code='PRIMARY'and b.class_name='VI'and b.division='A' 
      and convert(varchar,a.Student_Code)=b.Applicant_type   order by b.Roll_Number", HttpContext.Current.Session["year"], condition);


            }
            DataTable datamission = operation.GetTable4Command(insertstate);
            if (datamission.Rows.Count > 0)
            {
                foreach (DataRow dt in datamission.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.StudentCode = Convert.ToString(dt["student_Code"]);
                    business.Name = Convert.ToString(dt["Name"]);
                    business.GRNumber = Convert.ToString(dt["Std/div"]);

                    // business.Status = Convert.ToString(dt["Batch_code"]);
                     business.RollNumber = Convert.ToInt32(dt["Roll_Number"]);


                    business.Date = ((Convert.ToString(dt["Height"])) == "NULL" ? "" : (Convert.ToString(dt["Height"])));
                    business.institute = ((Convert.ToString(dt["weight"])) == "NULL" ? "" : (Convert.ToString(dt["weight"])));
                    //  business.Date = ((Convert.ToString(dt["weight"])) == "NULL" ? "" : (Convert.ToString(dt["weight"])));



                    ilist.Add(business);
                }

            }

        }
        catch (Exception)
        {

        }
        return ilist;
    }



//    [WebMethod]
//    public static List<string> insertupdate(List<string> ilist)
//   {
//string strResult="";

//     OperationClass operationclass=new OperationClass();
//  return ilist;
//}
//}

 [WebMethod]
    public static List<string> insertupdate(List<string> ilist)
    {

        string strResult = "";
        //string date = Convert.ToString(ilist[3]);
        DateTime datestart = new DateTime();

        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
           

            string updaterecords = string.Format(@" begin update tblstudentmaster set Height='{0}',Weight='{1}' where student_Code={2}   select 1 end ", ilist[1], ilist[0], ilist[2]);
            strResult = operationclass.ExecuteScalar4Command(updaterecords);
        }
        catch (Exception)
        {
        }
        return ilist;
    }

 [WebMethod]
 public static List<BusinessEntities> GetBatchcodemaster()
 {
     List<BusinessEntities> ilist = new List<BusinessEntities>();
     OperationClass operation = new OperationClass();
     try
     {
         //  string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

         // string sql = string.Format("select distinct batchcode,BatchId from tblbatchcodemaster where acadmic_year={0} order by BatchId asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

         string sql = string.Format(@"select  BatchCode, batchId from tblbatchcodemaster where acadmic_year={0}
order by  case
when BatchCode= 'PRE-PRIMARY' THEN 1
WHEN BatchCode= 'PRIMARY' THEN 2
WHEN BatchCode= 'SECONDARY' THEN 3
WHEN BatchCode= 'JR.COLLEGE' THEN 4
END ",
                Convert.ToInt32(HttpContext.Current.Session["Year"]));

         DataTable dtstandard = operation.GetTable4Command(sql);
         for (int i = 0; i < dtstandard.Rows.Count; i++)
         {
             BusinessEntities business = new BusinessEntities();

             business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
             ilist.Add(business);
         }
     }
     catch (Exception ex)
     {
     }
     return ilist;
 }

}
