<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="Homeworklist.aspx.cs" 
Inherits="ParentsLogin_Homeworklist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        debugger;
        existhlydetail();
    });
    function existhlydetail() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "Homeworklist.aspx/existholydetail",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {                  
                    addTableRow('#autocompleteTable', msg);
                    document.body.style.cursor = "default";
                }
                else {
                    jAlert('Record not found.', 'Information Message', function (r) {
                        document.body.style.cursor = "default";
                    });
                }
            }
        });
    }
    //Create table for existing index data
    debugger;
    function addTableRow(jQtable, msg) {
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);
        for (var z = 0; z < msg.d.length; z++) {
            var count = table.rows.length;
            jQtable.each(function () {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:8%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:8%;'align='left' >";
                            tds += msg.d[z].FatherMail;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:8%;'align='left' >";
                            tds += msg.d[z].SelfMail;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:8%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:8%;'align='left' >";
                            tds += msg.d[z].FilledDate;
                            tds += "</td>";
                            break;
                        case 5:
                            debugger;
                            tds += "<td style='width:8%;'align='center' >";
                            if (msg.d[0].First_Sibling_Name != "" || msg.d[0].First_Sibling_Name != "NULL" || msg.d[0].First_Sibling_Name != null) {
                                tds += "<img src=" + msg.d[z].First_Sibling_Name + " onclick='window.open(this.src)' style='width:90%'>";                               
                            }
                            else {
                                tds += "<font style='font-family: Verdana; color: Blue;'></font>";
                            }
                            tds += "</td>";
                            break;
                        case 6:
                            debugger;
                            tds += "<td style='width:8%;'align='center' >";
                            if (msg.d[z].page != "" && msg.d[0].page != "NULL" && msg.d[0].page != null) {
                                tds += "<a href=" + msg.d[z].page + " target='_self' type='applicant/pdf' rel='alternate' media='Prints'>View Pdf</a>";
                            }
                            else {
                                tds += "<font style='font-family: Verdana; color: Blue;'></font>";
                            }
                            tds += "</td>";
                            break;
                        case 7:
                            debugger;
                            tds += "<td style='width:8%;'align='center' >";
                            if (msg.d[z].LeaveReason != "") {
                                var moti = msg.d[z].LeaveReason.split('/');
                                var moti1 = moti[4];
                                var sona = "https://www.youtube.com/embed/" + moti1;
                                tds += "<iframe id='babu' width='250' height='150' src=" + sona + " frameborder='0' allowtransparency='true' allowfullscreen></iframe><a href='#' id='motiplay'></a>";
                            }
                            else {
                                tds += "<font style='font-family: Verdana; color: Blue;'></font>";
                            }
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:8%;'align='left' >";
                            tds += msg.d[z].Subject;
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
</script>
     <table style="width: 100%;">
            <tr align="center">
                <br />
                <td class="header"> 
                    <b> Homework List </b>
                </td>
            </tr>
        </table>
    <table align="center" class="table table-condensed table-bordered data-table" style="width: 100%;"
        id="autocompleteTable">    
        
           <tr style=" color:Blue;">
                <td style="width: 5%;" align="center">
                    <b>Sr No</b>
                </td>
              
                <td style="width: 15%;" align="center">
                    <b>Subject Name</b>
                </td>
               
                <td style="width: 10%;" align="center">
                    <b>Topic Name</b>
                </td>
                <td style="width: 15%;" align="center">
                    <b>Context Name</b>
                </td>
                <td style="width: 15%;" align="center">
                    <b>Text</b>
                </td>
                 <td style="width: 15%;" align="center">
                    <b>Image</b>
                 </td>
                 <td style="width: 15%;" align="center">
                    <b>PDF File</b>
                </td>
                <td style="width: 30%;" align="center">
                    <b>Vedio</b>
                </td>
                <td style="width: 10%;" align="center">
                    <b>Submisssion Date</b>
                </td>
        </tr>
    </table>
    <script>
        //use .one to ensure this only happens once
        $("#motiplay").one(function () {
            debugger;
            //as noted in addendum, check for querystring exitence
            var symbol = $("#babu")[0].src.indexOf("?") > -1 ? "&" : "?";
            //modify source to autoplay and start video
            $("#babu")[0].src += symbol + "autoplay=1";
        });
</script> 
</asp:Content>

