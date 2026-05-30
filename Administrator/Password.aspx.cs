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
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Mail;

public partial class Home_Password : System.Web.UI.Page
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



    //public static Int32 Loginup(string Username, string oldpassword, string newpassword)
    //{
    //    Encryption encryption = new Encryption();
    //    OperationClass opration = new OperationClass();
    //    Int32 Returnvalue = 0;
    //    Int32 Returnvalue2 = 0;

    //    try
    //    {
    //        string MysaltValue, MyEncryptPassword, NewEncryptPassword,
    //            ChangeEnPassword, NewSaltValue = "";

    //        //   DataTable dtsaltvalue = opration.GetTable4Command(
    //        //           string.Format(@"SELECT Username,[Password],Saltvalue  FROM   tblUserMaster
    //        //WHERE  Username = '{0}' AND   status =1", Username));
    //        DataTable dtsaltvalue = opration.GetTable4Command(
    //                string.Format(@"SELECT Username,[Password],Saltvalue  FROM   tblUserMaster
    //     WHERE  Username = (select ContactNo from tblUserDetail where FirstName='{0}') AND   status =1", Username));
    //        if (dtsaltvalue.Rows.Count > 0)
    //        {
    //            MysaltValue = dtsaltvalue.Rows[0]["Saltvalue"].ToString();
    //            MyEncryptPassword = dtsaltvalue.Rows[0]["Password"].ToString();
    //            NewEncryptPassword = encryption.CreatePasswordHash(oldpassword, MysaltValue);
    //            NewSaltValue = encryption.CreateSalt(5);
    //            ChangeEnPassword = encryption.CreatePasswordHash(newpassword, NewSaltValue);


    //            if (MyEncryptPassword == NewEncryptPassword)
    //            {
    //                Returnvalue = Convert.ToInt32(opration.ExecuteScalar4Command(

    //                string.Format(@"IF EXISTS( SELECT Username,[password] FROM tblUserMaster
    //                                  WHERE Username= (select ContactNo from tblUserDetail where FirstName='{3}') AND [password]= '{2}' )
    //                                BEGIN
    //                                 UPDATE  tblUserMaster 
    //                                 SET 	[password] = '{0}' ,SaltValue = '{1}',LoginStatus =1 , AndroidPassword='{4}',
    //                                    Modified_On=getdate(),Modified_By='{5}'
    //                                 WHERE   Username = (select ContactNo from tblUserDetail where FirstName='{3}')

    //                                 SELECT 100
    //                                END 
    //                                ELSE
    //                                BEGIN
    //                                      SELECT 50  
    //                                END            
    //                                ", ChangeEnPassword, NewSaltValue, MyEncryptPassword, Username, newpassword, Convert.ToInt32(HttpContext.Current.Session["UserID"]))));


    //                Returnvalue2 = Convert.ToInt32(opration.ExecuteScalar4Command(

    //                string.Format(@"IF EXISTS( SELECT Staff_ID FROM tbl_HRStaffNew WHERE name= '{3}' and acadmic_year={6})
    //                                BEGIN UPDATE  tbl_HRStaffNew SET StaffPassword='{4}',
    //                                    Modified_On=getdate(),Modified_By='{5}' WHERE   name = '{3}'

    //                                 SELECT 100
    //                                END 
    //                                ELSE
    //                                BEGIN
    //                                      SELECT 50  
    //                                END            
    //                                ", ChangeEnPassword, NewSaltValue, MyEncryptPassword, Username, newpassword, Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]))));

    //            }
    //            else
    //            {
    //                Returnvalue = -2;
    //                Returnvalue2 = -2;
    //            }
    //        }
    //        else
    //        {
    //            Returnvalue = -1;
    //            Returnvalue2 = -1;
    //        }

    //    }
    //    catch (Exception)
    //    {
    //        Returnvalue = -3;
    //        Returnvalue2 = -3;
    //    }
    //    return Returnvalue;

    //}
    [WebMethod(EnableSession = true)]
    //public static string UpdatePassword(string userId, string newPassword)
    //{
    //    Encryption encryption = new Encryption();
    //    OperationClass opration = new OperationClass();

    //    try
    //    {
    //        string newSaltValue = encryption.CreateSalt(5);
    //        string changeEnPassword = encryption.CreatePasswordHash(newPassword, newSaltValue);

    //        // ✅ Update tblUserMaster by UserID (ContactNo)
    //        int ret1 = Convert.ToInt32(opration.ExecuteScalar4Command(string.Format(@"
    //        IF EXISTS(SELECT Username FROM tblUserMaster WHERE Username='{2}' AND status=1)
    //        BEGIN
    //            UPDATE tblUserMaster 
    //            SET [Password]='{0}', SaltValue='{1}', LoginStatus=1, AndroidPassword='{3}',
    //                Modified_On=GETDATE(), Modified_By='{4}'
    //            WHERE Username='{2}'
    //            SELECT 100
    //        END
    //        ELSE SELECT 50
    //    ", changeEnPassword, newSaltValue, userId, newPassword, Convert.ToInt32(HttpContext.Current.Session["UserID"]))));

    //        // ✅ Update tbl_HRStaffNew by UserID (ContactNo)
    //        int ret2 = Convert.ToInt32(opration.ExecuteScalar4Command(string.Format(@"
    //        IF EXISTS(SELECT Staff_ID FROM tbl_HRStaffNew WHERE StaffUser='{2}')
    //        BEGIN
    //            UPDATE tbl_HRStaffNew 
    //            SET StaffPassword='{0}', Modified_On=GETDATE(), Modified_By='{1}'
    //            WHERE StaffUser='{2}'
    //            SELECT 100
    //        END
    //        ELSE SELECT 50
    //    ", newPassword, Convert.ToInt32(HttpContext.Current.Session["UserID"]), userId, Convert.ToInt32(HttpContext.Current.Session["Year"]))));

    //        if (ret1 == 100 && ret2 == 100)
    //            return "OK";
    //        else
    //            return "FAIL";
    //    }
    //    catch (Exception ex)
    //    {
    //        return "ERROR: " + ex.Message;
    //    }
    //}
    public static string UpdatePassword(string userId, string newPassword)
    {
        Encryption encryption = new Encryption();
        OperationClass opration = new OperationClass();

        try
        {
            string mysaltValue, myEncryptPassword, changeEnPassword, newSaltValue;

            // ✅ Get user record (username, password, salt)
            DataTable dtsaltvalue = opration.GetTable4Command(
                string.Format(@"SELECT Username, [Password], SaltValue  
                            FROM tblUserMaster
                            WHERE Username = '{0}' AND status = 1", userId));

            if (dtsaltvalue.Rows.Count > 0)
            {
                mysaltValue = dtsaltvalue.Rows[0]["SaltValue"].ToString();
                myEncryptPassword = dtsaltvalue.Rows[0]["Password"].ToString();

                // ✅ Check if NEW password is same as old (disallow reuse)
                string newPwdHashCheck = encryption.CreatePasswordHash(newPassword, mysaltValue);
                if (myEncryptPassword == newPwdHashCheck)
                {
                    return "NEW_PASSWORD_SAME_AS_OLD"; // ❌ Don't allow same password
                }

                // ✅ Generate new salt & hash for new password
                newSaltValue = encryption.CreateSalt(5);
                changeEnPassword = encryption.CreatePasswordHash(newPassword, newSaltValue);

                // ✅ Update tblUserMaster
                int ret1 = Convert.ToInt32(opration.ExecuteScalar4Command(string.Format(@"
                IF EXISTS(SELECT Username FROM tblUserMaster WHERE Username='{2}')
                BEGIN
                    UPDATE tblUserMaster 
                    SET [Password]='{0}', SaltValue='{1}', LoginStatus=1, AndroidPassword='{3}',
                        Modified_On=GETDATE(), Modified_By='{4}'
                    WHERE Username='{2}'
                    SELECT 100
                END
                ELSE SELECT 50
            ", changeEnPassword, newSaltValue, userId, newPassword,
                   Convert.ToInt32(HttpContext.Current.Session["UserID"]))));

                // ✅ Update tbl_HRStaffNew
                int ret2 = Convert.ToInt32(opration.ExecuteScalar4Command(string.Format(@"
                IF EXISTS(SELECT Staff_ID FROM tbl_HRStaffNew WHERE StaffUser='{2}' AND acadmic_year={3})
                BEGIN
                    UPDATE tbl_HRStaffNew 
                    SET StaffPassword='{0}', Modified_On=GETDATE(), Modified_By='{1}'
                    WHERE StaffUser='{2}'
                    SELECT 100
                END
                ELSE SELECT 50
            ", newPassword, Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                   userId, Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                if (ret1 == 100 && ret2 == 100)
                    return "OK";
                else
                    return "FAIL";
            }
            else
            {
                return "USER_NOT_FOUND"; // ❌ no user found
            }
        }
        catch (Exception ex)
        {
            return "ERROR: " + ex.Message;
        }
    }



    [WebMethod]
    public static List<string> GetStaffName(string Name)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience,a.Post
FROM tbl_HRInterviewMasternew a,tbl_HRSTaffnew b where a.Name like '%{0}%' and a.ID=b.Staff_ID  ", Name);
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                    FullName =// "MR. " +
                              row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "1")
                    {
                        // Married
                        FullName =// "MRS. " +
                                  row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                           + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                    }
                    else
                    {
                        // Unmarried
                        FullName = //"MISS. " +
                                   row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                     + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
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

        string qry = string.Format(@"SELECT distinct Post FROM tbl_HRInterviewMasternew ORDER BY Post;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
    [WebMethod]
    public static IList<BusinessEntities> getStaffData(string ID, string Post, string Department)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string condition = "";
        if (ID != "")
        {
            condition += "and a.ID='" + ID + "'";
        }
        if (Post.ToUpper() != "YYY")
        {
            condition += "and a.Post='" + Post + "'";
        }
        if (Department.ToUpper() != "YYY")
        {
            condition += "and a.Department='" + Department + "'";
        }

        //        string selectStatement = string.Format(@"Select distinct a.ID,a.Name,a.Post,b.StaffUser,b.StaffPassword,a.ContactNo,isnull(a.email,'contact.edusofterp@gmail.com')email 
        //from tbl_HRInterviewMasternew a,tbl_HRStaffnew b
        //where a.ID=b.Staff_ID and isnull(b.iscancelled,0)!=1  {0}  and acadmic_year={1}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        string selectStatement = string.Format(@"
   Select distinct a.ID,a.Name,a.Post,b.StaffUser,b.StaffPassword,a.ContactNo,
   isnull(a.email,'contact.edusofterp@gmail.com') email
   from tbl_HRInterviewMasternew a, tbl_HRStaffnew b
   where a.ID=b.Staff_ID and isnull(b.iscancelled,0)!=1 {0}  
   and acadmic_year='{1}'", condition, HttpContext.Current.Session["Year"]);


        DataTable dt = operation.GetTable4Command(selectStatement);
        HttpContext.Current.Session["Staffpassword"] = dt;

        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.Applicant = Convert.ToString(dt.Rows[i]["ID"]);
                business.Name = Convert.ToString(dt.Rows[i]["Name"]);
                business.GroupName = Convert.ToString(dt.Rows[i]["Post"]);
                business.UserName = Convert.ToString(dt.Rows[i]["StaffUser"]);
                business.Password = Convert.ToString(dt.Rows[i]["StaffPassword"]);
                business.ContactNo = Convert.ToString(dt.Rows[i]["ContactNo"]);
                business.Email = Convert.ToString(Convert.ToString(dt.Rows[i]["email"] == DBNull.Value ? "contact.edusofterp@gmail.com" : dt.Rows[i]["email"]));
                ilist.Add(business);
            }
        }

        return ilist;
    }

    [WebMethod]
    public static string GetDepartment()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT DISTINCT Department FROM tbl_departmentmaster;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
}
