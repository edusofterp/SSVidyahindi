using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
public partial class Account_CompanyExpensence : System.Web.UI.Page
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
    public static string insertcompanyexpense(List<string> ilist)
    {
        string query = "", result = "";
        OperationClass operation = new OperationClass();
        try
        {
            if (ilist[11] == "1")
            {
                query = operation.ExecuteScalar4Command(string.Format(@"if not exists (select CompanyID from tblcompanyexpense where CompanyID={12}) 
 begin 
insert into tblcompanyexpense(CompanyName,CompanyAddress,CustomerNo,CustomerEmailId,Servicetaxno,JobofCompany,OwnerName,OwnerAddress,OwnerNo,OwnerEmailId,IsCancelComapany,Created_On,Created_By,Acadmic_Year)
values('{0}','{1}',{2},'{3}','{4}','{5}','{6}','{7}',{8},'{9}','{10}',getdate(),'{11}',{12}) select 100 end else begin select 150 end", ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[12], Convert.ToInt32(HttpContext.Current.Session["UserId"]), ilist[0], Convert.ToInt32(HttpContext.Current.Session["Year"])));
            }
            else
            {
                query = operation.ExecuteScalar4Command(string.Format(@"if exists (select CompanyID from tblcompanyexpense where CompanyID={12}) 
begin
update tblcompanyexpense set CompanyName='{0}',CompanyAddress='{1}',CustomerNo={2},CustomerEmailId='{3}',Servicetaxno='{4}',JobofCompany='{5}',OwnerName='{6}',OwnerAddress='{7}',OwnerNo={8},OwnerEmailId='{9}',IsCancelComapany={10},Modified_On=getdate(),Modified_By={11}
where CompanyID={12} select 50 end else begin select 200 end", ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[12], Convert.ToInt32(HttpContext.Current.Session["UserId"]),ilist[0]));
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return query;
    }
    [WebMethod]
    public static string getcode()
    {
        string query = "", newresult = ""; int result = 0;
        OperationClass operation = new OperationClass();
        try
        {
            query = operation.ExecuteScalar4Command(string.Format(@"select isnull(max(CompanyID),0) as CompanyID from tblcompanyexpense"));
            if (query == "0")
            {
                //result = Convert.ToInt32(query);
                result++;
                newresult = Convert.ToString(result);
            }
            else
            {
                result = Convert.ToInt32(query);
                result++;
                newresult = Convert.ToString(result);
            }
        }
        catch (Exception ex)
        {

        }
        return newresult;
    }
    [WebMethod]
    public static List<BusinessEntities> existingcompanydeatils()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string query = "";
        DataTable dt = new DataTable();
        try
        {
            dt = operation.GetTable4Command(string.Format(@"select CompanyID,CompanyName,CompanyAddress,OwnerName,IsCancelComapany from tblcompanyexpense"));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(dr["CompanyID"]);
                    buss.Name = Convert.ToString(dr["CompanyName"]);
                    buss.Address = Convert.ToString(dr["CompanyAddress"]);
                    buss.Name1 = Convert.ToString(dr["OwnerName"]);
                    if (Convert.ToInt32(dr["IsCancelComapany"]) == 1)
                    {
                        query = "De-Active";
                    }
                    else
                    {
                        query = "Active";
                    }
                    buss.Status = Convert.ToString(query);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> updatedetails(int Companycode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        try
        {
            dt = operation.GetTable4Command(string.Format(@"select * from tblcompanyexpense where CompanyID={0}", Companycode));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(dr["CompanyID"]);
                    buss.Name = Convert.ToString(dr["CompanyName"]);
                    buss.Address = Convert.ToString(dr["CompanyAddress"]);
                    buss.ContactNo = Convert.ToString(dr["CustomerNo"]);
                    buss.Email = Convert.ToString(dr["CustomerEmailId"]);
                    buss.ServiceTax = Convert.ToString(dr["Servicetaxno"]);
                    buss.Destination = Convert.ToString(dr["JobofCompany"]);
                    buss.Name1 = Convert.ToString(dr["OwnerName"]);
                    buss.ColAddress = Convert.ToString(dr["OwnerAddress"]);
                    buss.FatherMobile = Convert.ToString(dr["OwnerNo"]);
                    buss.ColEmail = Convert.ToString(dr["OwnerEmailId"]);
                    buss.NewAmount = Convert.ToInt32(dr["IsCancelComapany"]);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }
}