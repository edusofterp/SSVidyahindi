<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="EnquiryStudentList.aspx.cs" Inherits="ENQUIRY_EnquiryStudentList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" language="javascript">
    $(document).ready(function () {


        $("#txtStartDate")[0].value = fngetDate();
        $("#txtStartDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

        $("#txtEndDate")[0].value = fngetDate();
        $("#txtEndDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

    });


    

    function fnGetExistingdetails() {
        debugger;

        $.ajax({
            type: "post",
            url: "EnquiryStudentList.aspx/GetExistingDetails",
            data: "{startdate:'" + $('#txtStartDate')[0].value + "',enddate:'" + $('#txtEndDate')[0].value + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            deleteRow('autocompleteTable');
                            addTableRow('#autocompleteTable', msg);
                            $('#autocompleteTable').show();
                            $('#btnview').attr('disabled', null);
                            $('#btnsubmit').attr('disabled', 'disabled');
                            
                            
                        } else {
                            jAlert('Record not found.', 'Information Message', function (r) {

                            });
                        }
                    }
                }

            },
            error: function (msg) {
                alert(msg.d);
                $('#table2').hide();
                $('#txtdate').focus();
            }

        });

    }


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



    function OnRadioClick() {
        $('#txtStartDate')[0].value = "";
        $('#txtEndDate')[0].value = "";
        $('#autocompleteTable')[0].value = "";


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
                            tds += "<td style='width:5%;' align='left'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:8%;' align='left'>";
                            tds += msg.d[z].EnqDate;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:20%;' align='left'>";
                            tds += msg.d[z].EnyStuName;
                            tds += "</td>";
                            break;

                        case 3:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += msg.d[z].Gender;
                            tds += "</td>";
                            break



                        case 4:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += msg.d[z].Stdand;
                            tds += "</td>";
                            break;
          


                        case 5:
                            tds += "<td style='width:8%;' align='left'>";
                            tds += msg.d[z].StuDob;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:2%;' align='left'>";
                            tds += msg.d[z].StuAge;
                            tds += "</td>";
                            break;



                        case 7:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].ParentName;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:8%;' align='left'>";
                            tds += msg.d[z].ContactNo;
                            tds += "</td>";
                            break;

                        case 9:
                            tds += "<td style='width:30%;' align='left'>";
                            tds += msg.d[z].StuAddress;
                            tds += "</td>";
                           break;

                       case 10:
                            tds += "<td style='width:20%;' align='left'>";
                            tds += msg.d[z].Reference;
                            tds += "</td>";
                            break;

                        case 11:
                            tds += "<td style='width:20%;' align='left'>";
                            tds += msg.d[z].StuComment;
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



    function clearrecords() {
        debugger;
                $('#txtStartDate')[0].value = "";
                $('#txtEndDate')[0].value = "";
        deleteRow('autocompleteTable');
    }
   

    function ShowmodaldialogueBox() {
        $.ajax({
            type: "POST",
            url: "EnquiryStudentList.aspx/ViewFile",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function () {
                window.open('../reports/ReportViewer.aspx?FileName=EnquiryStudentList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                $('#btnsubmit').attr('disabled', 'disabled');
                $('#btnview').attr('disabled', 'disabled');
            },
            error: function () {
                $('#btndownload').attr('disabled', 'disabled');
                $('#btnview').attr('disabled', 'disabled');                
                $('#btnsubmit').attr('disabled', 'disabled');
            }
        });
    }

</script>
 <span style="color:maroon; font-family:Book Antiqua; font-size:medium;" id="SpanTitle">
Enquiry >> Enquiry Report</span> 
    
    
    <table style="width: 100%;" class="table table-bordered" id="tableAddition" align="center" border="0">
             <tr>
              <td style="vertical-align: middle; text-align: right; width: 120px ;">
             Start Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:15%;">
              <input type="text" class="form-control input-sm" style="width: 120px;" id="txtStartDate"
                    placeholder="DD/MM/YYYY" />
              </td>

              <td style="vertical-align: middle; text-align: right; width:10% ;">
             End Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:50px;">
              <input type="text" class="form-control input-sm" style="width: 120px;" id="txtEndDate"
                    placeholder="DD/MM/YYYY" />
              </td>
             </tr>
              <tr>
                        <td colspan="4" align="center">
                       <input class="btn btn-success" id="btnsubmit" value="Submit" type="button" onclick="fnGetExistingdetails();" />

                             <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />

                        <input class="btn btn-danger" id="Button2" value="Clear" type="button" onclick="location.reload();" />
                     
                       <input class="btn btn-info" id="Button1" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                       </td>
                
                
                </tr>
         </table>
         <table style="width: 100%; display:none;" class="table table-bordered" id="autocompleteTable" align="center" border="0">
        <thead>
            <tr>
                <td style=" font-weight:bold; color:Blue;">
                    Sr.No
                </td>
                <td style=" font-weight:bold; color:Blue;">
                   Date
                </td>
                <td style=" font-weight:bold; color:Blue;">
                    Student Name
                </td>
                   <td style=" font-weight:bold; color:Blue;">
                    Gender
                </td>
                <td style=" font-weight:bold; color:Blue;">
                 Class/Standard
                </td>
                <td style=" font-weight:bold; color:Blue;">
                   Date of Birth
                </td>
                 <td style=" font-weight:bold; color:Blue;">
                  Age
                </td>

                 <td style=" font-weight:bold; color:Blue;">
                   Parent Name
                </td>
                 <td style=" font-weight:bold; color:Blue;">
                 Contact No
                </td >
                  <td style=" font-weight:bold; color:Blue;">
                Address
                  </td>
                <td style=" font-weight:bold; color:Blue;">
                 Reference
                </td>
                 <td style=" font-weight:bold; color:Blue;">
                 Comment
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
   



</asp:Content>

