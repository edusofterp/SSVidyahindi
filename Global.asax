<%@ Application Language="C#" %>
<%@ Import Namespace="System" %>
<%@ Import Namespace="System.Net.Mail" %>
<%@ Import Namespace="System.Web.Routing" %>
<%@ Import Namespace="System.Configuration" %>
<%@ Import Namespace="System.Data.SqlClient" %>
<%@ Import Namespace="System.Net.Http" %>
<%@ Import Namespace="System.Threading.Tasks" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="System.Collections.Generic" %>
<%@ Import Namespace="System.Web" %>
<%@ Import Namespace="System.Linq" %>

<script runat="server">
    private static bool _warmUpCompleted = false;
    private static readonly object _warmUpLock = new object();


    void Application_Start(object sender, EventArgs e)
    {
        Application["TotalUsers"] = 0;
        RegisterRoutes(RouteTable.Routes);
    }

    void Application_BeginRequest(object sender, EventArgs e)
    {
        if (HttpContext.Current.Request.RawUrl == "/")
        {
            try
            {
                if (!_warmUpCompleted)
                {
                    lock (_warmUpLock)
                    {
                        if (!_warmUpCompleted)
                        {
                            _warmUpCompleted = true;
                            string baseUrl = string.Empty;
                            if (HttpContext.Current.Request.Url != null)
                            {
                                baseUrl = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                                Task.Run(() => WarmUpAsync(baseUrl));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            HttpContext.Current.Response.Redirect("~/splashscreen.aspx", false);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }

    static void RegisterRoutes(RouteCollection AruAccess)
    {
        OperationClass aru = new OperationClass();
        string[] aruName = { };
        object[] aruValue = { };
        DataTable Dt = aru.Arvind_Returndt("Arvind_GetAllMenuData", aruName, aruValue);
        for (int i = 0; i < Dt.Rows.Count; i++)
        {
            try
            {
                string urlWithTilde = Convert.ToString(Dt.Rows[i]["url"]).Trim();
                if (string.IsNullOrEmpty(urlWithTilde) || !urlWithTilde.StartsWith("~/"))
                {
                    urlWithTilde = "~/Home";
                }
                AruAccess.MapPageRoute(Convert.ToString(Dt.Rows[i]["menu_name"]), Convert.ToString(Dt.Rows[i]["Showurl"]), urlWithTilde);
            }
            catch (Exception Aru)
            {
                Console.WriteLine("Come Back Aru 2025: " + Aru.Message.ToString());
                continue;
            }
        }
    }

    private async Task WarmUpAsync(string baseUrl)
    {
        try
        {

            await Task.Delay(500);
            string rootPath = HttpRuntime.AppDomainAppPath;
            HashSet<string> pageUrls = new HashSet<string>();


            foreach (RouteBase routeBase in RouteTable.Routes)
            {
                Route route = routeBase as Route;
                if (route != null && !string.IsNullOrWhiteSpace(route.Url))
                {
                    string safeUrl = System.Text.RegularExpressions.Regex.Replace(route.Url, @"\{[^}]+\}", "");
                    string fullUrl = (baseUrl.TrimEnd('/') + "/" + safeUrl.TrimStart('/')).Replace("NULL", "");

                    if (!string.IsNullOrEmpty(fullUrl) && !fullUrl.Contains("{"))
                    {
                        pageUrls.Add(fullUrl);
                    }
                }
            }


            ScanDirectoriesForAspx(rootPath, baseUrl, rootPath, pageUrls);

            if (pageUrls.Count == 0) return;


            System.Net.ServicePointManager.DefaultConnectionLimit = 100;
            System.Net.ServicePointManager.Expect100Continue = false;

            using (HttpClient client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(60);


                var semaphore = new SemaphoreSlim(20);
                var tasks = pageUrls.Select(async url =>
                {
                    await semaphore.WaitAsync();
                    try
                    {

                        await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                    }
                    catch {  }
                    finally
                    {
                        semaphore.Release();
                    }
                });

                await Task.WhenAll(tasks);
            }
        }
        catch (Exception ex)
        {
            string logPath = "C:\\warmup_error.txt";
            if (HttpContext.Current != null && HttpContext.Current.Server != null)
                logPath = HttpContext.Current.Server.MapPath("~/warmup_error.txt");

            try { System.IO.File.AppendAllText(logPath, "Warmup Error at " + DateTime.Now + ": " + ex.Message + "\n" + ex.StackTrace); } catch { }
        }
    }

    private void ScanDirectoriesForAspx(string currentPath, string baseUrl, string rootPath, HashSet<string> pageUrls)
    {
        try
        {

            string[] excluded = { "bin", "obj", "App_Data", "App_Themes", "bower_components", "node_modules", ".vs", "packages", "Images", "css", "js", "Javascript", "Assets" };

            foreach (string file in System.IO.Directory.GetFiles(currentPath, "*.aspx"))
            {
                string relative = file.Substring(rootPath.Length).Replace("\\", "/").TrimStart('/');
                string fullUrl = baseUrl.TrimEnd('/') + "/" + relative;
                pageUrls.Add(fullUrl);
            }

            foreach (string dir in System.IO.Directory.GetDirectories(currentPath))
            {
                string dirName = System.IO.Path.GetFileName(dir);
                bool isExcluded = false;
                foreach (string ex in excluded)
                {
                    if (string.Equals(dirName, ex, StringComparison.OrdinalIgnoreCase)) { isExcluded = true; break; }
                }

                if (!isExcluded)
                {
                    ScanDirectoriesForAspx(dir, baseUrl, rootPath, pageUrls);
                }
            }
        }
        catch { }
    }

    void Application_End(object sender, EventArgs e)
    {

    }

    //void Application_Error(object sender, EventArgs e)
    //{
    //    string path1 = HttpContext.Current.Request.Url.AbsolutePath.ToLower();
    //    Exception ex = Server.GetLastError();

    //    if (ex != null)
    //    {
    //        Exception baseEx = ex.GetBaseException();
    //        MailMessage mail = new MailMessage();

    //        try
    //        {
    //            mail.From = new MailAddress("avnish@robonicinfotech.com");
    //            mail.To.Add("arvind@robonicinfotech.com");
    //            mail.CC.Add("avnish@robonicinfotech.com");
    //            mail.Subject = "Website Error Alert";
    //            mail.Body = "Error occurred at " + DateTime.Now +
    //                        "\n\nMessage: " + baseEx.Message +
    //                        "\n\nURL:" + HttpContext.Current.Request.Url;

    //            SmtpClient smtp = new SmtpClient("smtp.hostinger.com");
    //            smtp.Port = 587;
    //            smtp.Credentials = new System.Net.NetworkCredential("avnish@robonicinfotech.com", "Avnish@987");
    //            smtp.EnableSsl = true;

    //            smtp.Send(mail);
    //        }
    //        catch (Exception mailEx)
    //        {
    //            System.IO.File.AppendAllText(Server.MapPath("~/errorlog.txt"),
    //                "\nMail Error: " + mailEx.Message + " - " + DateTime.Now +
    //                "\n" + mail.Body);
    //        }
    //    }


    //    Server.ClearError();
    //    Response.Clear();

    //    if (path1.Contains("/home/hompg"))
    //        Response.Redirect("~/errorlog.txt", false);
    //    else
    //        Response.Redirect("~/Home/Hompg.aspx", false);

    //    Context.ApplicationInstance.CompleteRequest();
    //}

    void Session_Start(object sender, EventArgs e)
    {
        Application.Lock();
        Application["TotalUsers"] = (int)Application["TotalUsers"] + 1;
        Application.UnLock();

        Session["UserId"] = null;
    }

    void Session_End(object sender, EventArgs e)
    {
        Application.Lock();
        Application["TotalUsers"] = (int)Application["TotalUsers"] - 1;
        Application.UnLock();
    }

    protected void Application_AcquireRequestState(object sender, EventArgs e)
    {
        HttpContext context = HttpContext.Current;

        if (context != null && context.Request != null)
        {
            string url = context.Request.Url.AbsolutePath;

            if (url.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
            {
                if (context.Session == null)
                {
                    context.Response.Redirect("~/frmLogin.aspx");
                    return;
                }

                // string page = System.IO.Path.GetFileName(context.Request.AppRelativeCurrentExecutionFilePath);

                // if(page.ToLower() == "frmlogin.aspx")
                //     return;

                // if (context.Session["UserId"] == null)
                // {
                //     context.Response.Redirect("~/frmLogin.aspx");
                // }
            }
        }
    }

</script>
