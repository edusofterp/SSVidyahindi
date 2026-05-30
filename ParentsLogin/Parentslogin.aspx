<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="Parentslogin.aspx.cs" Inherits="ParentsLogin_Parentslogin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet"
        type="text/css" />
    <script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <title></title>
    <style type="text/css">
        .btn.outline
        {
            background: none;
            padding: 12px 22px;
        }
        
        .btn-primary.outline
        {
            border: 2px solid #0099cc;
            color: #0099cc;
        }
        .btn-primary.outline:hover, .btn-primary.outline:focus, .btn-primary.outline:active, .btn-primary.outline.active, .open > .dropdown-toggle.btn-primary
        {
            color: #33a6cc;
            border-color: #33a6cc;
        }
        .btn-primary.outline:active, .btn-primary.outline.active
        {
            border-color: #007299;
            color: #007299;
            box-shadow: none;
        }
        .height
        {
            height: 100px;
            width: 200px;
        }
        .container
        {
            height: 19em;
            position: relative;
        }
        .container.p
        {
            position: absolute;
            top: 50%;
            left: 50%;
            margin-right: -50%;
            transform: translate(-50%, -50%);
            bottom: 111px;
            margin-left: 0;
            margin-top: 0;
            margin-bottom: 0;
        }
        .col
        {
            background-color: #51A7E8;
            font-family: "Times New Roman" , Times, serif;
            font-size: 14px;
            font-weight: bold;
            font-variant: normal;
            color: #ffffff;
        }
        .orange-circle-button
        {
            box-shadow: 2px 4px 0 2px rgba(0,0,0,0.1);
            margin: auto;
            border-radius: 20px;
            height: 8em;
            width: 12em;
            position: relative;
        }
        .orange-circle-button:hover
        {
            color: Navy;
            text-decoration: none;
            border-color: #ff7536;
        }
        #btnsubmit
        {
            background-color:Blue;
        }
        #moti
        {
            animation: color-change 2s infinite;
            font-size: 17px;
        }
        @keyframes color-change {
         0% { color: red; }
         25% { color: green; }
         50% { color: blue; }
         75% { color: purple; }
         100% { color: red; }
}
    </style>
    <script type="text/javascript" language="javascript">          
        debugger;
//        var studcode ==Session["StudentCode"];
//        var AcadmicCode ==Session["Year"];
//       var ReceiptNo ==Session["Receipt_No"];
        //       

 //var studcode =Session["StudentCode"];
 //       var AcadmicCode =Session["Year"];
        //      var ReceiptNo =Session["Receipt_No"]
        
        var studcode = '<%=Session["UserName"]%>'          
        var AcadmicCode = '<%= Session["Year"] %>';
        var ReceiptNo = '<%= Session["Year"] %>';  
        debugger;
        var popup = '<%=Session["AA"]%>' 
        if (popup !=1)
        {
            jAlert('No Internet Connection,Please Connect Internet then try again ', 'Warning', function (r) { window.location = "../frmlogin.aspx"; });
        }
        function getsnewdetails(studcode) {
            //window.open('Personaldetailsnew.aspx?StudentCode=' + studcode);   
            window.open('Personaldetailsnew.aspx?StudentCode=' + studcode,"_self");   
        }     
        function getFeeDetails() { 

       window.location.replace('Paidfeenewdetails.aspx');        
        } 
        function pendingfeesdetails() {       
       window.location.replace('Pendingfeedetails.aspx');        
        }              

        //function studentattendance(){
        //    window.location.replace('StaffAttendance.aspx');
        //}
        function Studentattendance() {
            window.location.replace('StudentAttendanceReport.aspx');
        }
        function busdetails() {
            window.location.replace('busdetails.aspx');
        }

        function examresult()
        {
        window.location.replace('Result.aspx');
        }
        function examtimetable()
        {
        window.location.replace('Examtimetable.aspx');
        }
        function contact()
        {
       window.location.replace('Contacttoschool.aspx');
        }
        function newannouncement(){
            //  window.location.replace('NewsAnnouncement.aspx');
            window.location.replace('Galary.aspx');
        }
        function feedback()
        {
        window.location.replace('Feedbackpage.aspx');
        }

        function classtimetable()
        {
        window.location.replace('Classtimetabledetails.aspx');
        }
        function Holiday()
        {
        window.location.replace('holidaylistforparent.aspx');
        }
        function Notes()
        {
        debugger;
        //  window.location.replace("Notes.aspx");
        window.location.replace("Notes.aspx");
        }
        function PTA()
        {
          window.location.replace("PTA.aspx");
      }


      function MyMSGP() {
          //window.location.replace("MyMSG.aspx");
          window.location.replace("enquiryregistration.aspx");
      }
      function NewsAnnouncement() {
          window.location.replace("NewsAnnouncement.aspx");
      }
      

      function MyNotice() {
          window.location.replace("MyNotice.aspx");
      }

      function librarydetails() {
          debugger;
          window.location.replace("Librarydetails.aspx");
      }
      
      function Notes() {
          debugger;
          window.location.replace("Notes.aspx");
      }
        function Photo()
        {
        debugger;
         window.location.replace("PhotoAndDocument.aspx");
     }
     
        function video()
         {
         debugger;
        // window.location.replace("Coursevideo.aspx");
           window.location.replace("video.aspx");
         
        }
        function Homeworkspage() {
            debugger;
            window.location.replace("Homeworklist.aspx");
        }
        function NewsCirculars() {
            debugger;
            window.location.replace("NewsCirculars.aspx");
        }
        function MyRequestform() {
            debugger;
            window.location.replace("RequestFormforstudent.aspx");
        }
        function mymoti() {
            debugger;
            window.location.replace("SuggestionFormforstudent.aspx");
        }               
    </script>
    <form>
         <div class="main-container">
        <div class="navbar-content">
            <div class="main-navigation navbar-collapse collapse">
                <div class="navigation-toggler">
                    <i class="clip-chevron-left"></i><i class="clip-chevron-right"></i>
                </div>
    <div align="center" class="container p" style=" width: 1231px;">
      <button type="button" id="details" class="btn col orange-circle-button height" onclick="getsnewdetails(this)"  >
              
                   <img src="../Images/admissionregister.png" alt="Logo" height="70" width="70"/><br />
             Profile</button>&emsp;&emsp;
       
           <button type="button" id="feedetails" class="btn col orange-circle-button height"
            onclick="getFeeDetails(this)">
             <img src="../Images/paid.png" alt="Logo" height="70" width="70"/><br />
            Paid Fee Details</button>&emsp;&emsp;

         <button type="button" id="feepending" class="btn col orange-circle-button height"
            onclick="pendingfeesdetails(this)">
             <img src="../Images/pendingfees.png" alt="Logo" height="70" width="70"/><br />
            Pending Fee Details</button>&emsp;&emsp;

          <button type="button" id="btnNotice" class="btn col orange-circle-button height" onclick="MyNotice(this)">
          <img src="../Images/noticereport.png" alt="Logo" height="70" width="70"/><br />
          Notice</button>&emsp;&emsp;
      
        
                <button type="button" id="HolidayList" class="btn col orange-circle-button height" onclick="Holiday(this)">
              <img src="../Images/studentholiday.png" alt="Logo" height="70" width="70"/><br />
             Holiday List</button>&emsp;&emsp;

         <button type="button" id="Attendance" class="btn col orange-circle-button height"
            onclick="Studentattendance(this)">
             <img src="../Images/studentatt.png" alt="Logo" height="70" width="70"/><br />
             Attendance</button>&emsp;&emsp;

       
       
       
        <br />
        <br />  
             <button type="button" id="PTAMeeting" class="btn col orange-circle-button height" onclick="PTA(this)">
              <img src="../Images/studentpta.png" alt="Logo" height="70" width="70"/><br />
             PTA Meeting</button>&emsp;&emsp;
             
         <button type="button" id="NewsAnnouncementd" class="btn col orange-circle-button height" onclick="NewsAnnouncement(this)">
              <img src="../Images/announcement.png" alt="Logo" height="70" width="70"/><br />
             Announcement</button>&emsp;&emsp;

         <button type="button" id="NewsCircularstd" class="btn col orange-circle-button height" onclick="NewsCirculars(this)">
              <img src="../Images/circular.png" alt="Logo" height="70" width="70"/><br />
             Circular</button>&emsp;&emsp;

           <button type="button" id="timetable" class="btn col orange-circle-button height"
            onclick="classtimetable(this)">
            <img src="../Images/studenttimetable.png" alt="Logo" height="70" width="70"/><br />
            Class Time Table</button>&emsp;&emsp;
        
            <button type="button" id="examtt" class="btn col orange-circle-button height" onclick="examtimetable(this)">
               <img src="../Images/examtt.png" alt="Logo" height="70" width="70"/><br />
            Exam Time Table</button>&emsp;&emsp;

        <button type="button" id="Button5" class="btn col orange-circle-button height" onclick="Homeworkspage(this)">
              <img src="../Images/studenthomework.png" alt="Logo" height="70" width="70"/><br />
             Home Work</button>&emsp;&emsp;
        <%--
            <button type="button" id="photosdocument" class="btn col orange-circle-button height" onclick="Photo(this)">  Gallery</button>&emsp;&emsp;
--%>
        
        <br />
        <br />
         <button type="button" id="btnNotes" class="btn col orange-circle-button height" onclick="Notes(this)">
          <img src="../Images/note.png" alt="Logo" height="70" width="70"/><br />
          Notes</button>&emsp;&emsp;
          <button type="button" id="bus" class="btn col orange-circle-button height" onclick="busdetails(this)">
                <img src="../Images/studentbus.png" alt="Logo" height="70" width="70"/><br />
            Bus Details</button>&emsp;&emsp;
         <button type="button" id="result" class="btn col orange-circle-button height" onclick="examresult(this)">
        <img src="../Images/studentresult.png" alt="Logo" height="70" width="70"/><br />
            Exam Result</button>&emsp;&emsp;

         <button type="button" id="btnrequestform" class="btn col orange-circle-button height" onclick="MyRequestform(this)" style="background-color: green;">
          <img src="../Images/Request.png" alt="Logo" height="70" width="70"/><br />
          Request Form</button>&emsp;&emsp;

         <button type="button" id="btnMymsg" class="btn col orange-circle-button height" onclick="MyMSGP(this)" style="background-color: green;">
                <img src="../Images/studentmymsg.png" alt="Logo" height="70" width="70"/><br />
               Enquiry Form</button>&emsp;&emsp;
        
         
           
        
         
          <button type="button" id="btnsuggestion" class="btn col orange-circle-button height" onclick="mymoti(this)" style="background-color: green;">
          <img src="../Images/suggestion.png" alt="Logo" height="70" width="70"/><br />
          Suggestion Form</button>&emsp;&emsp;       
         </div>
        </div>
            </div>
    </div>
        <div style="position:fixed;  bottom: 0px; width: 100%; height:60px;">
            <div class="col-md-12" style="width:100%;">
            <h2 style="text-align: left; padding-left: 76px;  font-size:16px; padding-top:8px; font-family:Book Antiqua;">
             <a  href="../ParentsLogin/AboutUs.aspx">                
                      <b><span class='glyphicon glyphicon-user'></span>&nbsp;About Us</b></a>&emsp;&emsp; | 
                <a href="../ParentsLogin/ContactUs.aspx">
                      <b><span class='glyphicon glyphicon-earphone'></span>&nbsp;Contact Us </b></a>&emsp;&emsp;  |
                <a href="<%=Session["Website"]%>" target="_blank">
                      <b><span class='glyphicon glyphicon-globe'></span>&nbsp;Website</b></a>&emsp;&emsp; | <span class='glyphicon glyphicon-star-empty'></span><b>Rating APP</b> 
                &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;
                &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<span class='glyphicon glyphicon-hand-right'></span> <a href="../ParentsLogin/Password.aspx"><b style="color:#51a7e8" id="moti">Change Password&nbsp;</b><span class='glyphicon glyphicon-hand-left'/></a> </h2>
            </div>          
        </div>        
    </form>
</asp:Content>
