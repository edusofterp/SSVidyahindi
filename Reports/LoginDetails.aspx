<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LoginDetails.aspx.cs" Inherits="Reports_LoginDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


  <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
              
            $('#wait').hide();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
          
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
           // document.getElementById("fndisplay").disabled = true;
            $('#btnview').attr('disabled', 'disabled');

            $("#txtstartdate").blur(function () {
                if ($("#txtstartdate")[0].value == "") {
                    jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                        $("#txtstartdate").focus();
                    });
                }
                else {
                    return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
                }
            });
            $("#txtenddate").blur(function () {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                    }
                }
            });
            $("#txtstartdate").focus();
        });
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        $(FieldName).focus();
                    });
                }
            }
        }




        function fngetLogindetails() {
            debugger;
            $.ajax({
                type: "post",
                url: "LoginDetails.aspx/getLogindetails",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#datatablelogin', msg);
                                document.getElementById("btnview").disabled = false;
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {

                                });
                            }
                        }
                    }

                },
                error: function (msg) {
                    alert(msg.d);
                   
                }

            });
        }


        function addTableRow(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd' style=background-color:#E5E4E2;>";
                    else
                        tds = "<tr class='even' style=backgruond-color:#FFFFFF;>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += count-1;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;' align='center'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
//                            case 2:
//                                tds += "<td style='width:10%;' align='center'>";
//                                tds += msg.d[z].Name;
//                                tds += "</td>";
//                                break;
                            case 2:
                                tds += "<td style='width:20%;' align='center'>";
                                tds += msg.d[z].Status;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;' align='center'>";
                                tds += msg.d[z].StartTime;
                                tds += "</td>";
                                break;
//                            case 4:
//                                tds += "<td style='width:20%;' align='center'>";
//                                tds += msg.d[z].EndTime;
//                                tds += "</td>";
//                                break;
//                            case 5:
//                                tds += "<td style='width:20%;' align='center'>";
//                                tds += msg.d[z].DanceType;
//                                tds += "</td>";
//                                break;




                        }


                    }


                    tds += '</tr>';
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
        }


        function fndisplay() {
            debugger;
            $.ajax({
                type: "post",
                url: "LoginDetails.aspx/viewfile",

                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    window.open('../Reports/ReportViewer.aspx?filename=Logindetails.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (msg) {

                }

            });

        }



        </script>
<input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Administrator >> Login Details </span>
    <div class="header" style="padding-left: 38%; background-color: #060613">
    </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
             <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetLogindetails();" />
                    <input class="button" id="btnview" value="Display File" type="button" 
                        onclick="fndisplay();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
             <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
       

        <table id="datatablelogin" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="9" style="background-color: #D6E5F5;">
                    <strong>LOGIN DETAILS</strong>
                </td>
            </tr>
            <tr>
       <td style="width: 7%; text-align: center; color: blue; font-weight: 900;">
                    <b>Sr No</b>
                </td>
           <%--      <td style="width: 7%; text-align: center;">
                    <b>User ID</b>
                </td>--%>
                <td style="width: 13%; text-align: center; color: blue; font-weight: 900;">
                    <b>User Name</b>
                </td>
                 <%-- <td style="width: 20%; text-align: center; color: blue; font-weight: 900;">
                    <b>Group Name</b>
                </td>--%>

                <td style="width: 15%; text-align: center; color: blue; font-weight: 900;">
                    <b>IP Address</b>
                </td>
                <td style="width: 15%; text-align: center; color: blue; font-weight: 900;">
                    <b>Login Time</b>
                </td>
                  <%-- <td style="width: 15%; text-align: center; color: blue; font-weight: 900;">
                    <b>Logout Time</b>
                </td>
                       <td style="width: 15%; text-align: center; color: blue; font-weight: 900;">
                    <b>Time Spend(Minutes)</b>
                </td>--%>
                 </tr>
        </table>
        </div>
        <br />
         

      <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>







</asp:Content>

