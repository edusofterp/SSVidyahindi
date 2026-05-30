<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Registration.aspx.cs" Inherits="weblogin_Registration" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Registration Form</title>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta http-equiv="X-UA-Compatible" content="ie=edge" />
      <link rel="stylesheet" href="style.css" />
</head>
<body>
    <form id="form1" runat="server" class="form">
       
        
            <section class="container" >
                
       <header><h2  style="color: #2213ca;">Registration Form</h2></header>
   
   <br>
              
  <div class="input-box">
          <label>For Which ?</label>
                <div class="select-box">
                    <select class="form-control input-sm" id="ddlclass">   
                         <option value="0">Select</option>
</select>

</div>
         </div>
        <div class="input-box">
          <label>User Name</label>
          <input id="txtUserName" type="text" placeholder="Enter Username" autocomplete="off" required />
        </div>
             
          <div class="input-box">
            <label>Phone Number</label>
            <input id="txtmobile" type="text" placeholder="Enter Phone No."  maxlength="10"  required />             
          </div>
        <div class="input-box">
            <label>Email ID</label>
            <input id="txtemail" type="text" pattern="[^ @]*@[^ @]*" placeholder="Enter Valid Email ID"  autocomplete="off"  required />             
          </div>
       
             <div class="input-box">
          <label>Enter Password</label>

                 	<input id="txtpass" type="password" placeholder="Password" maxlength="10"   required />
        </div>

       
                 <div class="input-box">
            <label>Re-Enter Password</label>
              <input  id="txtrepass" type="password" placeholder="Re-Password" maxlength="10"    required />
          </div>
       				<span style="  font-size: 10pt; color: grey;" class="label-input100"><span Style=" color:Red;">Note:</span>Mobile No. will be used for future communication.Put the right mobile number & password below 8,characters.</span>

<%--                <input type='button' style="height: 55px;width: 100%;color: #fff;font-size: 1rem;font-weight: 400;margin-top: 30px;border: none;cursor: pointer;   transition: all 0.2s ease;   background: rgb(130, 106, 251);" value='Submit' id="Save" onclick='Login();'/>  --%>  
	          <button type="button" class="login100-form-btn"  style="height: 40px;" id="Button3" onclick="return fnRequiredRegister();">Register</button>
                <center>
                <span class="txt1 p-b-17"  >
							Already Registered? 
						</span>
						<a href="../weblogin/weblogin.aspx" style="color:blue" class="txt2">
							Login
						</a>
               </center>
<%--                				<div style=" padding-top: 15px; font-size: 10pt;">   Acadmic Year: <span id="spanacadmicYear"> </span>&emsp;&emsp;Powered By: <span style=" font-weight:bold;color:blue;">E</span><span style="font-weight:bold;color:blue;"><a href="http://edusofterp.co.in/" target="_blank" style="font-weight:bold;color:blue;"/>dusoft</span><span style="font-weight:bold;color:orange;">ERP</span>   </div>--%>
                <div style=" padding-top: 15px; font-size: 10pt;">   Acadmic Year: <span id="spanacadmicYear"> </span> </div>
               <div>Powered By: <span style=" font-weight:bold;color:blue;">E</span><span style="font-weight:bold;color:blue;"><a href="https://edusofterp.in/" target="_blank" style="font-weight:bold;color:blue;"/>dusoft</span><span style="font-weight:bold;color:orange;">ERP</span>   </div>

    </section>
      <div align="center" id="wait" style="display: none;">    
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>

    </form>
</body>  
    <script type="text/javascript" src="../Javascript/json2.js"></script>
    <script src="../Javascript/jquery-1.7.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="../Javascript/bootstrap.min.js" type="text/javascript"></script>    
    <script src="../Javascript/dateInputmask.js"></script>
    <script src="../js/jquery.js" type="text/javascript"></script>    
    <script src="../js/jquery-ui.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.alerts.js"></script>
    <script src="../Javascript/jquery-1.10.2.min.js"></script>
<script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
<script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>
<script src="../Javascript/bootstrap.min.js"></script>
    <link href="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css" rel='stylesheet'> 
       <script src= "https://ajax.googleapis.com/ajax/libs/jquery/3.1.1/jquery.min.js" >     </script>       
    <script src= "https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js" >     </script> 
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>    
    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>

     <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/2.1.2/sweetalert.min.js"> </script>

     <script language="javascript" type="text/javascript">

         $('#wait').hide();
         $(document).ready(function () {
             BindAcadmicyear();

             fngetStandard();
             $('#ddlclass').bind('change', function () {
                 if ($(this).val() != "0") {
                     fngetStandardOnchnage($('#ddlclass option:selected').val(), $('#ddlclass option:selected').text());
                 }
             });
             (function ($) {
                 $.support.placeholder = ('placeholder' in document.createElement('input'));
             })(jQuery);


             $("#show-password").change(function () {
                 $(this).prop("checked") ? $("#txtrepass").prop("type", "text") : $("#txtrepass").prop("type", "password");
             });


             //fix for IE7 and IE8
             $(function () {
                 if (!$.support.placeholder) {
                     $("[placeholder]").focus(function () {
                         if ($(this).val() == $(this).attr("placeholder")) $(this).val("");
                     }).blur(function () {
                         if ($(this).val() == "") $(this).val($(this).attr("placeholder"));
                     }).blur();

                     $("[placeholder]").parents("form").submit(function () {
                         $(this).find('[placeholder]').each(function () {
                             if ($(this).val() == $(this).attr("placeholder")) {
                                 $(this).val("");
                             }
                         });
                     });
                 }
             });

             $("#txtUserName")[0].value = "";
             $("#txtUserName").keypress(function (e) {
                 if (e.which == 13) {
                     if ($("#txtUserName")[0].value != "") {
                         $("#txtPassword").focus();
                     }
                 }
             });
             $("#txtrepass").keypress(function (e) {
                 debugger;
                 if (e.which == 13) {
                     if ($("#txtrepass")[0].value != "") {
                         if ($('#txtrepass')[0].value == "admin") {
                             $('#btnSignIn').focus();
                             fnRequiredRegister();
                         }
                         else {
                             $('#btnSignIn').focus();
                             //RequiredLogin();
                             Login();
                         }
                     }
                 }
             });
             $("#txtUserName").focus();
         });         
         function fngetStandardOnchnage(val,name) {
             debugger;
             $('#wait').show();
             $.ajax({
                 type: "POST",
                 url: "Registration.aspx/GetCheckLink",
                 data: "{ID:'" + val + "'}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     debugger;                     
                     if (msg.d == "Expired") {
                         debugger;
                         //jAlert('Sorry, Link has been Expired Please Contact to School', 'Information Message', function (r) {
                         //});
                         Swal.fire({
                             icon: 'info',
                             title: 'Information Message',
                             text: 'Sorry,The ' + name.toUpperCase() + ' link has been expired. Do you want to take another standard admission?',
                             showCancelButton: true,
                             confirmButtonText: 'YES',
                             cancelButtonText: 'NO'
                         }).then((result) => {
                             if (!result.isConfirmed) {
                                 window.location.href = '../weblogin/weblogin.aspx';
                             }
                             else {
                                 fngetStandard();
                             }
                         });
                     }
                     else {
                         
                         //jAlert('Something went wrong. Please try again.', 'Information Message', function (r) {
                         //});
                     }
                     $('#wait').hide();
                 },
                 error: function (msg) {
                     jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                     });
                     $('#wait').hide();
                     return;
                 }
             });
         }
         function fngetStandard() {  
             debugger;
             $('#wait').show();
             $.ajax({
                 type: "POST",
                 url: "Registration.aspx/GetStandard",
                 data: "{}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     if (msg.d && msg.d.length > 0) {
                         debugger;
                         $("#ddlclass").empty();  // Clear the dropdown before appending new values
                         $("#ddlclass").append('<option value="0">Select</option>');
                         for (var i = 0; i < msg.d.length; i++) {
                             $("#ddlclass").append("<option value='" + msg.d[i].ID + "'>" + msg.d[i].ClassFor.toUpperCase() + "</option>");
                         }
                     } else {
                         jAlert('Something went wrong. Please try again.', 'Information Message', function (r) {
                         });
                     }
                     $('#wait').hide();
                 },
                 error: function (msg) {
                     jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                     });
                     $('#wait').hide();
                     return;
                 }
             });
         }
         function BindAcadmicyear() {
             debugger;
             $.ajax
                 ({
                     type: "POST",

                     url: "../weblogin/Registration.aspx/BindAcadmicyear",
                     data: "{}",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         debugger;

                         document.getElementById("spanacadmicYear").innerHTML = msg.d;

                     },
                     error: function () {
                         jAlert('Error occured.', 'Information Message', function (r) {

                         });
                         return
                     }
                 });
         }



         function fnRequiredRegister() {
             debugger;
             var Isvalid = true;
             if (LTrim(RTrim($('#ddlclass option:selected').val())) == '0') {
                 Swal.fire({
                     icon: 'warning',
                     title: 'Information Message',
                     text: 'Please Select your class',
                     showCancelButton: false,
                     confirmButtonText: 'OK'
                 }).then(() => {
                     $('#ddlclass').focus();
                 });                 
                 return;
                 Isvalid = false;
             }
             if (LTrim(RTrim($('#txtUserName')[0].value)) == '') {
                 Swal.fire({
                     icon: 'warning',
                     title: 'Information Message',
                     text: 'Please enter user name',
                     showCancelButton: false,
                     confirmButtonText: 'OK'
                 }).then(() => {
                     $("#txtUserName")[0].value = "";
                     $('#txtUserName').focus();
                 });
                 Isvalid = false;
                 return;
             }
             else if (LTrim(RTrim($('#txtmobile')[0].value)) == '') {
                 Swal.fire({
                     icon: 'warning',
                     title: 'Information Message',
                     text: 'Please enter Phone',
                     showCancelButton: false,
                     confirmButtonText: 'OK'
                 }).then(() => {
                     $("#txtmobile")[0].value = "";
                     $('#txtmobile').focus();
                 });
                 Isvalid = false;
                 return;
             }
             else if (LTrim(RTrim($('#txtemail')[0].value)) == '') {
                 Swal.fire({
                     icon: 'warning',
                     title: 'Information Message',
                     text: 'Please enter Valid Email ID',
                     showCancelButton: false,
                     confirmButtonText: 'OK'
                 }).then(() => {
                     $("#txtemail")[0].value = "";
                     $('#txtemail').focus();
                 });
                 Isvalid = false;
                 return;
             }
             else if (LTrim(RTrim($('#txtpass')[0].value)) == '') {
                 Swal.fire({
                     icon: 'warning',
                     title: 'Information Message',
                     text: 'Please enter Password',
                     showCancelButton: false,
                     confirmButtonText: 'OK'
                 }).then(() => {
                     $("#txtpass")[0].value = "";
                     $('#txtpass').focus();
                 });
                 Isvalid = false;
                 return;
             }
             else if (LTrim(RTrim($('#txtrepass')[0].value)) == '') {
                 Swal.fire({
                     icon: 'warning',
                     title: 'Information Message',
                     text: 'Please enter Re-Enter Password',
                     showCancelButton: false,
                     confirmButtonText: 'OK'
                 }).then(() => {
                     $("#txtrepass")[0].value = "";
                     $('#txtrepass').focus();
                 });
                 Isvalid = false;
                 return;
             }
             if (Isvalid) {
                 Login();
             }


         }

         function Login() {

             debugger;

             var password = $('#txtpass')[0].value;
             var confirmPassword = $('#txtrepass')[0].value;
             if (password != confirmPassword) {
                 Swal.fire({
                     icon: 'error', // You can use 'error' here for a more prominent alert
                     title: 'Password Mismatch',
                     text: 'Passwords do not match.',
                     showCancelButton: false,
                     confirmButtonText: 'OK'
                 }).then(() => {
                     $("#txtrepass")[0].value = "";
                     $('#txtrepass').focus();
                 });
                 return false;
             }
             debugger;
             $('#wait').show();
             $.ajax
                 ({
                     type: "POST",

                     url: "../weblogin/Registration.aspx/registernew",
                     data: "{UserName:'" + $('#txtUserName')[0].value + "',mobile:'" + $('#txtmobile')[0].value + "',EmailID:'" + $('#txtemail')[0].value + "',StudentPassword:'" + $('#txtpass')[0].value + "',RePassword:'" + $('#txtrepass')[0].value + "',ClassName:'" + $('#ddlclass option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "'}",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         debugger;                     
                         if (msg.d != "20") {
                             debugger;
                             var Aru_Split = msg.d.split('/');
                             var ui = Aru_Split[0];
                             var ps = Aru_Split[1];                            
                             Swal.fire({
                                 icon: 'success',
                                 title: 'Register Successfully',
                                 text: 'UserName is: ' + ui + '\nPassword is: ' + ps,
                                 showCancelButton: false,
                                 confirmButtonText: 'OK'
                             }).then(() => {
                                 Swal.fire({
                                     icon: 'question',
                                     title: 'Are you Ready to Payment for Online Admission Form?',
                                     showCancelButton: true,
                                     confirmButtonText: 'Yes',
                                     cancelButtonText: 'No'
                                 }).then((result) => {
                                     if (result.isConfirmed) {
                                         Swal.fire({
                                             icon: 'warning',
                                             title: 'Sorry!',
                                             text: 'Please Integrate Payment Gateway'
                                         }).then(() => {
                                             location.href = "../weblogin/weblogin.aspx";
                                             Clear();
                                         });
                                     } else {
                                         location.href = "../weblogin/weblogin.aspx";
                                         Clear(); 
                                     }
                                 });
                             });
                             $('#wait').hide();

                         } $('#wait').hide();
                         if (msg.d == "20") {
                             debugger;
                             //fnmodalfail();
                             Swal.fire({
                                 icon: 'warning',
                                 title: 'Information Message',
                                 text: 'Already user registed',
                                 showCancelButton: false,
                                 confirmButtonText: 'OK'
                             }).then(() => {
                                 $('#wait').hide();
                                 location.reload();
                             });
                         }

                     },
                     //error: function () {
                     //    jAlert('Error occured.', 'Information Message', function (r) {
                     //        $('#txtUserName').focus();
                     //    });
                     //    return
                     //}
                     //$('#wait').show();

                 });
         }

         function fnmodalsuccess() {
             debugger;
             var modal = document.getElementById('myModal');

             var span = document.getElementsByClassName("close")[0];
             modal.style.display = "block";

             span.onclick = function () {
                 modal.style.display = "none";
                 location.href = "../weblogin/weblogin.aspx";
             }
         }

         //function fnmodalfail() {
         //    debugger;

         //    var modal1 = document.getElementById('myModal1');

         //    var span1 = document.getElementsByClassName("close1")[0];
         //    modal1.style.display = "block";

         //    span1.onclick = function () {
         //        modal1.style.display = "none";
         //        location.href = "register.aspx";
         //    }
         //}



         function LTrim(value) {
             var re = /\s*((\S+\s*)*)/;
             return value.replace(re, "$1");
         }

         //window.onclick = function (event) {
         //    if (event.target == modal) {
         //        modal.style.display = "none";
         //    }
         //}
         function RTrim(value) {
             var re = /((\s*\S+)*)\s*/;
             return value.replace(re, "$1");
         }


         function fnNumericvalidation(control) {
             $(control).bind('keydown', function (e) {
                 var key = e.which;
                 if ((key >= 48 && key <= 57) && key != 192 && key != 187 && key != 189 ||
                     (key >= 96 && key <= 105) || (key == 8) || (key == 9) ||
                     (key == 12) || (key == 27) || (key == 37) || (key == 39) || (key == 46)) {
                     return true;
                 }
                 else {
                     return false;
                 }
             });
         }

         function ValidateAlpha2(evt) {
             var keyCode = (evt.which) ? evt.which : evt.keyCode
             if ((keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 123) && keyCode != 32)

                 return false;
             return true;
         }



         function isNumber(evt) {
             evt = (evt) ? evt : window.event;
             var charCode = (evt.which) ? evt.which : evt.keyCode;
             if ((charCode > 31 && charCode < 48) || charCode > 57) {
                 return false;
             }
             return true;
         }




     </script>    

</html>
