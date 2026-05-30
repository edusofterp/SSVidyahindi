<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="SummaryReportsnew.aspx.cs" Inherits="Reports_SummaryReportsnew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#wait').hide();
            fngetbatchcode("1");
            $('#txtstartdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtendate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $("#txtstartdate")[0].value = fngetDate();
            $("#txtendate")[0].value = fngetDate();


            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        //                        fngetStudentCode($('#txtstudent')[0].value);
                    }
                }
            });
        });

        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }
            catch (e) {
                alert(e);
            }
        }

        function fngetdata() {
            deleteRow('searchnew');
            debugger;
            $.ajax({
                type: "POST",
                url: "SummaryReportsnew.aspx/feedetails",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtendate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json;charset=utf-8",
                datatype: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        $('#searchnew').show();
                        AddTableRow('#searchnew', msg);

                    }
                },
                error: function (msg) {
                    alert(msg.d);
                }
            });
        }

        function fngetsummary() { // btnsubmit
            //$('#btnsubmit').attr('disabled', 'disabled');
            debugger;
            $('#wait').show();
           //--- deleteRow('searchnew');
           
            $.ajax({
                type: "POST",
                url: "SummaryReportsnew.aspx/summaryfeedetails",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtendate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json;charset=utf-8",
                datatype: "json",
                success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                  
                        debugger;
                        $('#searchnew').show();
                        AddTableRow('#searchnew', msg);
                        $('#wait').hide();
                    }
                    else {
                        jAlert('Record Not Found', 'Information Message', function (r) {
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#wait').hide();
                }
            });
        }


        //search Table



        function AddTableRow(jQtable, msg) {
            debugger

            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;

                    if (msg.d[z].BranchName == "True") {
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'  style='color:red;'>";
                        else
                            tds = "<tr class='even'  style='color:red;'>";
                    }
                    else {
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";
                    }
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:2%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;                                                
                            case 1:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
//                                if (msg.d[z].BranchName == "True") {
//                                    tds += "<td style='width:15%; text-transform: uppercase;'align='left' >";
//                                    tds += msg.d[z].Name + " (Cancelled)";
//                                    tds += "</td>";
//                                }
//                                else {
//                                    tds += "<td style='width:15%; text-transform: uppercase;'align='left' >";
//                                    tds += msg.d[z].Name;
//                                    tds += "</td>";
                                //                                }
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].BranchName;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].GrandAdmission + ".00";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].GrandTuition + ".00";
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].ElectronicFee + ".00";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].GrandTermII + ".00";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].LateFee + ".00";
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Acadmicyear;
                                tds += "</td>";
                                break;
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

            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    debugger;
                    switch (i) {
                        case 4:
                            tds += "<td colspan='5' align='right'><b>TOTAL</b>";
                            tds += "</td>";
                            break;

                        case 5:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].AdmissionFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].monthfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].TermFee1) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 8:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].TermFee2) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 9:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].PaidFeeNEW) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTotalFee) + ".00</b>";
                            tds += "</td>";
                            break;   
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



        function showdownload() {

            $('#wait').show();
            debugger;
            window.location = 'SummaryReportsnew.aspx?Heading=Summary Reports&Name=Summery Report';

            $('#wait').hide();
        }
        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "SummaryReportsnew.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                datatype: "json",
                success: function () {
                    window.open('ReportViewer.aspx?filename=SummaryReports.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                },
                error: function () {
                }

            });
        }

        function ShowmodalsummaryBox() {
            $('#wait').show();
            debugger;
            $.ajax({
                type: "POST",
                url: "SummaryReportsnew.aspx/SummerViewFile",
                contentType: "application/json;charset=utf-8",
                datatype: "json",
                success: function () {
                    window.open('ReportViewer.aspx?filename=SummaryReports.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    $('#wait').hide();
                }

            });
        }
        function fnclear() {
            $('#txtstartdate')[0].value = "";
            $('#txtendate')[0].value = "";
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#txtstudent')[0].value = "";
        }


   



    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        <%-- Reports >> Summary Reports</span>--%>
         Reports >> Audits Report</span>
    <div class="form">
        <table class="data-table" style="width: 100%" id="table1">           
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    start Date
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 145px">
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date
                </td>
                <td align="left">
                    <input id="txtendate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 145px">
                </td>
            </tr>
            <tr  style="display: none;">
                <td class="Label" align="right" style="width: 30%;"  >
                    Section
                </td>
                <td style="width: 10%;"  >
                    <select id="ddlbatch" style="width: 145px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Standard
                </td>
                <td align="left">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr  style="display: none;">
                <td class="Label" align="right" style="width: 30%;">
                    Division
                </td>
                <td style="width: 10%;">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Student Code
                </td>
                <td align="left">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" style="width: 145px" />
                </td>
            </tr>
            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetsummary()" />
                    <%--<input class="button" id="btnview" value="Display" type="button" onclick="ShowmodalsummaryBox();" />--%>
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="showdownload();" />
                    <input type="button" value="Clear" class="button" id="btnclear" onclick="window.location = '../Reports/SummaryReportsnew.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
        
        <div style="font-size: small; width: auto; height: auto; overflow: scroll;">
        <table id="searchnew" class="data-table" style="width: 100%;">
            <tr>
                <td align='center' style="color: blue;">
                    Sr.No
                </td>
                <td align='center' style="color: blue;">
                    Date
                </td>
                <td align='center' style="color: blue;">
                    Name
                </td>
                <td align='center' style="color: blue;">
                   Std/Div
                </td> 
                <td align='center' style="color: blue;">
                    Receipt No
                </td>                 
                <td align='center' style="color: blue;">
                    Admission
                </td>
                <td align='center' style="color: blue;">
                    Tuition
                </td>
                <td align='center' style="color: blue;">
                    Term-I
                </td>
                <td align='center' style="color: blue;">
                    Term-II
                </td>                
                <td align='center' style="color: blue;">
                    LateFee
                </td>                               
                <td align='center' style="color: blue;">
                    Total
                </td>
                <td align='center' style="color: blue;">
                    Year
                </td>
            </tr>
        </table>
        </div>
    </div>

      <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>
