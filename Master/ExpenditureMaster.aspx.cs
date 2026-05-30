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
using System.Web.Services;
using System.Collections.Generic;

public partial class Master_ExpenditureMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/Master/CompanyMaster.aspx", false);
            return;
        }
        if (Session["Sname"] == null)
        {
            Response.Redirect("~/Master/OrganisationMaster.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static string InsertupdateExpenditureDetails(List<string> ilist)
    {
        string strResult = "";

        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[2] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblExpenditureMaster where lower(rtrim(ltrim(Expenditure_Name)))=lower(rtrim(ltrim('{0}')))  and Acadamic_Year={2}) begin insert into tblExpenditureMaster 
                        (Expenditure_Name,Is_Cancel_Expenditure,Acadamic_Year,Created_On,Created_By)
                    values(
                    '{0}',{1},{2},GETDATE(),
                    '{3}'
                        ) select 100 end else begin select 150 end ", ilist[0].ToUpper(), ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblExpenditureMaster where Expenditure_Code={3}) 
    begin update tblExpenditureMaster  
    set Expenditure_Name = '{0}' , Is_Cancel_Expenditure={1},Acadamic_Year={2},Modified_On= GETDATE(),
                                    Modified_By= {5}
                                    where Expenditure_Code={3} select 50 end else begin select 150 end ", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3], ilist[2], Convert.ToInt32(HttpContext.Current.Session["UserID"]));

            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingExpenditureDetailsforAddtable()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblExpenditureMaster");
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Expenditure_Code"]);
                    bussiness.Name = Convert.ToString(row["Expenditure_Name"]).ToUpper();
                    bussiness.ISBN = Convert.ToString(row["Is_Cancel_Expenditure"]);
                    // bussiness.CollgCode = Convert.ToString(row["colgcode"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    
    [WebMethod]
    public static List<BusinessEntities> GetExistingExpenditureDetails(int Expenditure_Code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblExpenditureMaster where Expenditure_Code={0}", Expenditure_Code);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Expenditure_Code"]);
                    bussiness.Name = Convert.ToString(row["Expenditure_Name"]).ToUpper();
                    bussiness.ISBN = Convert.ToString(row["Is_Cancel_Expenditure"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
}
