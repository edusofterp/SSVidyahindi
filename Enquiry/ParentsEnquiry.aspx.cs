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

public partial class Enquiry_ParentsEnquiry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}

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
        }

    }


    #region OLD
    //    [WebMethod]
//    public static string NewStaffEntry(string Staff_ID, string DOB, string Approved_By, string Documents, string val, string landline, string Blood,string Age)
//    {
//        string strResult = string.Empty;
//        string qry = "";
//        OperationClass operation = new OperationClass();
//        DateTime DateofBirth = DateTime.Now;
//        DateTime DateofJoin = DateTime.Now;

//        if (val == "-1")
//        {
//            strResult = "-1";
//        }
//        else if (val == "1")
//        {
//            if (DOB == "" || DOB == null)
//            {
//                DOB = "01/01/1999";
//               // DOB = DateTime.Now.ToString("dd/mm/yyyy");
//            }

//            DateofBirth = DateTime.ParseExact(DOB, "dd/MM/yyyy", CultureInfo.InvariantCulture);

//            qry = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_HRStaffnew WHERE  Staff_ID = '{0}')
//BEGIN
//	INSERT INTO tbl_HRStaffnew 
//	(Staff_ID,DOB, Approved_By, Documents,Created_On, Created_By,BloodGroup,LandlineNo,Age,IsActive)
//	  VALUES ('{0}', '{1}', '{2}','{3}', GETDATE(), '{4}','{5}','{6}',{7},1)	
//  select '10'
//end else 
//begin 
//select -1
//end",
//        Staff_ID,
//        DateofBirth,
//        Approved_By.ToUpper(),
//        Documents,
//        Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), Blood, landline,Age);
        
        
        
//        }
//        else if (val == "2")
//        {
//            qry = string.Format(@"IF EXISTS(SELECT Id FROM tbl_HRStaffnew WHERE Staff_ID = '{0}')
//BEGIN
//    UPDATE tbl_HRStaffnew SET DOB='{1}',Approved_By='{2}',Documents='{3}', Modified_On = GETDATE(), Modified_By = '{4}',BloodGroup='{5}',LandlineNo='{6}',Age={7} where Staff_ID = '{0}'
//  select '201'
//end else 
//begin 
//select -1
//end",
//     Staff_ID,
//    DOB,
//     Approved_By.ToUpper(),
//     Documents,
//Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),Blood,landline,Age);

//        }
//        strResult = operation.ExecuteScalar4Command(qry);

//        if (strResult == "10")
//        {
//            //string staffuser = operation.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(Name,1,2)) + +  (SUBSTRING(ContactNo,6,4)) from tbl_hrinterviewmasternew where ID='{0}'", Staff_ID));
//            string staffuser = operation.ExecuteScalar4Command(string.Format(@"select  'OEC'+ +  (SUBSTRING(ContactNo,6,2))+ +(SUBSTRING(Name,1,2)) from tbl_hrinterviewmasternew where ID='{0}'", Staff_ID));
//            string staffpass= operation.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(Name,1,2) + +  CONVERT(VARCHAR, DATEPART(mi,GETDATE()))+ +CONVERT(varchar,DATEPART(S,GETDATE()))++SUBSTRING(Address,1,2)) AS 'PASSWORD' from tbl_hrinterviewmasternew where ID='{0}'", Staff_ID));
//            string insertpass = string.Format(@"update tbl_HRStaffnew set StaffPassword='{0}',StaffUser='{2}' where Staff_ID='{1}' ", staffpass, Staff_ID,staffuser);
//            strResult = operation.ExecuteScalar4Command(insertpass);
//            strResult =staffuser+' '+staffpass;
//        }

//        if (strResult == null)
//        {
//            strResult = "-10";
//        }
//        return strResult;
//    }

    #endregion OLD

    //New Method To Update all At one Time
    [WebMethod]
    public static string NewStaffEntry(List<string> ilist)
    {
        string strResult = string.Empty;
        string staffid = "";
        //string isselected = "";

        string qry = "";
        OperationClass operation = new OperationClass();
        DateTime DateofBirth = DateTime.Now;
        DateTime DateofJoin = DateTime.Now;
        
        //staffid = operation.ExecuteScalar4Command("select Staff_ID from tbl_HRStaffnew where staff_id='" + ilist[0] + "'");

        staffid = ilist[0];

        string classteacher = operation.ExecuteScalar4Command("select class_name from tblclassmaster where AssigneTeacher like '%" + ilist[13] + "%'");

        string designationcode = operation.ExecuteScalar4Command("Select designationcode from tbldesignationmaster where Designation='" + ilist[16] + "'");


        DateTime date = new DateTime();
        if (ilist[12] != "null" && ilist[12] != "" && ilist[12] != "dd/MM/yyyy" && ilist[12] != null)
        {
            date = DateTime.ParseExact(ilist[12], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[12] = date.ToString("MM/dd/yyyy");
        }
        else
        {
            ilist[12] = null;
        }

        if (ilist[29] != "null" && ilist[29] != "" && ilist[29] != "dd/MM/yyyy" && ilist[29] != null)
        {
            date = DateTime.ParseExact(ilist[29], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[29] = date.ToString("MM/dd/yyyy");
        }
        else
        {
            ilist[29] = null;
        }

        //if (ilist[30] != "null" && ilist[30] != "" && ilist[30] != "dd/MM/yyyy" && ilist[30] != null)
        //{
        //    date = DateTime.ParseExact(ilist[30], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        //    ilist[30] = date.ToString("MM/dd/yyyy");
        //}
        //else
        //{
        //    ilist[30] = null;
        //}


        if (ilist[30] != "null" && ilist[30] != "" && ilist[30] != "dd/MM/yyyy" && ilist[30] != null)
        {
            date = DateTime.ParseExact(ilist[30], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[30] = date.ToString("MM/dd/yyyy");
        }
        else
        {
            ilist[30] = null;
        }



        if (ilist[1] != "null" && ilist[1] != "" && ilist[1] != "dd/MM/yyyy" && ilist[1] != null)
        {
            date = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[1] = date.ToString("MM/dd/yyyy");
        }
        else
        {
            ilist[30] = null;
        }

        if (ilist[33] == "" || ilist[33] == "null")
            ilist[31] = "";
        if (ilist[34] == "" || ilist[34] == "null")
            ilist[32] = "";


        
        //DateofBirth = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", CultureInfo.InvariantCulture);
        if (ilist[2] == "-1")
        {
            strResult = "-1";
        }
        else if (ilist[2] == "1")
        {
            if (ilist[1] == "" || ilist[1] == null)
            {
                ilist[1] = "01/01/1999";
                // DOB = DateTime.Now.ToString("dd/mm/yyyy");
            }
            qry = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_HRStaffnew WHERE  Staff_ID = {4})
BEGIN
	INSERT INTO tbl_HRStaffnew 
	(Staff_ID,DOB,Created_On, Created_By,Age,Name,MarritalStatus,Address,station,Department,Designation,AppointmentMode,Application_Date,ContactNo,ContactNo1,ContactNo2,Gender,Email,Reference,Experience,Staff_Type,SSC,
SSCPER,
GRADUATION,
GRADPER,
POSRGRADUATION,
GRADPOSTGRAD,
SPECIALIZATION,
GRADSPEC,
outof,
AppointmentIn,
AppointmentOut,
InTime,
OutTime,
acadmic_year,
AM,
PM,
MachineID,
class,
TotalDutyTime)
	  VALUES ('{0}', '{1}', GETDATE(), '{2}','{3}','{5}',{6},'{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}',{16},'{17}','{18}',{19},'{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{28}',{29},'{30}','{31}','{32}','{33}',{36},'{34}','{35}','{37}','{39}','{40}')	
  select '10'
end else 
begin 
select -1
end",
        ilist[0],
        ilist[1],
        Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),
        ilist[3],
        ilist[0],
            ilist[13],
            ilist[8],
            ilist[4],
            ilist[14],
            ilist[15],
            ilist[16],
            ilist[17],
            ilist[12],
            ilist[9],
            ilist[10],
            ilist[11],
            ilist[7],
            ilist[5],
            ilist[18],
            ilist[6],
            ilist[19],
            ilist[20],
            ilist[21],
            ilist[22],
            ilist[23],
            ilist[24],
            ilist[25],
            ilist[26],
            ilist[27],
            ilist[28],
            ilist[29],
                ilist[30],
                ilist[33],
                ilist[34],
                ilist[31],
                ilist[32], Convert.ToInt32(HttpContext.Current.Session["Year"]),
                ilist[35],
                designationcode,
                classteacher,
                ilist[36]

            );

           
        }
        else if (ilist[2] == "2")
        {
            qry = string.Format(@"IF EXISTS(SELECT Staff_ID FROM tbl_HRStaffnew WHERE Staff_ID = '{0}')
BEGIN
    UPDATE tbl_HRStaffnew SET DOB='{1}',Age='{2}',InTime='{3}',OutTime='{4}',Application_Date='{5}',MarritalStatus='{6}',Address='{7}',
station='{8}',Department='{9}',Designation='{10}',AppointmentMode='{11}',ContactNo='{12}',ContactNo1='{13}',ContactNo2='{14}',Gender='{15}',Email='{16}',
Reference='{17}',Experience='{18}',Staff_Type='{19}',SSC='{20}',SSCPER='{21}',GRADUATION='{22}',GRADPER='{23}',POSRGRADUATION='{24}',GRADPOSTGRAD='{25}',
SPECIALIZATION='{26}',GRADSPEC='{27}',outof={28} , AppointmentIn='{29}', AppointmentOut='{30}', Modified_By={31},Modified_On=GETDATE(),AM='{32}',PM='{33}',MachineID='{34}', class='{36}', TotalDutyTime='{37}'
where Staff_ID = '{0}'  select '201'
end else begin select -1 end",
     ilist[0],
        ilist[1],
        ilist[3],
        ilist[33],
        ilist[34],
        ilist[12],
        ilist[8],
        ilist[4],
        ilist[14],
        ilist[15],
        ilist[16],
        ilist[17],
        ilist[9],
        ilist[10],
        ilist[11],
        ilist[7],
        ilist[5],
        ilist[18],
        ilist[6],
        ilist[19],
        ilist[20],
        ilist[21],
        ilist[22],
        ilist[23],
        ilist[24],
        ilist[25],
        ilist[26],
        ilist[27],
        ilist[28],
        ilist[29],
        ilist[30],
        
 Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()),
 ilist[31],
        ilist[32],
        ilist[35],
        designationcode,
        classteacher,
        ilist[36]
 );

        }

        strResult = operation.ExecuteScalar4Command(qry);

        string UpdateOtherDetails = string.Format(@"Update tbl_hrinterviewmasternew set Address='{0}',Email='{1}',Education='{2}',Experience='{3}',  
Gender='{4}',MarritalStatus='{5}',ContactNo='{6}' where ID = '{7}' ",ilist[8],ilist[9],ilist[10],ilist[11],ilist[12],ilist[13],ilist[15],ilist[0]);

        string ResultOther = operation.ExecuteScalar4Command(UpdateOtherDetails);

        if (strResult == "10")
        {
            //string staffuser = operation.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(Name,1,2)) + +  (SUBSTRING(ContactNo,6,4)) from tbl_hrinterviewmasternew where ID='{0}'", Staff_ID));
            string staffuser = operation.ExecuteScalar4Command(string.Format(@"select  'IRIS'+ +  (SUBSTRING(ContactNo,6,2))+ +(SUBSTRING(Name,1,2)) from tbl_hrinterviewmasternew where ID='{0}'", ilist[0]));
            string staffpass = operation.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(Name,1,2) + +  CONVERT(VARCHAR, DATEPART(mi,GETDATE()))+ +CONVERT(varchar,DATEPART(S,GETDATE()))++SUBSTRING(Address,1,2)) AS 'PASSWORD' from tbl_hrinterviewmasternew where ID='{0}'", ilist[0]));
            string insertpass = string.Format(@"update tbl_HRStaffnew set StaffPassword='{0}',StaffUser='{2}' where Staff_ID='{1}' ", staffpass, ilist[0], staffuser);
            strResult = operation.ExecuteScalar4Command(insertpass);
            strResult = staffuser + ' ' + staffpass;
        }

        string jrclass = operation.ExecuteScalar4Command(string.Format(@"select a.id from tbl_hrinterviewmasternew a, tbl_HRStaffnew b where b.staff_id={0} and a.id=b.staff_id", ilist[0]));

        string isselected = operation.ExecuteScalar4Command(string.Format("update tbl_hrinterviewmasternew set isselected=1 where id={0}", jrclass));
 

        if (strResult == null)
        {
            strResult = "-10";
        }
        return strResult;


    }


    [WebMethod]
    public static string DisplayHRInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"  
        select staff_id, isnull(convert(varchar,application_Date,103),'')application_Date,
        Name,Address,ContactNo,Gender,Email,Reference,Designation,Experience,
        Appointmentmode,MarritalStatus,
        Convert(varchar,AppointmentIn,103)AppointmentIn,
		Convert(varchar,AppointmentOut,103)AppointmentOut, 
		case when appointmentout>getdate() then 'IN-WORKING' 
		 else 'LEFT'
		 end sanket 
        from tbl_HRStaffnew where acadmic_year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;

    }


    [WebMethod]
    public static string EditHR2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select isnull(convert(varchar,DOB,103),'')DOB ,staff_Id, Name, Age, InTime, OutTime, AppointIn,AppointOut,Staff_Type,SSC,SSCPER,
isnull(convert(varchar,Application_Date,103),'')Application_Date,Reference,Experience,GRADUATION,GRADPER,POSRGRADUATION,
 MarritalStatus, Address, station, Department,Designation,AppointmentMode,ContactNo,ContactNo1,ContactNo2,Gender,Email,
 GRADPOSTGRAD,SPECIALIZATION,GRADSPEC,
outof,
isnull(convert(varchar,AppointmentIn,103),'')AppointmentIn
,
isnull(convert(varchar,AppointmentOut,103),'')AppointmentOut
,
Name,AM,PM,MachineID,TotalDutyTime from tbl_HRStaffnew where staff_Id='{0}';", Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string EditHR4(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        //qry = string.Format(@"select isnull(convert(varchar,DOB,103),'')DOB,Approved_By,Documents,Created_On,Created_By,Report_Order,COANo,BloodGroup,Aadhar_No,Pan_No,IN_Time,OUT_Time, isnull(convert(varchar,Joining_Date,103),'')Joining_Date from tbl_HRStaffnew where Staff_Id='{0}';", Id);
        qry = string.Format(@"select isnull(convert(varchar,DOB,103),'')DOB , Name, Age, InTime, OutTime, AppointIn,AppointOut,Staff_Type,SSC,SSCPER,
isnull(convert(varchar,Application_Date,103),'')Application_Date,Reference,Experience,GRADUATION,GRADPER,POSRGRADUATION,
 MarritalStatus, Address, station, Department,Designation,AppointmentMode,ContactNo,ContactNo1,ContactNo2,Gender,Email,
 GRADPOSTGRAD,SPECIALIZATION,GRADSPEC,
outof,
isnull(convert(varchar,AppointmentIn,103),'')AppointmentIn
,
isnull(convert(varchar,AppointmentOut,103),'')AppointmentOut
,
Name,MachineID from tbl_HRStaffnew where Id='{0}';", Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static List<string> EditStaff(string Name)
    
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience,
convert(varchar,A.DOB,103) DOB,a.Age,a.station,a.department,a.appointmentmode,a.Reference,a.SSCPER,
a.GRADUATION,
a.GRADPER,
a.POSRGRADUATION,
a.GRADPOSTGRAD,
a.SPECIALIZATION,
a.GRADSPEC,
a.outof,a.StaffType,a.Post,a.ContactNo1,a.ContactNo2,a.SSC
FROM tbl_hrinterviewmasternew a
where id like '{0}%'", Name);
                dt = op.GetTable4Command(sql);

                foreach (DataRow row in dt.Rows)
                {

                    if (row["Gender"].ToString() == "1")
                    {
                        // Male 
                        FullName = "MR. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                        + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Experience"].ToString() + " | " + row["DOB"].ToString() + " | " + row["Age"].ToString() + " | " + row["station"].ToString() + " | " + row["Department"].ToString() + " | " + row["Appointmentmode"].ToString() + " | " + row["Reference"].ToString()
                        + " | " + row["SSCPER"].ToString() + " | " + row["GRADUATION"].ToString() + " | " + row["GRADPER"].ToString() + " | " + row["POSRGRADUATION"].ToString() + " | " + row["GRADPOSTGRAD"].ToString() + " | " + row["SPECIALIZATION"].ToString() + " | " + row["GRADSPEC"].ToString() + " | " + row["outof"].ToString() + " | " + row["StaffType"].ToString() + " | " + row["Post"].ToString() + " | " + row["ContactNo1"].ToString() + " | " + row["ContactNo2"].ToString() + " | " + row["SSC"].ToString());
                    }
                    else
                    {
                        // Female
                        if (row["MarritalStatus"].ToString() == "1")
                        {
                            // Married
                            FullName = "MRS. " + row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                        + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Experience"].ToString() + " | " + row["DOB"].ToString() + " | " + row["Age"].ToString() + " | " + row["station"].ToString() + " | " + row["Department"].ToString() + " | " + row["Appointmentmode"].ToString() + " | " + row["Reference"].ToString()
                        + " | " + row["SSCPER"].ToString() + " | " + row["GRADUATION"].ToString() + " | " + row["GRADPER"].ToString() + " | " + row["POSRGRADUATION"].ToString() + " | " + row["GRADPOSTGRAD"].ToString() + " | " + row["SPECIALIZATION"].ToString() + " | " + row["GRADSPEC"].ToString() + " | " + row["outof"].ToString() + " | " + row["stafftype"].ToString() + " | " + row["Post"].ToString() + " | " + row["ContactNo1"].ToString() + " | " + row["ContactNo2"].ToString() + " | " + row["SSC"].ToString());
                        }
                        else
                        {
                            // Unmarried
                            FullName = "MISS. " + row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                        + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Experience"].ToString() + " | " + row["DOB"].ToString() + " | " + row["Age"].ToString() + " | " + row["station"].ToString() + " | " + row["Department"].ToString() + " | " + row["Appointmentmode"].ToString() + " | " + row["Reference"].ToString()
                        + " | " + row["SSCPER"].ToString() + " | " + row["GRADUATION"].ToString() + " | " + row["GRADPER"].ToString() + " | " + row["POSRGRADUATION"].ToString() + " | " + row["GRADPOSTGRAD"].ToString() + " | " + row["SPECIALIZATION"].ToString() + " | " + row["GRADSPEC"].ToString() + " | " + row["outof"].ToString() + " | " + row["stafftype"].ToString() + " | " + row["Post"].ToString() + " | " + row["ContactNo1"].ToString() + " | " + row["ContactNo2"].ToString() + " | " + row["SSC"].ToString());
                        }
                    }

                }
            }

        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT distinct  Department FROM tbl_departmentmaster ORDER BY Department;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string DeleteHR2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"delete from tbl_HRStaffnew where staff_id='{0}';", Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string Getduration(string starttime, string endtime, string startformat, string endformat)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();

        string tspan = "";
        TimeSpan ts1 = TimeSpan.Parse(starttime);
        TimeSpan ts2 = TimeSpan.Parse(endtime);

        if (startformat.ToString().ToUpper() == "AM" && endformat.ToString().ToUpper() == "PM")
        {
        
            TimeSpan addnewtime = TimeSpan.Parse("12:00");
            ts2 = ts2 + addnewtime;

        }

        tspan = (ts2 - ts1).ToString();

        strResult = tspan;

        return strResult;
    }


}