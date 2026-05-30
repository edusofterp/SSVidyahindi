<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="MISCELLANEOUS NEW.aspx.cs" Inherits="Entry_MISCELLANEOUS_NEW" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
       <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
        <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
     <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <%--<script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>--%>
    <style>
        .ui-datepicker
        {
            font-size: 10pt !important;
           
        }
        .ui-corner-all
        {
           
            padding: 0px;
            margin: 0px;
        }
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
        #g24
        {
            color: Navy;
        }
         .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
    <%--    ===============================================javascript===========================================================--%>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            window.onload = function () {

                document.getElementById("btnview").disabled = true;
            }
            $("#Autotable").hide();
          
            $('#txtchequedate')[0].value = fngetDate();
            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtapplicant').focus();
            $('#txtdate')[0].value = fngetDate();
            $('#txtapplicant').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtapplicant')[0].value == "") {
                        jAlert('Please enter student code', 'Information Message', function (r) {
                            $('#txtapplicant').focus();
                        });
                        return;
                    }
                    else {
                        if ($('#txtapplicant')[0].value.length < 5) {
                            if ($('input[name="Chknewupdate"]:checked').val() == "1")
                                fngetdataOnStudentCodeEnter();
                        }
                    }
                }
            });
            $('#txtapplicant').bind('keyup', function (e) {
                if ($('#txtapplicant')[0].value != "") {
                    if ($('#txtapplicant')[0].value.length == 10) {
                        var key = e.which;
                        if (key == 13) {
                            fnGetStudentRef();
                        }
                    }
                    else if ($('#txtapplicant')[0].value.length >= 1 && $('#txtapplicant')[0].value.length < 6) {
                        fngetStudentCode($('#txtapplicant'));
                    }
                }

            });
            function fnGetStudentRef() {
                debugger;

                $.ajax({
                    type: "POST",
                    url: "MISCELLANEOUS NEW.aspx/GetStudentCodeFromRef",
                    data: "{RefNO:'" + $("#txtapplicant")[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "-10") {
                            jAlert('Record Not Found', 'ERROR MESSAGE', function (r) {
                            });
                        }
                        else {
                            var studentcode = msg.d;
                            $('#txtapplicant')[0].value = studentcode;
                            fngetdataOnStudentCodeEnter();
                        }
                    },
                    error: function (msg) {
                    }
                });

            }

            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
        });


        function OnRadioClick(control) {
            $("#btnsubmit").attr("disabled", false);

            $("#hiddenID")[0].value = "0";

            if (control.value == "1") {
                $("#Autotable").hide();
                $("#table2").show();
                $("#btnsubmit")[0].value = "SUBMIT";
            }
            else {
                $("#Autotable").show();
                $("#table2").hide();
                $("#btnsubmit")[0].value = "UPDATE";
                fnGetAllAuthor();
              
            }
        }
        function fngetdataOnStudentCodeEnter() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{student:'" + $('#txtapplicant')[0].value + "'}",
                url: "MISCELLANEOUS NEW.aspx/GetdetailsOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#txtsurname')[0].value = msg.d[0].SurName;
                                $('#txtname')[0].value = msg.d[0].Name;
                                $('#txtfathername')[0].value = msg.d[0].FatherName;
                                $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
                                $('#txtbatchno')[0].value = msg.d[0].BatchCode;
                                $('#ddlclass').children('option').remove();
                                $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");
                                $('#txtdivision')[0].value = msg.d[0].Division;
                                $('#txtrollnumber')[0].value = msg.d[0].RollNumber;

                            }
                        }
                    }
                },
                error: function (msg) {
                }
            });
        }
        function fngetStudentCode(control) {
            $.ajax
		({
		    type: "POST",
		    url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
		    data: "{isCondition:24,surname:'" + $(control)[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        $(control).autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				        var loc_array = ui.item.value.split('|');
				        $(control)[0].value = LTrim(RTrim(loc_array[5]));
				        fngetdataOnStudentCodeEnter();
				        return false;
				    }
				});
		    },
		    error: function (msg) {
		        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
		        });
		        return;
		    }
		});
        }

        function fninsertFormadmission() {
            debugger;
            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code', 'Information Message', function (r) {
                    $('#txtapplicant').focus();
                });
                return;
            }

            $('#btnsubmit').attr('disabled', 'disabled');
            var ListDetails = [
               $('#txtapplicant')[0].value,
               $('#txtgrnumber')[0].value,
               $('#txtbatchno')[0].value,
               $('#txtrollnumber')[0].value,
               $('#txtchequedate')[0].value,
               $('#txtchequeno')[0].value,
               $('#txtbankname')[0].value, //6
               $('#txtbranch')[0].value,
               $('#txtreceiptno')[0].value,
               $('#ddlclass option:selected').text(),
               $('#txtdivision')[0].value, //10
               $('#txtdate')[0].value,
               $('input[name="Chknewupdate"]:checked').val(),

               $('input[name="radiobutton1"]:checked').val()


               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "MISCELLANEOUS NEW.aspx/InsertupdateAdmissionForm",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                debugger;
                                switch ($('input[name=Chknewupdate]:checked').val()) {
                                    case "1":
                                        jAlert('Record details  Inserted.', 'Information Message', function (r) {

                                            $('#btnview').attr('disabled', null);
                                            $('#btnsubmit').attr('disabled', 'disabled');
                                        });
                                        break;
                                    case "2":
                                        jAlert('Record updated.', 'Information Message', function (r) {

                                        });
                                        break;
                                    default:
                                        jAlert('Record not updated.', 'Information Message', function (r) {

                                        });
                                        break;
                                }
                            }
                            else {
                                jAlert('Error occured, please restart the application.', 'Error Message', function (r) {
                                    $('#txtapplicant').focus();
                                });
                                return;

                            }
                        }
                        else {
                            jAlert('Error occured while inserting other fee details', 'Error Message', function (r) {

                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {

                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }


        function fnradiopayment(ratio) {
            debugger;
            if (ratio.value == "1") {
                $('#cheque').hide();
                $('#cash').show();
                $('#txtnotecurrency').show();
                $('#trcon').show();
                $('#dd').hide();
                $('#cc').hide();
                $('#tbbranch').hide();
            }
            else if (ratio.value == "3") {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#txtnotecurrency').hide();
                $('#dd').hide();
                $('#cc').show();
                $('#tbbranch').hide();
            }
            else {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#dd').show();
                $('#cc').hide();
                $('#tbbranch').show();

                $('#txtnotecurrency').hide();
            }
        }



        function fnGetAllAuthor() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "MISCELLANEOUS NEW.aspx/GetAuthorList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "[]") {
                        jAlert("Record Not Found", "Message", function (r) {
                        });
                    }
                    else {
                        $("#Autotable").find("tbody").empty();
                        var data = JSON.parse(msg.d);
                        $.each(data, function (index, obj) {
                         //   $("#Autotable").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td style='text-align:left;'>" + obj.Name + +obj.Applicant_type + +obj.class_name + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick='Edit(this)' id='" + obj.ID + "_" + obj.Name + "_" + obj.Applicant_type + "_" + obj.class_name + "_" + obj.Division + "_" + obj.Roll_Number + "_" + obj.IDCard + "'  </a></td></tr>");
                            $("#Autotable").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td style='text-align:left;'>" + obj.Name + "</td><td>" + obj.Applicant_type + "</td><td>" + obj.class_name + "</td><td>" + obj.Division + "</td><td>" + obj.Roll_Number + "</td><td>" + obj.IDCard + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick='Edit(this)' id='" + obj.ID + "_" + obj.Name + "_" + obj.Applicant_type + "_" + obj.class_name + "_" + obj.Division + "_" + obj.Roll_Number + "_" + obj.IDCard + "'  </a></td></tr>");
                       
                        });
                    }
                },
                error: function (msg) {
                }
            });
        }


        function Edit(control) {
            debugger;
            var string = control.id.split('_');
            $("#Autotable").hide();
            $("#table2").show();
            $("#hiddenID")[0].value = string[0];
            $("#txtAuthor")[0].value = string[1];
            $("#hidden1")[0].value = string[2];
            $("#ddlclass")[0].value = string[3];
            $("#txtdivision")[0].value = string[4];
            $("#txtrollnumber")[0].value = string[4];
            $("#txtgrnumber")[0].value = string[6];
            
        }
      
    </script>
<%--+++++++++++++++++++++++++++++++++++++++++++++++++++++++++HTML+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++--%>
  <input type="hidden" id="hiddenID" enableviewstate="true" value='0'/>
   <input type="hidden" id="hidden1" enableviewstate="true" value='0'/>
 <div class="header" style="background-color: #D6E5F5; color: #050D14;font-family: Book Antiqua;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="form">
        <table id="table2" class="data-table" style="width: 100%;font-family: Book Antiqua;">
            <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right">
                    Date&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtdate" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td align="left" colspan="4" rowspan="2">
                    <div class="summary-sky-color" style="font-weight: bold; width:80%; font-size: 12px; text-align: center;">
                      <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                     <span style="font-size:medium;"> Enter</span> <span style="color:Green; font-size:medium;"> Student Code </span>   <%--<span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Existing Student Details</span>--%><span style="font-size:medium;"> in </span> <span style="color:Red; font-size:medium;"> Applicant Textbox </span></div>
              
                </td>
            </tr>
            <tr>
                <td align="right" class="col-sm-2">
                    Receipt No&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtreceiptno" style="width: 145px;" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="form-control input-sm" readonly="readonly" value="000" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right">
                    Applicant&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtapplicant" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td align="center" >
                    <input id="txtsurname" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 200px;" class="form-control input-sm"
                        background-color: #FFFFCC;" disabled="disabled" />
                </td>
                <td style="width: 338px" align="center">
                    <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 200px;" class="form-control input-sm"
                        background-color: #FFFFCC;" disabled="disabled" onclick="return Text40_onclick()" />
                </td>
                <td align="center">
                    <input id="txtfathername" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 200px;" class="form-control input-sm"
                        background-color: #FFFFCC;" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right">
                    &nbsp;Batch&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtbatchno" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        disabled="disabled">
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    SurName&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                  Student Name&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    Father Name&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <select id="ddlclass" style="width: 145px;" disabled="disabled" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                   <span> Division&nbsp;<span style="display: inline-block;">
                    <input id="txtdivision" style="width: 145px;" onfocus="DoFocus(this);" class="form-control input-sm" maxlength="1"
                        disabled="disabled" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 253px">
                   <span> Fees&nbsp;<span style="display: inline-block;">
                    <input id="txtgrnumber" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        disabled="disabled" style="background-color: #FFFFCC;" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                   <span> Roll No&nbsp;<span style="display: inline-block;">
                    <input id="txtrollnumber" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        disabled="disabled" /></span></span>
                </td>
            </tr>
          
            <tr style="display:none">
                <td class="col-sm-2" align="right">
                    Total Fee&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txttotalfee" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width: 145px;"
                        alt="int" disabled="disabled" onkeydown="fnNumericvalidation(this);" />
                </td>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Net Fee&nbsp;<span style="display: inline-block;">
                    <input id="txtnetfee" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" style="width: 145px;"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" disabled="disabled" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Fee Paid&nbsp;<span style="display: inline-block;">
                    <input id="txtfeepaid" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" style="width: 145px;"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0.00" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Balance Fee&nbsp;<span style="display: inline-block;">
                    <input id="txtbalance" onfocus="DoFocus(this);" onblur="DoColulationBlur(this);" style="width: 145px;"
                        class="form-control input-sm" disabled="disabled" value="0.00" style="background-color: #FFFFCC;"
                        onkeydown="fnNumericvalidation(this);" /></span></span>
                </td>
                </tr>
                <tr style="display:none">
                    <td style="text-align: center;" colspan="5">
                        <input type="radio" id="rdcash" value="1" name="radiobutton1" onclick="fnradiopayment(this)"
                            checked />CASH&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          
                            <input type="radio" id="rdcheque"
                                value="2" name="radiobutton1" onclick="fnradiopayment(this)" />CHEQUE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
              <input type="radio" id="Radio1" value="3" name="radiobutton1" onclick="fnradiopayment(this)"/>ONLINE
         <%--    </td>   <td class="col-sm-2" align="right" style="width: 270px">--%>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   <input type="checkbox" id="chkdiscount" value="1" name="radiobutton1" onclick="EnableDisableTextBox(this)"/><span>CONCESSION&nbsp;<span style="display: inline-block;">
                         <%--  <input id="Text1" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" style="width: 145px;"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled" />--%>
                    </span></span>
                </td>
            </tr>
          
                 <tr id="cheque" style="display:none;">
                <td id="dd" class="col-sm-2" align="right" style="width: 15%">
                    Cheque/DD No&nbsp;&nbsp;
                </td>
                 <td id="cc" class="col-sm-2" align="right" style="width: 15%">
                    Card No&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtchequeno" style="width: 145px;" onfocus="DoFocus(this);" maxlength="6"
                        onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Cheque Date&nbsp;<span style="display: inline-block;">
                        <input id="txtchequedate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            style="width: 145px;" onkeydown="fnNumericvalidation(this);" maxlength="6" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Bank&nbsp;<span style="display: inline-block;">
                        <input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px" id="tbbranch">
                    <span>Branch&nbsp;<span style="display: inline-block;">
                        <input id="txtbranch" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" /></span></span>
                </td>
            </tr>
             <br />
            <tr>
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertFormadmission();" />
                    <input class="button" id="btnview" value="Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px; display:none" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="window.location='../Entry/OtherFee.aspx'" />
                    <%--<input class="button" id="btnDelete" value="Delete" type="button" onclick="DeleteReceipt();"
                        disabled="disabled" />--%>
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
         <table class="data-table" id="Autotable" style=" font-family:Book Antiqua">
        <thead>
        <tr style="text-align:center; color:Blue;">
        <td>Sr No</td>
        <td>Student Name</td>
         <td>Student Code</td>

        <td>Class</td>
         <td>Division</td>
          <td>Roll Number</td>
           <td>ID Card</td>
        </tr>
        </thead>
        <tbody style="text-align:center;">
        </tbody>
        </table>
    </div>
</asp:Content>



