<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="detailforstaffidcard.aspx.cs" Inherits="HR_detailforstaffidcard" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


 <script language="javascript" type="text/javascript">
     $(document).ready(function () {
         debugger;
         fngetgrop();
         $("#wait").hide();

     });

        function fngetgrop() {

            $.ajax
            ({
                type: "POST",
                url: "detailforstaffidcard.aspx/fngetgrop",
                data: "{group:'" + $('#ddlgroup option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlgroup").empty();
                    $("#ddlgroup").append("<option value='0'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {

                        $("#ddlgroup").append("<option value='" + obj.Departmentcode + "'>" + obj.Department + "</option>");

                        $('#btnsubmit').focus();
                    });
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddlgroup').focus();
                    });
                    return;
                }
            });
        }





        function fngetgropdetails() {
            $('#wait').show();
            debugger;
           
            $.ajax
            ({
                type: "POST",
                url: "detailforstaffidcard.aspx/fngetgropdetails",
                data: "{group:'" + $('#ddlgroup option:selected').text() + "',radio:'" + $('input[name=radiobutton]:checked').val() + "'}",
                //                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#autocompleteTable').show();
                    $('#wait').hide();
                    addTableRowDetails('#autocompleteTable', msg);
                    //  AssignvalueTextBoxes(msg.d[0]);
                    $('#ddlgroup').focus();
                    $('#btnsubmit').prop('disabled', true);
                    $('#btndownload').prop('disabled', false);
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                        $('#wait').hide();
                    });
                    return;
                }
            });
        }



        function addTableRowDetails(jQtable, msg) {
            debugger;
            $("wait").show();
            deleteRow('autocompleteTable');
            var Access = '<%= Session["Access"] %>';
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BankName;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].BirthDate;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].ContactNo;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Email;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:20%;'align='left' >";
                                if (msg.d[z].Imagepath != "") {
                                    tds += "<img style=' width:100px; height:100px;'  src='" + msg.d[z].Imagepath + "' />"; //  alt ='img_" + msg.d[z].StudentCode + "'  id='img_" + msg.d[z].StudentCode + "' onclick 'javascript:return 0;'
                                }
                                else
                                {
                                    tds += "<img style=' width:100px; height:100px;'  src='../Images/Staff/NoPhoto.jpg' />";
                                }
                               // tds += "<input type='file' id='image_" + msg.d[z].StudentCode + "_leaving' onchange = 'fnImagesave(this, " + msg.d[z].StudentCode + ")' />";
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


        
        function fngetexcel() {
            debugger;
            if ($('#ddlgroup option:selected').text() == "YYY" || $('#ddlgroup option:selected').text() == "Select") {
                window.location = 'detailforstaffidcard.aspx?Heading=Student List Register&Name=DETAIL FOR STAFF ID CARD PRINT';
            }
            else
                window.location = 'detailforstaffidcard.aspx?Heading=Student List Register&Name=Student List';
        } 


            </script>
<%--==================================HTML===============================--%>
 <input type="hidden" id="hiddenstaffID" enableviewstate="true" />
    <div id="breadcrumb">
        <ul class="crumbs">
            <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
               <%-- HR >> <b>DETAIL FOR EMPLOYEE ID CARD PRINT</b> </span>--%>
                 HR >> <b>DETAILS INFORMATION FOR ID CARD PRINT</b> </span>
        </ul>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: -5px; width: 30px; z-index: 9;">
    </div>
    
       <%-- <div class="header" style="background-color: #060613; color: FloralWhite;">
            <td align="center" class="pageheader" colspan="5" valign="middle" style="width: 268435424px">
                <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                    name="radiobutton" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                        id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATION
            </td>
        </div>--%>
        <table  width="100%" id="table1" class="data-table" style=" font-family:Book Antiqua">
            
            <tr>
              
               <td class="Label" align="right"style="width: 40%;" >
                    FOR STAFF&nbsp;&nbsp;
                </td>
             
                <td class="Label" align="left">
                    <select id="ddlgroup" class="form-control input-sm" style="width: 200px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>
              <tr>
        <td colspan="3" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetgropdetails();" />
                   <%-- <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" style="display: none;" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fnListOfStudent();" />--%>
                         <input class="button" id="btndownload" value="Excel" type="button" onclick="fngetexcel();"
                        disabled="disabled" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                    <%-- <input class="button btn-success " id="btnsave" value="save" type="button" 
                        onclick="fninsert();" />--%>
                </td>
                </tr> 
                </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: 90%; font-family:Book Antiqua">
                <tr>
                    <td class="Label" align="center" style="font-weight: bold; color:Blue; width: 5%;">
                        <b>SrNo</b>
                    </td>
                      <td class="Label" align="center" style="font-weight: bold; color:Blue; width: 15%;">
                        Name
                    </td>
                    <td class="Label" align="left"  style="font-weight: bold; color:Blue; width: 5%;">
                      Designation
                    </td>
                    <td class="Label" align="left"  style="font-weight: bold; color:Blue; width: 5%;">
                      Blood Group
                    </td>
                    <td class="Label" align="left"  style="font-weight: bold; color:Blue; width: 10%;">
                       Date of Birth
                    </td>
                   
                     <td class="Label" align="center"  style="font-weight: bold; color:Blue; width: 10%;">
                      Contact No
                    </td>
                     <td class="Label" align="center"  style="font-weight: bold; color:Blue; width: 20%;">
                      Address
                    </td>
                     <td class="Label" align="center"  style="font-weight: bold; color:Blue; width: 15%;">
                      E-mail id
                    </td>
                        <td class="Label" align="center"  style="font-weight: bold; color:Blue; width: 15%;">
                    Photo
                    </td>
                </tr>
            </table>
            <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
   
</asp:Content>

