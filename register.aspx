<%@ Page Language="C#" AutoEventWireup="true" CodeFile="register.aspx.cs" Inherits="register" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <title>Register</title>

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


	<meta charset="UTF-8">
	<meta name="viewport" content="width=device-width, initial-scale=1"/>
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
    <script src='https://kit.fontawesome.com/a076d05399.js' crossorigin='anonymous'></script>
<!--===============================================================================================-->


 <script language="javascript" type="text/javascript">

     $('#wait').hide();
     $(document).ready(function () {
         BindAcadmicyear();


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

     function BindAcadmicyear() {
         debugger;
         $.ajax
            ({
                type: "POST",

                url: "register.aspx/BindAcadmicyear",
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
         if (LTrim(RTrim($('#txtUserName')[0].value)) == '') {
             jAlert('Please enter user name', 'Information Message', function (r) {
                 $("#txtUserName")[0].value = "";
                 $('#txtUserName').focus();
                 Isvalid = false;
             });
             return
         }
         else if (LTrim(RTrim($('#txtmobile')[0].value)) == '') {
             jAlert('Please enter password', 'Information Message', function (r) {
                 $("#txtmobile")[0].value = "";
                 $('#txtmobile').focus();
                 Isvalid = false;
             });
             return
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

             jAlert('Passwords do not match.', 'Information Message', function (r) {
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

                url: "register.aspx/registernew",
                data: "{UserName:'" + $('#txtUserName')[0].value + "',mobile:'" + $('#txtmobile')[0].value + "',StudentPassword:'" + $('#txtpass')[0].value + "',RePassword:'" + $('#txtrepass')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //if (msg.d == "10") {
                    //    debugger;
                    //    fnmodalsuccess();
                    //    
                    //}
                    if (msg.d != "20") {
                        debugger;
                        
                        var moti = msg.d.split(' ');
                        jAlert('Register Successfully<br/> UserName is "' + moti[0] + '"<br/> Password is "' + moti[1] + '" ', 'Information Message', function (r) {
                            location.href = "login.aspx";
                            Clear();
                        });
                        //$('#wait').hide();
                        //fnmodalsuccess();
                        $('#wait').hide();
                        
                    }                
                    if (msg.d == "20") {
                        debugger;
                        fnmodalfail();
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

        function fnmodalsuccess() {
            debugger;
            var modal = document.getElementById('myModal');

            var span = document.getElementsByClassName("close")[0];
            modal.style.display = "block";

            span.onclick = function () {
                modal.style.display = "none";
                location.href = "login.aspx";
            }
        }

        function fnmodalfail() {
            debugger;

            var modal1 = document.getElementById('myModal1');

            var span1 = document.getElementsByClassName("close1")[0];
            modal1.style.display = "block";

            span1.onclick = function () {
                modal1.style.display = "none";
                location.href = "register.aspx";
            }
        }

     

        function LTrim(value) {
            var re = /\s*((\S+\s*)*)/;
            return value.replace(re, "$1");
        }

        window.onclick = function (event) {
            if (event.target == modal) {
                modal.style.display = "none";
            }
        }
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


 <style>
     .modal {
  display: none; /* Hidden by default */
  position: fixed; /* Stay in place */
  z-index: 1; /* Sit on top */
  padding-top: 200px; /* Location of the box */
  left: 0;
  top: 0;
  width: 100%; /* Full width */
  height: 100%; /* Full height */
  overflow: auto; /* Enable scroll if needed */
  background-color: rgb(0,0,0); /* Fallback color */
  background-color: rgba(0,0,0,0.4); /* Black w/ opacity */
}

/* Modal Content */
.modal-content {
  background-color: #fefefe;
  margin: auto;
  padding: 20px;
  border: 1px solid #888;
  width: 37%;
  height:160px;
}



    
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
    <div class="limiter">
		<div class="container-login100"  style="background-image: url('images/bg-01.jpg');">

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

                 <%--<span style="font-family:Book Antiqua;color:white;font-weight:bold;"> <p style="color:white;   ">BACHLOR OF SCIENCE</p></span>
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
          

      <div>
			<div class="wrap-login100 p-l-55 p-r-55 p-t-65 p-b-54" style="padding: 15px;padding-bottom: 20px;width: 441px;">

					<span style="    margin-bottom: -40px;font-size: 28px;" class="login100-form-title p-b-49">
						Register
					</span>

					<div class="wrap-input100 validate-input m-b-23" data-validate = "Username is reauired" style="margin-bottom: 0px;">
							 <span style="    color: grey;" class="label-input100"><span style="color:Red;">*</span>Enter Applicant First Name e.g. Anil</span>
						<input class="input100" id="txtUserName" type="text" placeholder="Username"  onKeyPress="return ValidateAlpha2(event);" style="height: 35px;"  required />
						<span class="focus-input100" data-symbol="&#xf206;"></span>
					</div>

                    	<div class="wrap-input100 validate-input m-b-23" data-validate = "Username is reauired" style="margin-bottom: 0px;">
						 <span style="    color: grey;" class="label-input100"><span style="color:Red;">*</span>Enter Mobile Number</span>
						<input class="input100" id="txtmobile" type="text" placeholder="Mobile No" maxlength="10"  onkeypress="return isNumber(event)" style="height: 35px;"   required />
						<span class="focus-input100" data-symbol="&#xf3cd;"></span>
					</div>


                    <div class="wrap-input100 validate-input m-b-23" data-validate = "Username is reauired" style="margin-bottom: 0px;">
						 <span style="color: grey;" class="label-input100"><span style="color:Red;">*</span>Enter Password</span>
						<input class="input100" id="txtpass" type="password" placeholder="Password" maxlength="10" style="height: 35px;"   required />
                        <span class="focus-input100" data-symbol="&#xf190;"></span>
					</div>


                   <div class="wrap-input100 validate-input m-b-23" data-validate = "Username is reauired" style="margin-bottom: 5px;">
						<span style="color: grey;" class="label-input100"><span style="color:Red;">*</span>Re-Enter Password</span>
						<input class="input100" id="txtrepass" type="password" placeholder="Re-Password" maxlength="10" style="height: 35px;"   required />
                        <span class="focus-input100" data-symbol="&#xf190;"></span>
					</div>


                   <div class="wrap-input100 validate-input m-b-23" style="margin-bottom: 10px;" >
					<span style="  font-size: 10pt; color: grey;" class="label-input100"><span Style=" color:Red;">Note:</span>Mobile No. will be used for future communication.Put the right mobile number & password below 8,characters.</span>
					</div>


					<%--<div class="wrap-input100 validate-input" data-validate="Password is required">
						<span class="label-input100">Password</span>
						<input class="input100" id="txtPassword" type="password" placeholder="PASSWORD" style="width: 340px; text-align: center;" class="form-control input-lg" required />
						<span class="focus-input100" data-symbol="&#xf190;"></span>
					</div>--%>
					
					<div class="text-right p-t-8 p-b-31" style=" display:none;">
						<a href="#">
							Forgot password?
						</a>
					</div>
					
					<div class="container-login100-form-btn">
						<div class="wrap-login100-form-btn">
							<div class="login100-form-bgbtn"></div>
						<%--	<button class="login100-form-btn">
								Login
							</button>--%>
                             <button type="button" class="login100-form-btn"  style="height: 40px;" id="Button3" onclick="return fnRequiredRegister();">Register</button>
						</div>
					</div>
                        
					<div  class="flex-col-c">
						<span class="txt1 p-b-17" style="margin-bottom: -21px;" >
							Already Registered? 
						</span>
						<a href="login.aspx" style="color:blue" class="txt2">
							Login
						</a>
					</div>
				<div style=" padding-top: 15px; font-size: 10pt;">   Acadmic Year: <span id="spanacadmicYear"> </span>   &emsp;&emsp;&emsp;&emsp; Powered By: <span style=" font-weight:bold;color:blue;">E</span><span style="font-weight:bold;color:blue;">dusoft</span><span style="font-weight:bold;color:orange;">ERP</span>   </div>
				
			</div>
            </div>

            </div>

		</div>


    <div id="myModal" class="modal">

  <!-- Modal content -->
  <div style="text-align:center;" class="modal-content">
    <%--<span class="close">&times;</span>--%>
      <img style='width: 40px;    height: 30px;  margin-left:211px;' src="Images/download2.png"/> 

    <center> <p style=" text-align: center;"><b>Congrats!</b></p></center>
    <p>Login Details Are send to Your Registerd Mobile Number,please Check the Message and Proceed for Login.</p>
    <br />
    <div style="align-self:center;">
    <button type="button" class="close btn btn-danger">OK</button>
    </div>
  </div>
  

</div>


  <div id="myModal1" class="modal">

  <!-- Modal content -->
  <div class="modal-content">
    <%--<span class="close">&times;</span>--%>
    <p>Your  Mobile Number is already Registered,please Check your Number and Try again.</p>
    <br />
    <div style="align-self:center;">
    <button type="button" class="close1 btn btn-danger">OK</button>
    </div>
  </div>
  

</div>
	

	<div id="dropDownSelect1"></div>
  
    </form>
</body>
<!--===============================================================================================-->
	<script src="vendor/jquery/jquery-3.2.1.min.js" type="text/javascript"></script>
<!--===============================================================================================-->
	<script src="vendor/animsition/js/animsition.min.js" type="text/javascript"></script>
<!--===============================================================================================-->
	<script src="vendor/bootstrap/js/popper.js" type="text/javascript"></script>
	<script src="vendor/bootstrap/js/bootstrap.min.js" type="text/javascript"></script>
<!--===============================================================================================-->
	<script src="vendor/select2/select2.min.js" type="text/javascript"></script>
<!--===============================================================================================-->
	<script src="vendor/daterangepicker/moment.min.js" type="text/javascript"></script>
	<script src="vendor/daterangepicker/daterangepicker.js" type="text/javascript"></script>
<!--===============================================================================================-->
	<script src="vendor/countdowntime/countdowntime.js" type="text/javascript"></script>

	<script src="js/main.js" type="text/javascript"></script>
<!--===============================================================================================-->

    <div align="center" id="wait" style="display: none;">
            <div style="text-align: center; width:31%; vertical-align: middle; font-family: Verdana; color: Blue;
                position: absolute; top: 30%; height:35%; left: 56%; margin-left: 103px; font-size: small;
                background-color: #fefefe" id="dvProgress" runat="server">
               <img src="../images/loading1.gif" style="vertical-align: middle" alt="Processing" />
            </div>
        </div>



</html>
