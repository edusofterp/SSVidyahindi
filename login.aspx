<%@ Page Language="C#" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
	<title>Login</title>
	<meta charset="UTF-8">
	<meta name="viewport" content="width=device-width, initial-scale=1"/>





    <script src="js/jquery.inputmask.js" type="text/javascript"></script>
    <script src="js/dateInputmask.js" type="text/javascript"></script>
    <link href="../App_Themes/navmenu.css" rel="stylesheet" type="text/css" />
    <link href="App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="App_Themes/jquery-ui-1.8.9.custom.css" />
    <link href="App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />
    <link rel="SHORTCUT ICON" href="../signumlogo.ico" />
    <link href="App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="css/jquery-ui-1.9.2.custom.min.css" rel="stylesheet" type="text/css"></link>
    <script type="text/javascript" src="Javascript/json2.js"></script>
    <script src="Javascript/jquery-1.7.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="Javascript/jquery-1.7.1.min.js"></script>
    <script src="Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="Javascript/dateInputmask.js"></script>
    <script src="Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="Javascript/bootstrap.min.js" type="text/javascript"></script>
    <link href="Javascript/bootstrap.min.css" rel="stylesheet" type="text/css" />
    
    <script src="js/jquery.js" type="text/javascript"></script>
    <link href="css/jquery-ui.min.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui.min.js" type="text/javascript"></script>

     
<link href="bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<script src="bower_components/jquery/jquery.min.js" type="text/javascript"></script>
<script src="bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>


<!--===============================================================================================-->	
	<link rel="icon" type="image/png" href="images/icons/favicon.ico"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="vendor/bootstrap/css/bootstrap.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="fonts/font-awesome-4.7.0/css/font-awesome.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="fonts/iconic/css/material-design-iconic-font.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="vendor/animate/animate.css"/>
<!--===============================================================================================-->	
	<link rel="stylesheet" type="text/css" href="vendor/css-hamburgers/hamburgers.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="vendor/animsition/css/animsition.min.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="vendor/select2/select2.min.css"/>
<!--===============================================================================================-->	
	<link rel="stylesheet" type="text/css" href="vendor/daterangepicker/daterangepicker.css"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="css/util.css"/>
	<link rel="stylesheet" type="text/css" href="css/main.css"/>
<!--===============================================================================================-->


  <script language="javascript" type="text/javascript">
      $(function () {    
          $('input').bind('keypress', function (event) {
              var regex = new RegExp("^([1-zA-Z0-1@.\s]{1,255})$");
              var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
              if (!regex.test(key)) {
                  event.preventDefault();
                  return false;
              }
          });
      });
      window.history.forward();
      function noBack() { window.history.forward(); }


      $(document).ready(function () {
          BindAcadmicyear();
          (function ($) {
              $.support.placeholder = ('placeholder' in document.createElement('input'));
          })(jQuery);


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
          $("#txtPassword").keypress(function (e) {
              debugger;
              if (e.which == 13) {
                  if ($("#txtPassword")[0].value != "") {
                      if ($('#txtPassword')[0].value == "admin") {
                          $('#btnSignIn').focus();
                          fnRequiredLogin();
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
      function fnRequiredLogin() {
          var Isvalid = true;
          if (LTrim(RTrim($('#txtUserName')[0].value)) == '') {
              jAlert('Please enter user name', 'Information Message', function (r) {
                  $("#txtUserName")[0].value = "";
                  $('#txtUserName').focus();
                  Isvalid = false;
              });
              return
          }
          else if (LTrim(RTrim($('#txtPassword')[0].value)) == '') {
              jAlert('Please enter password', 'Information Message', function (r) {
                  $("#txtPassword")[0].value = "";
                  $('#txtPassword').focus();
                  Isvalid = false;
              });
              return
          }
          if (Isvalid) {
              Login();
          }
      }
      function LTrim(value) {
          var re = /\s*((\S+\s*)*)/;
          return value.replace(re, "$1");
      }

      function RTrim(value) {
          var re = /((\s*\S+)*)\s*/;
          return value.replace(re, "$1");
      }


      function BindAcadmicyear() {
          debugger;
          $.ajax
            ({
                type: "POST",

                url: "login.aspx/BindAcadmicyear",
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


      function Login() {
          debugger;
          $.ajax
            ({
                type: "POST",
                //url: "login.aspx/SignIn",
                //data: "{UserName:'" + $('#txtUserName')[0].value + "',Password:'" + $('#txtPassword')[0].value + "'}",
                url: "login.aspx/CheckLogIN",
                data: "{UserName:'" + $('#txtUserName')[0].value + "',Password:'" + $('#txtPassword')[0].value + "',DropVal:'" + $('#ddlUser option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    switch (msg.d) {

                      
                        case 300:
                            jAlert('No access given to user, please contact to administrator.', 'Information Message', function (r) {
                                $('#txtUserName').focus();
                            });
                            return
                            break;
                        case 100:
                            //window.location = "homeuser.aspx";
                            //window.location.replace('SecurtyAlert.aspx')
                            window.location.replace('StudentDetails/ApplicantDetails.aspx')
                            break;
                        case 50:
                            window.location = "Changepassword/ChangePassword.aspx?username=" + $('#txtUserName')[0].value;
                            break;
                        case 1:
                            //window.location.replace('SecurtyAlert.aspx')
                            window.location.replace('StudentDetails/ApplicantDetails.aspx')
                            break;
                        case 2:
                            window.location.replace('StudentDetails/FatherDetails.aspx')
                            break;
                        case 3:
                            window.location.replace('StudentDetails/MotherDetails.aspx')
                            break;
                        case 4:
                            //window.location.replace('StudentDetails/BrotherAndSisterDetails.aspx')
                            window.location.replace('ProcessComplete.aspx')
                            break;
                        case 5:
                            window.location.replace('StudentDetails/BrotherAndSisterDetails.aspx')
                            break;
                        case 6:
                            window.location.replace('ProcessComplete.aspx')
                            break;
                        case -1:
                            jAlert('Wrong User Name Enter', 'Information Message', function (r) {
                                $("#txtUserName")[0].value = "";
                                $('#txtUserName').focus();
                            });
                            return
                            break;
                        case -2:
                            jAlert('Wrong Password Enter', 'Information Message', function (r) {
                                $("#txtPassword")[0].value = "";
                                $('#txtPassword').focus();
                            });
                            return
                            break;
                        case -10:
                            jAlert('Sorry Link is Expired Please Contact to Administrator', 'Information Message', function (r) {
                                location.href = "login.aspx";
                                Clear();
                            });
                            return
                            break;
                        case -3:
                            jAlert('Error occured, plz try again.', 'Information Message', function (r) {
                                $('#txtUserName').focus();
                            });
                            return
                            break;

                    }
                },
                error: function () {
                    jAlert('Error occured.', 'Information Message', function (r) {
                        $('#txtUserName').focus();
                    });
                    return
                }
            });
      }

      function RequiredLogin11() {
          window.location = "aboutsignum/Aboutedusofterp.aspx";
          // <a href="aboutsignum/Aboutedusofterp.aspx">aboutsignum/Aboutedusofterp.aspx</a>
      }
      function RequiredLogin2() {
          window.location = "aboutsignum/Featureedusoft.aspx";
          //<a href="aboutsignum/Featureedusoft.aspx">aboutsignum/Featureedusoft.aspx</a>
      }
      function RequiredLogin3() {
          window.location = "aboutsignum/Help.aspx";
      }
      function RequiredLogin() {
          debugger;

          var Isvalid = true;
          if (LTrim(RTrim($('#txtUserName')[0].value)) == '') {
              jAlert('Please enter user name', 'Information Message', function (r) {
                  $("#txtUserName")[0].value = "";
                  $('#txtUserName').focus();
                  Isvalid = false;
              });
              return
          }
          else if (LTrim(RTrim($('#txtPassword')[0].value)) == '') {
              jAlert('Please enter password', 'Information Message', function (r) {
                  $("#txtPassword")[0].value = "";
                  $('#txtPassword').focus();
                  Isvalid = false;
              });
              return
          }
          if (Isvalid) {
              studentLogin();
          }
      }
      function LTrim(value) {
          var re = /\s*((\S+\s*)*)/;
          return value.replace(re, "$1");
      }

      function RTrim(value) {
          var re = /((\s*\S+)*)\s*/;
          return value.replace(re, "$1");
      }
      function studentLogin() {
          $.ajax
            ({
                type: "POST",
                url: "login.aspx/studentSignIn",
                data: "{UserName:'" + $('#txtUserName')[0].value + "',Password:'" + $('#txtPassword')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    switch (msg.d) {
                        case 400:
                            window.location = "ParentsLogin/Parentslogin.aspx";
                            break;
                        case -1:
                            jAlert('Invalid user name enter', 'Information Message', function (r) {
                                $("#txtUserName")[0].value = "";
                                $('#txtUserName').focus();
                            });
                            return
                            break;
                        case -2:
                            jAlert('Invalid password enter', 'Information Message', function (r) {
                                $("#txtPassword")[0].value = "";
                                $('#txtPassword').focus();
                            });
                            return
                            break;
                        case -3:
                            jAlert('Error occured, plz try again.', 'Information Message', function (r) {
                                $('#txtUserName').focus();
                            });
                            return
                            break;
                    }
                },
                error: function () {
                    jAlert('Error occured.', 'Information Message', function (r) {
                        $('#txtUserName').focus();
                    });
                    return
                }
            });
      }


      function fnOnclickchangepassword() {
          if ($('#txtUserName')[0].value != "")
              window.location = "Changepassword/ChangePassword.aspx?username=" + $('#txtUserName')[0].value;
          else
              jAlert('Please enter user name.', 'Information Message', function (r) {
                  $('#txtUserName').focus();
              });
          {
              return
          }
      }
      function fnOnclickforgetpassword() {
          if ($('#txtUserName')[0].value != "") {
              window.location = "Home/ForgetPassword_new.aspx?username=" + $('#txtUserName')[0].value;
              jAlert('Mail Successfully Sent.', 'Information Message', function (r) {
                  $('#txtUserName').focus();
              });
              return
          }
          else {
              jAlert('Please enter user name.', 'Information Message', function (r) {
                  $('#txtUserName').focus();
              });
              return
          }
      }     
    </script>


      <style>  
    .header img {
  float: left;
  width: 100px;
  height: 100px;
  background-color:#b9babb00;
}

.header h1 {
  position: relative;
  top: 18px;
  left: 10px;
   background-color:#b9babb00;
}

/* The Close Button */
</style>



</head>
<body>
    <form id="form1" runat="server">
    <div>
    <div class="limiter">
		<div class="container-login100" style="background-image: url('images/bg-01.jpg');">

        <nav class="text"   style="width: 60%; border-color:#e7e7e700; background-color:#287ed400;"id="ftco-navbar">
	    <div class="header" style="padding-left: 18px;background-color:#b9babb00;">
          <img src="images/Picture3.png" style="height: 90px; margin-left: 0px ; WIDTH: 110PX; border-radius:16px;" />
          
                <p style="font-size: 25pt; color:White; "><span style="font-family:Book Antiqua;margin-left: 4%;" > <b>Sacred Heart English High School</b></span> <br /> <span style="font-size: 15pt;font-family:Book Antiqua; margin-left: 4%;" >Saketnagar, GandiwadiI, Umbergaon, Dist. Valsad-396170, Gujarat.</span></p>
            
               </div>
                   <br />

         <div class="text   " style="color: white;justify-content: left;">
          
          <div class="col-md-12 text-LEFT heading-section ftco-animate">
            <h2 class="mb-4" style="font-size: 24pt"><span style="font-family:Book Antiqua;font-weight:bold;">ONLINE</h2></span>
            <h2 class="mb-4" style="font-size: 24pt"><span style="font-family:Book Antiqua;color: #f3f705; font-weight:bold;">REGISTRATION PROCESS</h2></span>
            <br />
           <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;">NOW OPEN FOR ADMISSION</p></span>
        
       
                   <br />
                   <br />
                   <br />
                   <br />
                   <br />
                   <br />
    


                 <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white; font-size:13pt;">NOTICE</p></span>
                 <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">DATE FOR ONLINE REGISTRATION/APPLICATION FOR 2023-2024</p></span>
                <br/>
               <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">PRE-PRIMARY</p></span>
                 <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">IN SR.KG & JR.KG <span style="Margin-left:228px;">Start from 01/01/2023 10:AM to 01/02/2023 1:00PM</span></p> </span>
                 <br />

              <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">PRIMARY</p></span>
                 <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">IN I TO IV <span style="Margin-left:280px;">Start from 01/01/2023 10:AM to 01/02/2023 1:00PM</span></p> </span>
                 <br />

               <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">SECONDARY</p></span>
                 <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">IN V TO X <span style="Margin-left:280px;">Start from 01/01/2023 10:AM to 01/02/2023 1:00PM</span></p> </span>
                 <br />

               <%--  <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">BACHLOR OF SCIENCE</p></span>
                 <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">IN COMPUTER SCIENCE-SEM 1 <span style="Margin-left:150px;">Start from 06/08/2021 10:AM to 31/08/2021 1:00PM</span></p> </span>
                 <br />
                 <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">BACHLOR OF SCIENCE</p></span>
                 <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">INFORMATION TECHNOLOGY-SEM 1 <span style="Margin-left:110px;"> Start from 06/08/2021 10:AM to 31/08/2021 1:00PM</span></p></span>
                <br />
                <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">BACHLOR OF COMMERCE</p></span>
                 <span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">IN MANAGEMENT STUDIES-SEM 1 <span style="Margin-left:130px;">Start from 06/08/2021 10:AM to 31/08/2021 1:00PM</span></p></span>

                   </div>--%>
                   

        <%-- <h2><span style=" font-family:Book Antiqua; color:Red; width:50%;"> &nbsp;&nbsp;<b>DEMO SCHOOL <br /><span>  MAHAKALI ANDHERI EAST MUMBAI 400093 </span></b></h2></span>--%>
     </div>
	
	  </nav>
          


			<div style="padding-top: 20px;padding: 20px;width: 434px;" class="wrap-login100 p-l-55 p-r-55 p-t-65 p-b-54">
			
					<span style="padding-bottom: 9px;" class="login100-form-title p-b-49">
						Login
					</span>

					<div class="wrap-input100 validate-input m-b-23" data-validate = "Username is reauired">
						<span style="    color: grey;" class="label-input100"><span style="color:Red;">*</span>Enter Registered User Name e.g. Anil</span>
						<input class="input100" id="txtUserName" type="text" placeholder="Username"  required />
						<span class="focus-input100" data-symbol="&#xf206;"></span>
					</div>

					<div class="wrap-input100 validate-input" data-validate="Password is required">
						 <span style="    color: grey;" class="label-input100"><span style="color:Red;">*</span>Enter Password</span>
						<input class="input100" id="txtPassword" type="password" placeholder="Password" maxlength="10"  required />
						<span class="focus-input100" data-symbol="&#xf190;"></span>
					</div>
					
					<div class="text-right p-t-8 p-b-31"  style="padding-bottom: 13px">
						<%--<a href="ForgotPassword.aspx">
							Forgot password?
						</a>--%>
					</div>
					
					<div class="container-login100-form-btn">
						<div class="wrap-login100-form-btn">
							<div class="login100-form-bgbtn"></div>
						<%--	<button class="login100-form-btn">
								Login
							</button>--%>
                             <button type="button" class="login100-form-btn"  id="Button3" onclick="return fnRequiredLogin();">Login</button>
						</div>
					</div>

					<div style="padding-top: 10px;" class="flex-col-c p-t-155">
						<span class="txt1">
							Or Register For New User &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
							<span class="txt1"><a href="register.aspx" style=" color:Blue;" class="txt2">
							Register
						</a></span> </span>
					</div>
                    <div style=" padding-top: 15px; font-size: 10pt;">   
                    
                   <%-- <a href="register.aspx" style=" color:Blue;padding-top: 10px; color:#0998a0;" class="flex-col-c p-t-155">
							<B>FOR INSTITUDE LOGIN</B>
						</a>--%>
                        <div style=" padding-top: 15px; font-size: 10pt;">   Acadmic Year: <span id="spanacadmicYear"> </span>   &emsp;&emsp;&emsp;&emsp; Powered By: <span style=" font-weight:bold;color:blue;">E</span><span style="font-weight:bold;color:blue;">dusoft</span><span style="font-weight:bold;color:orange;">ERP</span>   </div>
			</div>

            <div style=" padding-right:14px; display:none;">
 <select id="ddlUser" style="width:141px; height:38px;" >
                    <option value="1" selected>SCHOOL TEAM</option>
                    <option value="2">PARENT</option>
                   <%-- <option value="4">PARENT</option>--%>
                </select>
</div>

		</div>
	</div>
	

	<div id="dropDownSelect1"></div>
    </div>
    </form>
</body>
<!--===============================================================================================-->
	<script src="vendor/jquery/jquery-3.2.1.min.js"></script>
<!--===============================================================================================-->
	<script src="vendor/animsition/js/animsition.min.js"></script>
<!--===============================================================================================-->
	<script src="vendor/bootstrap/js/popper.js"></script>
	<script src="vendor/bootstrap/js/bootstrap.min.js"></script>
<!--===============================================================================================-->
	<script src="vendor/select2/select2.min.js"></script>
<!--===============================================================================================-->
	<script src="vendor/daterangepicker/moment.min.js"></script>
	<script src="vendor/daterangepicker/daterangepicker.js"></script>
<!--===============================================================================================-->
	<script src="vendor/countdowntime/countdowntime.js"></script>
<!--===============================================================================================-->
	<script src="js/main.js"></script>
</html>
