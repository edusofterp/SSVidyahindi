<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="Notes.aspx.cs" Inherits="ParentsLogin_Notes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />

    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <style type="text/css">

    </style>
        <script type="text/javascript" language="javascript">
            $(document).ready(function () {
                debugger;
                getmotinotes();
            });          
            function getmotinotes() {
                deleteRow('newsupdation');                
                $.ajax({
                    type: "POST",
                    url: "Notes.aspx/getmotidetails",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0) {
                            $('#print-content').show();
                            addTableRow('#newsupdation', msg);                          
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
                                    tds += msg.d[z].AadharNo;
                                    tds += "</td>";
                                    break;                               
                                case 2:
                                    tds += "<td style='width:8%;'align='left' >";
                                    tds += msg.d[z].Access;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:8%;'align='left' >";
                                    tds += msg.d[z].Confirm;
                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:8%;'align='left' >";
                                    tds += msg.d[z].EnqDate;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    debugger;
                                    tds += "<td style='width:8%;'align='center' >";
                                    if (msg.d[0].Stdand != "" && msg.d[0].Stdand != "NULL" && msg.d[0].Stdand != null) {
                                        tds += "<img src=" + msg.d[z].Stdand + " onclick='window.open(this.src)' style='width:90%'>";
                                    }
                                    else {
                                        tds += "<font style='font-family: Verdana; color: Blue;'></font>";
                                    }
                                    tds += "</td>";
                                    break;
                                case 6:
                                    debugger;
                                    tds += "<td style='width:8%;'align='center' >";
                                    if (msg.d[z].ParentName != "" && msg.d[0].ParentName != "NULL" && msg.d[0].ParentName != null) {
                                        tds += "<a href=" + msg.d[z].ParentName + " target='_self' type='applicant/pdf' rel='alternate' media='Prints'>View Pdf</a>";
                                    }
                                    else {
                                        tds += "<font style='font-family: Verdana; color: Blue;'></font>";
                                    }
                                    tds += "</td>";
                                    break;
                                case 7:
                                    debugger;
                                    tds += "<td style='width:8%;'align='center' >";
                                    if (msg.d[z].EnyStuName != "") {
                                        var moti = msg.d[z].EnyStuName.split('/');                                       
                                        var moti1 = moti[4];                                      
                                        var sona = "https://www.youtube.com/embed/" + moti1;
                                        tds += "<iframe id='babu' width='250' height='150' src=" + sona + " frameborder='0' allowtransparency='true' allowfullscreen></iframe><a href='#' id='motiplay'></a>";
                                    }
                                    else {
                                        tds += "<font style='font-family: Verdana; color: Blue;'></font>";
                                    }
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
    <form>
    <table style="width: 100%;">
            <tr align="center">
                <br />
                <td class="header"> 
                    <b> NOTES  </b>
                </td>
            </tr>
        </table>
        <table id="newsupdation" align="center" class="table table-condensed table-bordered data-table" style="width:100%;">
        <tr align="center" style=" color:Blue;">
            <td style="width: 2%; font-weight: bold;" align="center">
                Sr.no
            </td>
            <td style="width: 5%; font-weight: bold;" align="center">
                Date
            </td>
             <td style="width: 10%; font-weight: bold;" align="center">
                Book Name
            </td>
      
            <td style="width: 10%; font-weight: bold;" align="center">
                Topic Name
            </td>
            <td style="width: 20%; font-weight: bold;" align="center">
                Notes
            </td> 
             <td style="width: 5%; font-weight: bold;" align="center">
                IMAGES
            </td>  
            <td style="width: 5%; font-weight: bold;" align="center">
                PDF
            </td>                    
             <td style="width: 5%; font-weight: bold;" align="center">
                VIDEOS
            </td> 
        </tr>
    </table>
    </form> 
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

