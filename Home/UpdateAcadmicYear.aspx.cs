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
public partial class Home_UpdateAcadmicYear : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [WebMethod]
    public static string updateacadmicyear()
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        try
        {
            operationclass.ExecuteScalar4Command(
            string.Format(@"update tbladmissionfeemaster set acadmic_year=(select distinct companycode from tblcompanymaster where isselected=1) where acadmic_year=0"));
        }
        catch (Exception)
        {
            return null;
        }
      return strResult;
    }

}
