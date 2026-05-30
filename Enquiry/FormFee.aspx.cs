using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using System.Web.Services;


public partial class Enquiry_FormFee : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [WebMethod]
    public static List<BusinessEntities> insert(string batch, string classid, string formfee, string updation, string hidden)
    {
        string result="";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string insertstatement = "";
        string condition = "";
        if (batch != "YYY")
        {
            condition += " where batch='" + batch + "'";
        }
       
        OperationClass op = new OperationClass();
        try
        {
            if (updation == "1")
            {

                insertstatement = string.Format(@"if not exists(select * from tblformfee where batch='{0}' and Standard='{1}')
           begin insert into tblformfee(batch,Standard,Form_fee,Created_By,Created_On) values('{0}','{1}',{2},{3},getdate()) select 100 end else begin select 50 end", batch, classid, formfee, HttpContext.Current.Session["UserId"]);
                 result = op.ExecuteScalar4Command(insertstatement);
            }
            else
            {

                insertstatement = string.Format(@"select * from tblformfee {0}", condition);
                    DataTable dt = op.GetTable4Command(insertstatement);
                    if (dt.Rows.Count > 0)
                        foreach (DataRow row in dt.Rows)
                        {
                            BusinessEntities business = new BusinessEntities();
                            business.ID = Convert.ToInt32(row["BatchID"]);
                            business.BatchCode = Convert.ToString(row["batch"]);
                            business.Classname = Convert.ToString(row["Standard"]);
                            business.ClassFor = Convert.ToString(row["Form_fee"]);
                            ilist.Add(business);

                        }
                
                else
                {
                    insertstatement = string.Format(@"if exists(select * from tblformfee where batch='{0}' and Standard='{1}')
                   begin update tblformfee set batch='{0}',Standard='{1}',Form_fee={2} where batchID={3} select 10 end else begin select 200 end",batch,classid,formfee,hidden);
                    result = op.ExecuteScalar4Command(insertstatement);
                    
                }
            }
        }
        catch (Exception)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> update(string code)
    {
         List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op=new OperationClass();
        try
        {
            string update = string.Format(@"select * from tblformfee where batchID={0}", code);
            DataTable dt = op.GetTable4Command(update);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(row["batchID"]);
                    business.BatchFor = Convert.ToString(row["batch"]);
                    business.Classname = Convert.ToString(row["Standard"]);
                    business.ClassFor = Convert.ToString(row["Form_fee"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
}