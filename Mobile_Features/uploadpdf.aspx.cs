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
using System.Data.SqlClient;
using System.Web.Configuration;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;


public partial class Master_uploadpdf : System.Web.UI.Page
{


    string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookie = Request.Cookies["myCookie"];
        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

        Session["UserName"] = myCookie["UName"];
        Session["acadmicyear"] = myCookie["AC"];
        Session["UserID"] = myCookie["UI"];
        Session["Name"] = myCookie["Name"];
        Session["GroupID"] = myCookie["GroupID"];
        Session["GroupName"] = myCookie["GroupName"];
        Session["Year"] = myCookie["Year"];
        Session["Sname"] = myCookie["Sname"];
        Session["trust"] = myCookie["trust"];

        if (!IsPostBack)
        {
            BindGrid();
        }
    }
    private void BindGrid()
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = "SELECT Id, FileName, MonthName, UploadDate, FilePath FROM UploadedFiles ORDER BY Id DESC";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        if (ddlMonth.SelectedValue == "")
        {
            lblMessage.Text = "⚠ Please select a month.";
            lblMessage.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (!FileUpload1.HasFile)
        {
            lblMessage.Text = "⚠ Please select a PDF file.";
            lblMessage.ForeColor = System.Drawing.Color.Red;
            return;
        }

        string folderPath = Server.MapPath("~/UploadedPDFs/");
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        string fileName = Path.GetFileName(FileUpload1.FileName);
        string filePath = "~/UploadedPDFs/" + fileName;
        FileUpload1.SaveAs(Server.MapPath(filePath));

        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = @"INSERT INTO UploadedFiles (FileName, FilePath, UploadDate, MonthNumber, MonthName, Acadmic_Year)
                             VALUES (@FileName, @FilePath, @UploadDate, @MonthNumber, @MonthName, @Acadmic_Year)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@FileName", fileName);
            cmd.Parameters.AddWithValue("@FilePath", filePath);
            cmd.Parameters.AddWithValue("@UploadDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@MonthNumber", ddlMonth.SelectedValue);
            cmd.Parameters.AddWithValue("@MonthName", ddlMonth.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(Session["Year"] ?? 0));

            con.Open();
            cmd.ExecuteNonQuery();
        }

        lblMessage.Text = "✅ PDF uploaded successfully.";
        lblMessage.ForeColor = System.Drawing.Color.Green;
        BindGrid();
    }

    protected void GridView1_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
    {
        int id = Convert.ToInt32(GridView1.DataKeys[e.NewEditIndex].Value);
        HiddenId.Value = id.ToString();
        pnlUpdate.Visible = true;
    }


    protected void GridView1_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
    {
        pnlUpdate.Visible = false;
    }

    protected void btnUpdatePdf_Click(object sender, EventArgs e)
    {
        if (!FileUploadUpdate.HasFile)
        {
            lblMessage.Text = "⚠ Please select a PDF file to update.";
            lblMessage.ForeColor = System.Drawing.Color.Red;
            return;
        }

        int id = Convert.ToInt32(HiddenId.Value);
        string folderPath = Server.MapPath("~/UploadedPDFs/");
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        string fileName = Path.GetFileName(FileUploadUpdate.FileName);
        string filePath = "~/UploadedPDFs/" + fileName;
        FileUploadUpdate.SaveAs(Server.MapPath(filePath));

        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = "UPDATE UploadedFiles SET FileName=@FileName, FilePath=@FilePath, UploadDate=@UploadDate WHERE Id=@Id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@FileName", fileName);
            cmd.Parameters.AddWithValue("@FilePath", filePath);
            cmd.Parameters.AddWithValue("@UploadDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        lblMessage.Text = "✅ PDF updated successfully.";
        lblMessage.ForeColor = System.Drawing.Color.Green;
        pnlUpdate.Visible = false;
        BindGrid();
    }
}


