<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="FeesStructure.aspx.cs" Inherits="Reports_FeesStructure" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript">
    $(document).ready(function () {
        $('#wait').hide();
        $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtdate')[0].value = fngetDate();
        $('#ddlbatch').focus();
        fngetbatchcode("3");

        $('#ddlbatch').bind('change', function () {
            debugger;
            if ($(this).val() != "0") {

                fngetStandard($('#ddlbatch option:selected').text());

            }
        });
    });
    function getfeesstructure() {
        debugger;
        $('#wait').show();
        if ($('#ddlbatch option:selected').val() == "0") {
            jAlert('Please select Section', 'Information Message', function (r) {

            });
            return;
        }
//        if ($('#ddlclass option:selected').val() == "0") {
//            jAlert('Please select standard', 'Information Meaasge', function (r) {

//            });
//            return;
//        }
        $.ajax({
            type: "POST",
            data: "{batch:'" + $('#ddlbatch option:selected').text() + "',standard:'" + $('#ddlclass option:selected').text() + "'}",
            url: "FeesStructure.aspx/GetFees",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg != null) {
                    if (msg.d != null) {
                        if (msg.d.length > 0) {
                            deleteRow('table2');
                            addTableRow('#table2', msg);
                            $('#table2').show();
                            $('#btndisplay').prop('disabled', null);
                            $('#wait').hide();

                        }
                        else {
                            jAlert('Record is not there.', 'Information Message', function (r) {
                                $('#wait').hide();
                            });
                            return;
                        }
                    }
                }

            },
            error: function (msg) {
                alert(msg.d);
                $('#table2').hide();
                $('#txtdate').focus();
                $('#wait').hide();
            }

        });
    }
    function fnclear() {
        fngetbatchcode("3");
        $('#btnsubmit').attr('disabled', false);
        $('#ddlclass').get(0).options.length = 0
        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
        $('#ddlbatch').focus();
        $('#table2').hide();
    }
    function deleteRow(tableID) {
        debugger;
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
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td  align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td  align='left'>";
                            tds += msg.d[z].ClassFor;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td align='right'>";
                            tds += msg.d[z].AdmissionFee+".00";
                            tds += "</td>";
                            break;
                        case 3:
                              tds += "<td align='right'>"; 
                             tds += msg.d[z].GrandPaid + ".00"; 
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td  align='right'>";
                            tds += msg.d[z].TutionFee+".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td align='right'>";
                            tds += msg.d[z].TermFee1+".00";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td align='left'>";
                            tds += msg.d[z].TermFee2+".00";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td align='right'>";
                            tds += msg.d[z].ComputerFee+".00";
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td  align='right'>";
                            tds += msg.d[z].GrandMaterialCharge+".00";
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td  align='right'>";
                            tds += msg.d[z].IDCardFee+".00";
                            tds += "</td>";
                            break;

                        case 10:
                            tds += "<td align='right'>";
                            tds += msg.d[z].schoolactivity+".00";
                            tds += "</td>";
                            break;

                        case 11:
                            tds += "<td align='right'>";
                            tds += msg.d[z].sports+".00";
                            tds += "</td>";
                            break;
                        case 13:
                            tds += "<td  align='right'>";
                            tds += msg.d[z].OtherFee+".00";
                            tds += "</td>";
                            break;
                        case 12:
                            tds += "<td align='right'>";
                            tds += msg.d[z].ExamFee+".00";
                            tds += "</td>";
                            break;
                        case 13:
                            tds += "<td  align='right'>";
                            tds += msg.d[z].Schoolfund+".00";
                            tds += "</td>";
                            break;
                        case 14:
                            tds += "<td  align='right'>";
                            tds += msg.d[z].UniformFee+".00";
                            tds += "</td>";
                            break;
                        case 16:
                            tds += "<td  align='right'>";
                            tds += msg.d[z].TotalCheque + ".00";
                            tds += "</td>";
                            break;
                        case 17:
                            tds += "<td  align='right'>";
                            tds += msg.d[z].Total_Month_Fee + ".00";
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
    }
    function display() {
        $.ajax({
            type: "POST",
            data: "{}",
            url: "FeesStructure.aspx/view",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                window.open('../Reports/ReportViewer.aspx?filename=feestructre.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            },
            error: function (msg) { }

        });
    }
</script>
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Reports >>Yearly Fees Structure</span>
        <div class="form">
        <table id="tabel1" class="table table-bordered table-condensed" width="100%">
        <tr>
        <td class="Label" align="right" style="width:43%;">Date&nbsp;&nbsp
        </td>
        <td>
        <input id="txtdate" class="form-control input-sm inputText" placeholder="dd/mm/yyyy" style="width:150px;" />
        </td>
        </tr>
        <tr>
        <td class="Label" align="right">Section&nbsp;&nbsp;</td>
        <td>
        <select id="ddlbatch" style="width:150px;" class="form-control input-sm">
        <option value="0">Select</option></select>
        </td>
        </tr>
        <tr>
        <td class="Label" align="right">Standard&nbsp;&nbsp</td>
        <td>
        <select id="ddlclass" style="width:150px;" class="form-control input-sm">
        <option value="0">Select</option></select>
        </td>
        </tr>
        <tr>
        <td colspan="4" align="center">
         <input class="button" id="btnsubmit" value="Submit" type="button" onclick="getfeesstructure();" />
               <input class="button" id="btndisplay" value="Display" type="button"style="background-color:orange" onclick="display();" disabled="disabled" />  
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="fnclear();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
        </td>
        </tr>
        </table>

        <table id="table2"class="table table-bordered table-condensed" width="100%" style="display:none;">
       <tr>
       <td style="color:#2A11CB ; font-weight: bold;">SR.NO</td>
       <td style="color:#2A11CB ; font-weight: bold;">Standard</td>
       <td style="color:#2A11CB ;font-weight: bold;">Admission</td>
       <td style="color:#2A11CB ;font-weight: bold;">Registration </td>
       <td style="color:#2A11CB ;font-weight: bold;">Month</td>
       <td style="color:#2A11CB ;font-weight: bold;">Term I</td>
       <td style="color:#2A11CB ;font-weight: bold;">Term II</td>
       <td style="color:#2A11CB ;font-weight: bold;">Computer</td>
       <td style="color:#2A11CB ;font-weight: bold;">Material</td>
       <td style="color:#2A11CB ;font-weight: bold;">ID Card</td>
       <td style="color:#2A11CB ;font-weight: bold;">Activity</td>
       <td  style="color:#2A11CB ;font-weight: bold;">A.V</td>
       <td  style="color:#2A11CB ;font-weight: bold;">Miscellaneous</td>
       <td  style="color:#2A11CB ;font-weight: bold;">Exam</td>
       <td  style="color:#2A11CB ;font-weight: bold;">SD Fund</td>
     <%--  <td>SD</td>--%>
       <td style="color:#2A11CB ;font-weight: bold;">New Admission<br /><center>Total</center></td>
        <td style="color:#2A11CB ;font-weight: bold;">Renew Admission<br /><center>Total</center></td>
       </tr>
        </table>
        </div>

   <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>
        
</asp:Content>

