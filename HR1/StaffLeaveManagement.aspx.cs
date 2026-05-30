using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class HR_StaffLeaveManagement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static IList<BusinessEntities> GetData(string Radioval)
    {
        //ISActive 0==Granted 1==Applied && 2==Canceled

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectStatement = "", AdjustmentName="";
        

        OperationClass operation = new OperationClass();

//        if (Radioval == "1")
//        {    
//            selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
//case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
//where a.StaffID=b.id and a.IsActive='1' and Department='{0}' ", HttpContext.Current.Session["GroupName"]);
        
//        }
//        else if (Radioval == "2")
//        {
//            selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
//case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
//where a.StaffID=b.id and IsActive!='1' and Department='{0}' ", HttpContext.Current.Session["GroupName"]);
//        }

//        if (HttpContext.Current.Session["GroupName"].ToString() == "Principal")
//        {
//            if (Radioval == "1")
//            {
//                selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
//case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
//where a.StaffID=b.id and a.IsActive='1' and StaffType='TEACHING' ");

//            }
//            else if (Radioval == "2")
//            {
//                selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
//case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
//where a.StaffID=b.id and IsActive!='1' and StaffType='TEACHING' ");
//            }
//        }
//        else
//        {
//            if (Radioval == "1")
//            {
//                selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
//case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
//where a.StaffID=b.id and a.IsActive='1' and StaffType='NON-TEACHING' ");

//            }
//            else if (Radioval == "2")
//            {
//                selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
//case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
//where a.StaffID=b.id and IsActive!='1' and StaffType='NON-TEACHING' ");
//            }
//        }


        string Condition = "";
        string StaffType = string.Format(@"Select StaffType from tblUserDetail where userid={0} ", HttpContext.Current.Session["UserID"]);
        StaffType = operation.ExecuteScalar4Command(StaffType);

        Condition += "and StaffType='"+StaffType+"'";

        string Department = string.Format(@" Select GroupName from tblWorkGroupMaster a,tblUserDetail b where a.groupId=b.groupID and b.userid={0} ", HttpContext.Current.Session["UserID"]);
        Department = operation.ExecuteScalar4Command(Department);
        Condition += "and Department='" + Department + "'";

        Condition += "and a.ID not in (Select distinct LeaveReqID from tbl_HRCancelRequest)";


//        if (Radioval == "0")
//        {
//            selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
//case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
//where a.StaffID=b.id and a.IsActive='1' and HodApprovoed=1 and PrincipalApprovoed=1 {0}",Condition);

//        }
//        else if (Radioval == "1")
//        {
//            selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
//case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
//where a.StaffID=b.id and a.IsActive='3' and HodApprovoed=0 and PrincipalApprovoed=1 {0}",Condition);

//        }
//        else if (Radioval == "2")
//        {
//            selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
//case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
//where a.StaffID=b.id and IsActive='2' {0} ",Condition);
//        }
//        else if (Radioval == "3")
//        {
//            selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
//case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
//where a.StaffID=b.id {0}' ",Condition);
//        }


        if (Radioval == "1")
        {
            selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -' end as TextAdjustmentStatus
from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
where a.StaffID=b.id and a.IsActive='1' and HodApprovoed=1 and PrincipalApprovoed=1 {0}", Condition);

        }
        else if (Radioval == "2")
        {
            selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name,Post,
case when IsActive=0 then 'Granted' when IsActive=1 then 'Applied' when IsActive=2 then 'Canceled' when IsActive=3 then 'Approved By HOD' end as ActiveStatus,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' 
when AdjustmentStatus=3 then '- -' end as TextAdjustmentStatus
from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
where a.StaffID=b.id and a.IsActive!='1' {0}", Condition);

        }
       

        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();

                AdjustmentName = operation.ExecuteScalar4Command(string.Format(@"Select Name AdjustName from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b 
where a.AdjustmentID=b.id and b.ID='{0}' ", row["AdjustmentID"]));
                if (AdjustmentName == "")
                {
                    AdjustmentName = "- -";
                }

                business.StudentCode = Convert.ToString(row["StaffID"]);
                business.Name = Convert.ToString(row["Name"]);
                business.CreatedDate = Convert.ToString(row["AppliedDate"]);
                business.Date = Convert.ToString(row["LeaveFrom"]);
                business.Datenew = Convert.ToString(row["LeaveTill"]);
                business.MotherName = Convert.ToString(row["LeaveType"]);
                business.FatherName = Convert.ToString(row["ActiveStatus"]);
                business.Applicant = Convert.ToString(row["ID"]);

                business.FatherMail = AdjustmentName;
                business.MotherMail = Convert.ToString(row["TextAdjustmentStatus"]);

                ilist.Add(business);
            }
        }

        return ilist;
    }



    [WebMethod]
    public static string getAppliedData(string Type,string ID)
    {
        string strResult = "";
        string selectStatement = "";

        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        try
        {
            selectStatement = string.Format(@"Select StaffID,Days,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ID);
            dt = operation.GetTable4Command(selectStatement);


            string selectLeaveDetails = string.Format(@"Select EL,CL,ML,SL,DL,OL,TotalLeave,BalEL,BalCL,BalML,BalSL,BalDL,BalOL,BalTotalLeave,
Name,LeaveType,LeaveFrom,LeaveTill,Message,b.id as RequestID,b.StaffID as StaffID from tbl_HRInterviewMaster a,tbl_HRAppliedLeave b,tbl_HRLeave c 
where c.StaffID=b.StaffID and b.StaffID=a.id and b.ID='{0}' and c.StaffID='{1}' ", ID, dt.Rows[0]["StaffID"]);

            DataTable dtmain = operation.GetTable4Command(selectLeaveDetails);

            strResult = operation.ConvertDataTableTojSonString(dtmain);
        }
        catch (Exception acc)
        {
        }
        return strResult;
    }

   
    [WebMethod]
    public static string getAdjusting(string Type, string ID) 
    {
        string strResult = "";
        string selectStatement = "";

        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        try
        {
            selectStatement = string.Format(@"Select AdjustmentID,Days,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ID);
            dt = operation.GetTable4Command(selectStatement);


            string selectLeaveDetails = string.Format(@"Select Name,AdjustmentID,
case when AdjustmentStatus=0 then 'Accepted' when AdjustmentStatus=1 then 'Pending' when AdjustmentStatus=2 then 'Rejected' end as AdjustmentStatus
from tbl_HRInterviewMaster a,tbl_HRAppliedLeave b
where b.AdjustmentID=a.id and b.ID='{0}' and b.AdjustmentID='{1}' ", ID, dt.Rows[0]["AdjustmentID"]);

            DataTable dtmain = operation.GetTable4Command(selectLeaveDetails);

            strResult = operation.ConvertDataTableTojSonString(dtmain);
        }
        catch (Exception acc)
        {
        }
        return strResult;
    }


    [WebMethod]
    public static string UpdateData(string Type, string ApproveFrom, string ApproveTill, string Message, string ReqID, string ApproveDays)
    {
        //ISActive 0==Granted 1==Applied && 2==Canceled && 3==ApprovedByHOdPendingAtPrincipal
        string strResult = "";

        string SelectStatement = "", SelectStatement1 = "";

        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();

        if (Type == "UpdateGrant")
        {
            //ISActive 0==Granted 1==Applied && 2==Canceled && 3==ApprovedByHOdPendingAtPrincipal

            SelectStatement = string.Format(@"Select StaffID,Days,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ReqID);
            dt = operation.GetTable4Command(SelectStatement);

            string LeaveType = "Bal" + dt.Rows[0]["LeaveType"].ToString();

            SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
            DataTable dt1 = operation.GetTable4Command(SelectStatement1);

            int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) - Convert.ToInt32(ApproveDays);
            int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) - Convert.ToInt32(ApproveDays);
            int TotoalGranted = Convert.ToInt32(dt1.Rows[0][3]) + Convert.ToInt32(ApproveDays);
            int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) + Convert.ToInt32(ApproveDays);

            if (BalLeave >= 0)
            {
                //Rights Has been Transferd To Principal

                //string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + " ='{1}',BalTotalLEave='{2}',TotalGranted='{3}',BalTotalGranted='{4}' where StaffID='{0}' select 100 end else begin select -100 end",
                //dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave, TotoalGranted, BalTotoalGranted);
                //strResult = operation.ExecuteScalar4Command(UpdateStatement);

                strResult = "100";
            }
            else
            {
                strResult = "-10";
            }

            if (strResult == "100")
            {
                string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=3,HodApprovoed=0,ModifiedBy='{1}',
ModifiedOn=getDate(),ApprovedBy='{1}',ApprovedFrom='{2}',ApprovedTill='{3}',ApprovedDays='{4}',MessageHOD='{5}',ViewStatus=1 where ID='{0}' Select 100 end else begin select -100 end",
ReqID, HttpContext.Current.Session["UserID"].ToString(), ApproveFrom, ApproveTill, ApproveDays, Message);

                strResult = operation.ExecuteScalar4Command(Update);
            }

        }
        else if (Type == "UpdateRevoke")
        {
            //ISActive 0==Granted 1==Applied && 2==Canceled && 3==ApprovedByHOdPendingAtPrincipal
            try
            {
                SelectStatement = string.Format(@"Select StaffID,isnull(ApprovedDays,0)as ApprovedDays,LeaveType,IsActive from tbl_HRAppliedLeave where ID='{0}'", ReqID);
                dt = operation.GetTable4Command(SelectStatement);

                string LeaveType = "Bal" + dt.Rows[0]["LeaveType"].ToString();
                strResult = "100";
               
                #region Rights Shifted to Principal
                //if (dt.Rows[0]["IsActive"].ToString() == "0")
                //{
                //        SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
                //    DataTable dt1 = operation.GetTable4Command(SelectStatement1);

                //    int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) + Convert.ToInt32(dt.Rows[0][1]);
                //    int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) + Convert.ToInt32(dt.Rows[0][1]);
                //    int TotoalGranted = Convert.ToInt32(dt1.Rows[0][3]) - Convert.ToInt32(dt.Rows[0][1]);
                //    int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) - Convert.ToInt32(dt.Rows[0][1]);

                //    if (TotoalGranted < 0)
                //    {
                //        TotoalGranted = 0;
                //    }
                //    if (BalTotoalGranted < 0)
                //    {
                //        BalTotoalGranted = 0;
                //    }

                //    string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + " ='{1}',BalTotalLEave='{2}',TotalGranted='{3}',BalTotalGranted='{4}' where StaffID='{0}' select 100 end else begin select -100 end",
                //        dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave, TotoalGranted, BalTotoalGranted);

                //    strResult = operation.ExecuteScalar4Command(UpdateStatement);
                //}
                //else
                //{
                //    strResult = "100";
                //}
                #endregion Rights Shifted to Principal
                
                if (strResult == "100")
                {
                    string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=2,HodApprovoed=2,ModifiedBy='{1}',
ModifiedOn=getDate(),ApprovedBy='{1}',MessageHOD='{2}',ViewStatus=1 where ID='{0}' Select 200 end else begin select -200 end",
    ReqID, HttpContext.Current.Session["UserID"].ToString(), Message);

                    strResult = operation.ExecuteScalar4Command(Update);
                }
            }
            catch (Exception acc)
            {
            }
        }
        return strResult;
    }


    #region of old UpdateLeave
//     [WebMethod]
//    public static string UpdateData(string Type, string ApproveFrom, string ApproveTill, string Message, string ReqID, string ApproveDays)
//    {
//        //ISActive 0==Granted 1==Applied && 2==Canceled
//        string strResult = "";

//        string SelectStatement = "", SelectStatement1 = "";

//        DataTable dt = new DataTable();
//        OperationClass operation = new OperationClass();

//        if (Type == "UpdateGrant")
//        {
//            SelectStatement = string.Format(@"Select StaffID,Days,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ReqID);
//            dt = operation.GetTable4Command(SelectStatement);

//            string LeaveType = "Bal"+dt.Rows[0]["LeaveType"].ToString();

//            SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
//            DataTable dt1 = operation.GetTable4Command(SelectStatement1);

//            int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) - Convert.ToInt32(ApproveDays);
//            int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) - Convert.ToInt32(ApproveDays);
//            int TotoalGranted=Convert.ToInt32(dt1.Rows[0][3]) + Convert.ToInt32(ApproveDays);
//            int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) + Convert.ToInt32(ApproveDays);

//            if (BalLeave >= 0)
//            {
//                string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + " ='{1}',BalTotalLEave='{2}',TotalGranted='{3}',BalTotalGranted='{4}' where StaffID='{0}' select 100 end else begin select -100 end",
//                dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave, TotoalGranted, BalTotoalGranted);
//                strResult = operation.ExecuteScalar4Command(UpdateStatement);
//            }
//            else
//            {
//                strResult = "-10";
//            }

//            if (strResult == "100")
//            {
//                string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=0,ModifiedBy='{1}',
//ModifiedOn=getDate(),ApprovedBy='{1}',ApprovedFrom='{2}',ApprovedTill='{3}',ApprovedDays='{4}',MessageHOD='{5}',ViewStatus=1 where ID='{0}' Select 100 end else begin select -100 end",
//ReqID, HttpContext.Current.Session["UserID"].ToString(), ApproveFrom, ApproveTill, ApproveDays, Message);

//                strResult = operation.ExecuteScalar4Command(Update);
//            }

//        }
//        else if (Type == "UpdateRevoke")
//         {
//             //ISActive 0==Granted 1==Applied && 2==Canceled
//             try
//             {
//                 SelectStatement = string.Format(@"Select StaffID,isnull(ApprovedDays,0)as ApprovedDays,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ReqID);
//                 dt = operation.GetTable4Command(SelectStatement);

//                 string LeaveType = "Bal" + dt.Rows[0]["LeaveType"].ToString();

//                 SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
//                 DataTable dt1 = operation.GetTable4Command(SelectStatement1);

//                 int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) + Convert.ToInt32(dt.Rows[0][1]);
//                 int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) + Convert.ToInt32(dt.Rows[0][1]);
//                 int TotoalGranted = Convert.ToInt32(dt1.Rows[0][3]) - Convert.ToInt32(dt.Rows[0][1]);
//                 int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) - Convert.ToInt32(dt.Rows[0][1]);

//                 string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + " ='{1}',BalTotalLEave='{2}',TotalGranted='{3}',BalTotalGranted='{4}' where StaffID='{0}' select 100 end else begin select -100 end",
//                     dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave, TotoalGranted, BalTotoalGranted);

//                 strResult = operation.ExecuteScalar4Command(UpdateStatement);

//                 if (strResult == "100")
//                 {
//                     string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=2,ModifiedBy='{1}',
//ModifiedOn=getDate(),ApprovedBy='{1}',MessageHOD='{2}',ViewStatus=1 where ID='{0}' Select 200 end else begin select -200 end",
//     ReqID, HttpContext.Current.Session["UserID"].ToString(),Message);

//                     strResult = operation.ExecuteScalar4Command(Update);
//                 }
//             }
//             catch (Exception acc)
//             {
//             }
//         }
//        return strResult;
//        }
   #endregion of old update leave


    //[WebMethod]
    //public static string RevokeLeave(string Type, string ReqID)
    //{
    //    string strResult = "";

    //    string SelectStatement = "", SelectStatement1 = "";

    //    DataTable dt = new DataTable();
    //    OperationClass operation = new OperationClass();

    //    try
    //    {
    //        SelectStatement = string.Format(@"Select StaffID,ApprovedDays,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ReqID);
    //        dt = operation.GetTable4Command(SelectStatement);

    //        string LeaveType = "Bal" + dt.Rows[0]["LeaveType"].ToString();

    //        SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave,isnull(TotalGranted,0)as TotalGranted,isnull(BalTotalGranted,0) as BalTotalGranted from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
    //        DataTable dt1 = operation.GetTable4Command(SelectStatement1);

    //        int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) + Convert.ToInt32(dt.Rows[0][1]);
    //        int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) + Convert.ToInt32(dt.Rows[0][1]);
    //        int TotoalGranted = Convert.ToInt32(dt1.Rows[0][3]) - Convert.ToInt32(dt.Rows[0][1]);
    //        int BalTotoalGranted = Convert.ToInt32(dt1.Rows[0][4]) - Convert.ToInt32(dt.Rows[0][1]);

    //        string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + " ='{1}',BalTotalLEave='{2}',TotalGranted='{3}',BalTotalGranted='{4}' where StaffID='{0}' select 100 end else begin select -100 end",
    //            dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave, TotoalGranted, BalTotoalGranted);
            
    //        strResult = operation.ExecuteScalar4Command(UpdateStatement);
    //    }
    //    catch(Exception acc)
    //    {
    //    }
    //    return strResult;
    //}


}