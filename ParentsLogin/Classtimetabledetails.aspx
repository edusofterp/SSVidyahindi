<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="Classtimetabledetails.aspx.cs" Inherits="ParentsLogin_Classtimetabledetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="../App_Themes/navmenu.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../App_Themes/jquery-ui-1.8.9.custom.css" />
    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />
    <link rel="SHORTCUT ICON" href="../signumlogo.ico" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="../css/jquery-ui-1.9.2.custom.min.css" rel="stylesheet" type="text/css">
    </link>
    <script type="text/javascript" src="../Javascript/json2.js"></script>
    <script src="../Javascript/jquery-1.7.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <%--<script src="../js/bootstrap-datepicker.js" type="text/javascript"></script>--%>
    <script src="../Javascript/bootstrap.min.js" type="text/javascript"></script>
    <link href="../Javascript/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            fngettabledetails();
           // getdetails();

        });
        function fngettabledetails() {
            debugger;
            $.ajax({
                type: "POST",
                url: "Classtimetabledetails.aspx/fngettimetabledetails",
                contentType: "application/json;charset=utf-8",
                data: "{}",
                success: function (msg) {
                    $('#table4').html('');
                    if (msg != null && msg != "null" && msg != "") {
                        if (msg.d != null && msg.d != "null" && msg.d != "") {
                            var tds = "";
                            tds += "<tr> <td style='font-weight:bold'> Sr.No. </td> <td style='font-weight:bold'> TIME </td>"; //
                            for (var i = 0; i < msg.d.length; i++) {
                                tds += "<td style='font-weight:bold' align=center>" + msg.d[i].Datenew + " </td>";
                               


                            }
                            var ai = 1;
                            
                            tds += "</tr> <tr> <td style='font-weight:bold; padding-left:20px '>" + ai++ + "</td> <td style='font-weight:bold'>" + msg.d[0].Confirm + "</td>";
                            for (var i = 0; i < msg.d.length; i++) {
                                
                                if (msg.d[i].N != "") {
                                    tds += "<td style='font-weight:bold'>" + msg.d[i].subject5 + " <br> <span style=font-size:13px;>(" + msg.d[i].N  + ")</span> </td>";

                                }
                                else {
                                    tds += "<td style='font-weight:bold'>" + msg.d[i].subject5 + "</td>";
                                }
                                



                            }

                            tds += "</tr> <tr> <td style='font-weight:bold; padding-left:20px'>" + ai++ + "</td> <td style='font-weight:bold'>" + msg.d[0].HandicapId + "</td>";
                            for (var i = 0; i < msg.d.length; i++) {
                                
                                if (msg.d[i].P != "") {
                                    tds += "<td style='font-weight:bold'>" + msg.d[i].subject6+" <span style=font-size:13px;>(" + msg.d[i].P + ")</span> </td>";

                                }
                                else {
                                    tds += "<td style='font-weight:bold'>" + msg.d[i].subject6 + "</td>";
                                }



                            }
                            tds += "</tr> <tr> <td style='font-weight:bold; padding-left:20px'>" + ai++ + "</td> <td style='font-weight:bold'>" + msg.d[0].subject1 + "</td>";
                            for (var i = 0; i < msg.d.length; i++) {
                                
                                if (msg.d[i].Q != "") {
                                    tds += "<td style='font-weight:bold'>" + msg.d[i].subject7 + " <br> <span style=font-size:13px;>(" + msg.d[i].Q + ")</span> </td>";

                                }
                                else {
                                    tds += "<td style='font-weight:bold'>" + msg.d[i].subject7 + "</td>";
                                }



                            }
                            tds += "</tr> <tr> <td style='font-weight:bold; padding-left:20px'>" + ai++ + "</td> <td style='font-weight:bold'>" + msg.d[0].subject2 + "</td>";
                            for (var i = 0; i < msg.d.length; i++) {
                                
                                if (msg.d[i].R != "") {
                                    tds += "<td style='font-weight:bold'>" + msg.d[i].subject8 +" <br> <span style=font-size:13px;>(" + msg.d[i].R + ")</span> </td>";

                                }
                                else {
                                    tds += "<td style='font-weight:bold'>" + msg.d[i].subject8 + "</td>";
                                }



                            }
                            tds += "</tr> <tr> <td style='font-weight:bold; padding-left:20px'>" + ai++ + "</td> <td style='font-weight:bold'>" + msg.d[0].subject3 + "</td>"; //subject3
                            for (var i = 0; i < msg.d.length; i++) {
                                
                                if (msg.d[i].L != "") {
                                    tds += "<td style='font-weight:bold'>" + msg.d[i].subject9 + " <br> <span style=font-size:13px;>(" + msg.d[i].L + ")</span> </td>";

                                }
                                else {
                                    tds += "<td style='font-weight:bold'>" + msg.d[i].subject9 + "</td>";
                                }



                            }
                            tds += "</tr> <tr> <td style='font-weight:bold; padding-left:20px'>" + ai + "</td> <td style='font-weight:bold'>" + msg.d[0].subject4 + "</td>";
                            for (var i = 0; i < msg.d.length; i++) {
                                
                                if (msg.d[i].K != "") {
                                    tds += "<td style='font-weight:bold'>" + msg.d[i].subject10 + " <br> <span style=font-size:13px;>(" + msg.d[i].K + ")</span> </td>";

                                }
                                else {
                                    tds += "<td style='font-weight:bold'>" + msg.d[i].subject10 + "</td>";
                                }


                            }
                            tds += "</tr>";
                            $('#table4').append(tds);
                        }

                    }
                    
                },
                error: function (msg) {

            }

            });
        }
        function getdetails() {
            $.ajax({
                type: "POST",
                url: "Classtimetabledetails.aspx/details",
                contentType: "application/json;charset=utf-8",
                data: "{}",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null && msg.d != "") {
                            $("#Bbatch").children('option').remove();
                            $("#Bclass").children('option').remove();
                            $("#Bdivision").children('option').remove();
                            $("#Bacadmic").children('option').remove();
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#Bbatch").append("<option>" + msg.d[i].BatchCode + "</option>");
                                $("#Bclass").append("<option>" + msg.d[i].Classname + "</option>");
                                $("#Bdivision").append("<option>" + msg.d[i].Division + "</option>");
                                $("#Bacadmic").append("<option>" + msg.d[i].Acadmicyear + "</option>");
                            }
                        }
                    }
                    else {
                        jAlert('Record not available','Information Message');
                    }
                },
                error: function (msg) {
                    jAlert('Record not available', 'Information Message');
                }
            });
        }

        function createfile() {
            $.ajax({
                type: "POST",
                url: "Classtimetabledetails.aspx/fncreatefile",
                contentType: "application/json; charset=utf-8",
                data: "{batch:'" + $('#Bbatch option:selected').text() + "',clas:'" + $('#Bclass option:selected').text() + "',division:'" + $('#Bdivision option:selected').text() + "'}",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null && msg.d != "") {
                            if (msg.d == "Success") {
                                jAlert('File Created.', 'Information Message', function (r) {
                                    window.open('../reports/ReportViewer.aspx?FileName=logintimetable.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                                });
                            }                           
                        }
                    }
                    else {
                        jAlert('No Record Found', 'Information Message', function (r) {

                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error while creating file', 'Error Message', function (r) {
                        $('#Button1').focus();
                    });
                }
            });
        }
    </script>
    <div class="form">
    <table style="width: 100%;">
        <BR />
            <tr align="left">
                <td align="left" class="header">
                   &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; Class TimeTable
                </td>
            </tr>
        </table>
         <table class="table table-condensed table-bordered data-table"  id="table4" align="center"  style="font-size:14.0pt; font-family:Book Antiqua; width:100%; background:white;" >
             </table>
 
        <table class="table table-condensed table-bordered data-table" style="width: 60%; display:none;" id="table3" align="center" >
            <tr style="display:none">
                <td class="text-right">
                    <label for="Bbatch">
                        Section</label>
                    &nbsp;&nbsp;
                </td>
                <td>
                    <select id="Bbatch" class="text-uppercase form-cotrol input-sm ddlbox" disabled="disabled">
                        <option>select</option>
                    </select>
                </td>
                <td class="text-right">
                    <label for="Bclass">
                        Standard&nbsp;&nbsp;</label>
                </td>
                <td>
                    <select id="Bclass" class="text-uppercase form-cotrol input-sm ddlbox" disabled="disabled">
                        <option>select</option>
                    </select>
                </td>
            </tr>
            <tr style="display:none">
                <td class="text-right">
                    <label for="Bdivision">
                        Division&nbsp;&nbsp;</label>
                </td>
                <td>
                    <select id="Bdivision" class="text-uppercase form-cotrol input-sm ddlbox" disabled="disabled">
                        <option>select</option>
                    </select>
                </td>
                <td class="text-right">
                    <label for="Bacadmic">
                        Acadmic Year
                    </label>
                </td>
                <td>
                    <select id="Bacadmic" class="text-uppercase form-cotrol input-sm ddlbox" disabled="disabled">
                        <option>select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <button type="button" class="text-uppercase btn btn-primary btn-md" id="Button4"
                        onclick="createfile();">
                        Download</button>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
