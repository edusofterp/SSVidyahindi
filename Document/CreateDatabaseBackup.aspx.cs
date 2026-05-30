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
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Web.Services;

public partial class Document_CreateDatabaseBackup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Label1.Text = "";
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            Label1.Text = "";
            string strcon = ConfigurationManager.ConnectionStrings["SqlCon"].ToString();
            SqlConnection SqlCon = new SqlConnection(strcon);
            if (SqlCon.State == ConnectionState.Closed)
                SqlCon.Open();
            SqlCommand cmd = new SqlCommand("Sp_DatabaseBackup_sms", SqlCon);
            cmd.CommandType = CommandType.StoredProcedure;
            string path = Convert.ToString(cmd.ExecuteScalar());
            //MessageBox.Show("Database Backup File Created");
            Label1.Text = "Database Backup File Created. Please Check Backup File in D:\\DATABASE_BACKUP' Location with current date and time";
            OpenFolder(path);
        }
        catch (Exception ex)
        {
        }
    }

    public void OpenFolder(string filePath)
    {
        System.Diagnostics.Process.Start("explorer.exe", string.Format("/select,\"{0}\"", filePath));
    }

    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            Label1.Text = "";
            string strcon = ConfigurationManager.ConnectionStrings["SqlCon"].ToString();
            SqlConnection SqlCon = new SqlConnection(strcon);
            if (SqlCon.State == ConnectionState.Closed)
                SqlCon.Open();
            SqlCommand cmd = new SqlCommand("Sp_DatabaseBackup_sms", SqlCon);
            cmd.CommandType = CommandType.StoredProcedure;
            string path = Convert.ToString(cmd.ExecuteScalar());
            Label1.Text = "Database/Image Backup File Created. Please Check Database/Image Backup File in D:\\DATABASE_BACKUP / D:\\Images_Backup' and  Location with current date and time";
            OpenFolder(path);
            ImageBackup();
        }
        catch (Exception ex)
        {
        }
    }

    public static void ImageBackup()
    {
        string result = "";
        string fileName = "Images";
        string sourcePath = @"C:\inetpub\wwwroot\kedarnath_21122016\Images\Student";
        string now = DateTime.Now.ToString("yyyy-MM-ddThh-mm-ssTZD");
        string targetPath = @"D:\Images_Backup\Images_" + now + "";
        try
        {

            //string sysFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
            string sourceFile = System.IO.Path.Combine(sourcePath, fileName);
            string destFile = System.IO.Path.Combine(targetPath, fileName);
            string folderName = @"D:\Images_Backup";
            string pathString = System.IO.Path.Combine(folderName, "Images_" + now + "");
            System.IO.Directory.CreateDirectory(pathString);
            if (!System.IO.Directory.Exists(targetPath))
            {
                System.IO.Directory.CreateDirectory(targetPath);
            }
            if (System.IO.Directory.Exists(sourcePath))
            {
                string[] files = System.IO.Directory.GetFiles(sourcePath);
                foreach (string s in files)
                {
                    fileName = System.IO.Path.GetFileName(s);
                    destFile = System.IO.Path.Combine(targetPath, fileName);
                    System.IO.File.Copy(s, destFile, true);
                }

            }
            else
            {
                result = "Error";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

}
