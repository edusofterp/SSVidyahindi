using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

using System.Web;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;

using System.Text;

public class Connection
{
    public SqlConnection GetConnection()
    {
        string strcon = ConfigurationManager.ConnectionStrings["SqlCon"].ToString();
        SqlConnection con = new SqlConnection(strcon);
        con.Open();
        return con;
    }
}
