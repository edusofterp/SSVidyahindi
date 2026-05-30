using System;
using System.Collections;
using System.Configuration;
using System.Collections.Generic;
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

public partial class Templates_AccessControlaspx : System.Web.UI.Page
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

    
    [WebMethod]
    public static List<BusinessEntities> GetuserName(string strGroupId)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //DataTable dtuserdetails = operation.GetTable4Command(string.Format(@"select tblUserDetail.userid, tblusermaster.username from tblUserDetail inner join tblusermaster on tbluserdetail.userid = tblusermaster.userid inner join tblWorkGroupMaster on  tblUserDetail.GroupId = tblWorkGroupMaster.GroupId where tbluserdetail.GroupId= {0} and tblusermaster.status = 1", strGroupId));
            //if (dtuserdetails.Rows.Count > 0)
            DataTable dtuserdetails = operation.GetTable4Command(string.Format(@"  select distinct a.userid,a.username, b.firstname  from tblusermaster a,tblUserDetail b, tbl_HRStaffnew c 
  where b.groupid='{0}' and a.status = 1 and a.userid=b.userid and a.username=staffuser and  isnull(iscancelled,0)!=1", strGroupId));
           
            {
                foreach (DataRow rows in dtuserdetails.Rows)
                {
                    BusinessEntities userBE = new BusinessEntities();
                    userBE.UserId = (Int64)rows["UserId"];
                    userBE.UserName = (string)rows["username"].ToString().ToUpper();
                    userBE._Stdand = (string)rows["firstname"].ToString().ToUpper();
                    ilist.Add(userBE);
                }
            }
        }
        catch (Exception)
        {
            return ilist;
        }
        return ilist;
    }
   
    [WebMethod]
    public static List<BusinessEntities> GetMenu(string ParentId)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dtmenudetails = operation.GetTable4Command(string.Format("SELECT Menu_ID,Parent_Menu_ID,Menu_Name,( SELECT COUNT(*) FROM menu_master WHERE Parent_Menu_ID=sc.Menu_ID ) AS     ChildNodeCount FROM   menu_master SC WHERE  Parent_Menu_ID={0} and isnull(Menu_Status,0) != 0 ", ParentId));
            if (dtmenudetails.Rows.Count > 0)
            {
                foreach (DataRow rows in dtmenudetails.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.MenuID = Convert.ToString(rows["Menu_ID"]);
                    bussiness.MenuName = Convert.ToString(rows["Menu_Name"]);
                    bussiness.ParentID = Convert.ToString(rows["Parent_Menu_ID"]);
                    bussiness.ChildCount = Convert.ToInt32(rows["ChildNodeCount"]);
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }
  
    [WebMethod]
    public static List<BusinessEntities> GetMenuChildParent(string ParentId)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {

            DataTable dtparentmenudetails = operation.GetTable4Command(string.Format("SELECT Parent_Menu_ID FROM   menu_master  WHERE  Menu_ID={0} order by Menu_ID", ParentId));
            if (dtparentmenudetails.Rows.Count > 0)
            {
                //Add values to list
                foreach (DataRow rows in dtparentmenudetails.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                   bussiness.MenuID = Convert.ToString(rows["Parent_Menu_ID"]);
                    //add to list
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }
   
    [WebMethod]
    public static string InsertDetails(string MenuID, Int32 GroupID, Int32 UserID)
    {
        string Result = "0";
        OperationClass operation = new OperationClass();
        try
        {
            if (UserID != 0 && UserID != null)
            {
                //Delete existing record for selected user id
                operation.Insert4Command(string.Format(@"delete from Access_Details where UserID={0}", UserID));

                string[] Array = MenuID.Split(',');
                if (Array.Length > 0)
                {
                    foreach (string menu in Array)
                    {
                        string ParentID = operation.ExecuteScalar4Command(string.Format(@"select distinct Parent_Menu_ID from menu_master where menu_id={0}", menu));
                        if (ParentID != "")
                            Result = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from Access_Details where menu_id ={0} and UserID={2}) begin  insert into Access_Details (Menu_ID,Parent_Menu_ID,UserID,GroupID,Created_Date,Created_By) values({0},{1},{2},{3},getdate(),{4}) select 100 end else begin select 50 end ", menu, ParentID, UserID, GroupID, Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                    }
                }
            }
            else//For All Insert record
            {
                DataTable moti = operation.GetTable4Command(string.Format(@"  select distinct a.userid,a.username, b.firstname  from tblusermaster a,tblUserDetail b, tbl_HRStaffnew c 
  where b.groupid='{0}' and a.status = 1 and a.userid=b.userid and a.username=staffuser and  isnull(iscancelled,0)!=1", GroupID));
                foreach (DataRow rows in moti.Rows)
                {
                    UserID = Convert.ToInt32(rows["userid"]);
                    //Delete existing record for selected user id
                    operation.Insert4Command(string.Format(@"delete from Access_Details where UserID={0}", UserID));
                    string[] Array = MenuID.Split(',');
                    if (Array.Length > 0)
                    {
                        foreach (string menu in Array)
                        {
                            string ParentID = operation.ExecuteScalar4Command(string.Format(@"select distinct Parent_Menu_ID from menu_master where menu_id={0}", menu));
                            if (ParentID != "")
                                Result = operation.ExecuteScalar4Command(string.Format(@"if not exists(select * from Access_Details where menu_id ={0} and UserID={2})
begin  insert into Access_Details (Menu_ID,Parent_Menu_ID,UserID,GroupID,Created_Date,Created_By) values({0},{1},{2},{3},getdate(),{4}) select 100 end else begin 
select 50 end ", menu, ParentID, UserID, GroupID, Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                        }
                    }
                }
            }
        }
        catch (Exception)
        {
        }
        return Result;
    }
   
    [WebMethod]
    public static List<BusinessEntities> GetMenuAssign(Int32 UserID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dtmenudetails = operation.GetTable4Command(string.Format("SELECT b.Menu_ID FROM   menu_master a,Access_Details b WHERE a.menu_id = b.menu_id and userid={0} order by a.Menu_ID", UserID));
            if (dtmenudetails.Rows.Count > 0)
            {
                //Add values to list
                foreach (DataRow rows in dtmenudetails.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.MenuID = Convert.ToString(rows["Menu_ID"]);
                    //add to list
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception)
        {

        }
        return ilist;
    }
   
    [WebMethod]
    public static List<BusinessEntities> GetAdminMenu()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dtparentmenudetails = operation.GetTable4Command(string.Format("select  menu_id from menu_master where upper(menu_name)='ADMINISTRATOR' union all select menu_id from menu_master where  menu_name!='CHANGE PASSWORD' and parent_menu_id in (select menu_id from menu_master where upper(menu_name)='ADMINISTRATOR')"));
            if (dtparentmenudetails.Rows.Count > 0)
            {
                //Add values to list
                foreach (DataRow rows in dtparentmenudetails.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                   bussiness.MenuID = Convert.ToString(rows["menu_id"]);
                    //add to list
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetAllMenus()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        DataTable dt = operation.GetTable4Command(@"
        SELECT Menu_ID,
               Parent_Menu_ID,
               Menu_Name,
               (SELECT COUNT(*) FROM menu_master WHERE Parent_Menu_ID = sc.Menu_ID) AS ChildNodeCount
        FROM menu_master sc
        WHERE ISNULL(Menu_Status,0) != 0
        ORDER BY Parent_Menu_ID, Menu_ID");

        foreach (DataRow row in dt.Rows)
        {
            BusinessEntities be = new BusinessEntities();
            be.MenuID = row["Menu_ID"].ToString();
            be.ParentID = row["Parent_Menu_ID"].ToString();
            be.MenuName = row["Menu_Name"].ToString();
            be.ChildCount = Convert.ToInt32(row["ChildNodeCount"]);
            ilist.Add(be);
        }

        return ilist;
    }

}
