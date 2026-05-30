<%@ Page  Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ReasonForLC.aspx.cs" 
Inherits="Master_ReasonForLC" %>

        <%--FeeGroupMaster
          BookTypeMaster--%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style type="text/css">
          a{color:#E8FAFA;}
          a:hover 
          { color:#ABD5DA;
      	    text-decoration:none; }
    </style>


    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "#rbtdeletion", "", "");
            fnAccessApply(Controlarr);
            $('#rbtexisting').attr('checked', 'checked');
            $('#rbtnew').prop('checked', null);
            $('#table1').hide();
            $('#table2').hide();
            $('#btnsubmit')[0].value = "Update";
            fnGetExistingDetails("0");
            CheckAccess(parseInt('<%= Request.QueryString["PageId"]%>'));
         });

        function OnRadioClick(ratio) {
            debugger;
            if (ratio.value == "3") {
                $('#table1').show();
                $('#table2').hide();
                $('#txtbatchcode').focus();
                $('#autocompleteTable').show();
                deleteRow('autocompleteTable');
                CheckAccess(parseInt('<%= Request.QueryString["PageId"]%>'));
            }
            else {
                $('#table1').show();
                $('#table2').hide();
                $('#autocompleteTable').hide();
                $('#hiddenID')[0].value = "";
                $('#table1 input:text').each(function (index) {
                    var textbox = $(this)[0];
                    if (textbox.alt == "")
                        textbox.value = "";
                    else
                        textbox.value = "000";
                    CheckAccess(parseInt('<%= Request.QueryString["PageId"]%>'));
                });
                var Access = '<%= Session["Access"] %>';


                if (ratio.value == "2") {
                    $('#rbtexisting').attr('checked', 'checked');
                    $('#rbtnew').prop('checked', null);
                    $('#table1').hide();
                    $('#table2').hide();
                    $('#btnsubmit')[0].value = "Update";
                    fnGetExistingDetails("0");
                    CheckAccess(parseInt('<%= Request.QueryString["PageId"]%>'));
                }
                else {
                    $('#btnsubmit')[0].value = "Submit";
                    $('#table1').show();
                    $('#table2').show();
                    $('#rbtnew').attr('checked', 'checked');
                    $('#rbtexisting').prop('checked', null);
                    $('#txtstart').focus();
                    CheckAccess(parseInt('<%= Request.QueryString["PageId"]%>'));
                   
                }
            }
        }


        function fninsertBatch() {
            debugger;
            if ($('#txtResion')[0].value == "") {
                jAlert('Please enter Remark', 'Alert!', function (r) {
                    $('#txtResion').focus();
                });
                return;
            }
           

            var ListDetails = [
		           $('#txtResion')[0].value,
		           $('input[name=radiobutton]:checked').val(),
                   $('#hiddenID')[0].value];

                   $('#btnsubmit').prop('disabled', 'disabled');
                   var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "ReasonForLC.aspx/InsertupdateOtherFeeDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "333":
                                    jAlert('Data alredy exists.', 'Alert!', function (r) {
                                    });
                                    break;
                                case "100":
                                    jAlert('Data inserted successfully.', 'Alert!', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                case "50":
                                    jAlert('Data updated successfully.', 'Alert!', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                default:
                                    jAlert('This details not updated.', 'Alert!', function (r) {
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Book Details', 'Error Message', function (r) {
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
                    return;
                }
            });
        }

        function fnGetExistingDetails(ID) {
            debugger;
            $.ajax({
                type: "POST",
                url: "ReasonForLC.aspx/GetExistingBatchDetails",
                data: "{ID: '" + ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        if (ID == "0") {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#autocompleteTable').show();
                            $('#table1').hide();
                            $('#table2').hide();
                        }
                        else {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').hide();
                            AssignvalueTextBoxes(msg.d[0]);
                        }
                    }
                    else {
                        jAlert('There is no Information!', 'Alert!', function (r) { $('#txtorgid').focus(); });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
                }
            });
        }
         
        function AssignvalueTextBoxes(item) {
            debugger;
            $('#hiddenID')[0].value = item.ID;
            $('#txtResion')[0].value = item.UniformType;
            $('#table1').show();
            $('#table2').show();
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

        function fngetdataOnBookTypeEnter(control) {
            debugger;
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            $.ajax
		   ({
		    type: "POST",
		    url: "ReasonForLC.aspx/GetExistingOtherDetailsOnEnter",
		    data: "{Type:'" + $(control)[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg != "null" && msg != null) {
		            if (msg.d != "null" && msg.d != null) {
		                if (msg.d.length > 0) {
		                    addTableRow('#autocompleteTable', msg);
		                } else {
		                    jAlert('There is no Information!', 'Alert!', function (r) {
		                        $(control).focus();
		                    });
		                }
		            }
		        }
		    },
		    error: function (msg) {
		        jAlert('There is no Information!', 'Alert!', function (r) {
		            $(control).focus();
		        });
		        $('#autocompleteTable').hide();
		        $(control).focus();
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
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].UniformType;
                                tds += "</td>";
                                break;

                            case 2:
                                var Access = '<%= Session["Access"] %>';
                                tds += "<td style='width:5%;'align='center' >";
                                if ($('input[name=radiobutton]:checked').val() == "2") {
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                        tds += "<a name='tdedit' href='#' onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                }
                                else {
                                    if (Access.toLowerCase() == "f")
                                        tds += "<a name='tddelete' href='#' onclick='PromptAlert(" + msg.d[z].ID + ")' class='table-delete'></a>"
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
        function moti() {
            $.ajax({
                type: "POST",
                url: "ReasonForLC.aspx/Print",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=ReasonForBonafide.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    // $('#Display').attr('disabled', null);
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

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       <b> Masters  >> Reason For LC </b></span>
       
       <div class="header" style="padding-left:200px;  height: 30px;"  align="center">
    <center>
        <table style="width: 50%; font-size: 16px;" align="center">
            <tr>
                <td id="T1"> <%--style="display: none;"--%>
                    <a href="ReasonForLC.aspx?PageId=20">
                        <input type="radio" value="1" id="Radio2"  checked="checked"   class="inputRadio"
                            name="menu" onclick="window.open('ReasonForLC.aspx?PageId=20', '_self');" />&nbsp;&nbsp;Reason For LC</a>
                </td>
                <td id="T2"> <%--style="display: none;"--%>
                    <a href="RemarksForLC.aspx?PageId=21">
                        <input type="radio" value="2" id="Radio3"  class="inputRadio"
                            name="menu" onclick="window.open('RemarksForLC.aspx?PageId=21', '_self');" />&nbsp;&nbsp;Remarks For LC</a>
                </td>
                 <td id="T3" >
                    <a href="ReasonForBonafide.aspx?PageId=22">
                        <input type="radio" value="3" id="Radio4" class="inputRadio"
                            name="menu" onclick="window.open('ReasonForBonafide.aspx?PageId=22', '_self');" />&nbsp;&nbsp;Reason For Bonafide</a>
                </td>
                
            </tr>
        </table>
        </center>
    </div> 

    <div class="header" style="background-color:#D6E5F5;color:#050D14; font-family:Book Antiqua; padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;Add New&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" checked="checked" style="display:none" />&nbsp;&nbsp;
    </center>
    </div>
    <div class="form">
        <table class="  data-table " width="100%" id="table1" align="center" style="font-family:Book Antiqua">
            <tr>
                <td class="col-sm-2" align="right" style="width:40%">
                    Reason&nbsp;&nbsp;
                </td>
                <td colspan="1">
                    <input id="txtResion"   style="width:580px;" class="form-control input-sm" />
                </td>
            </tr>
           
            <tr>
                <td align="center" colspan="2">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
            </table>
       
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:80%;display: none; font-family:Book Antiqua">
              <center>
         <a class="btn btn-success btn-md" onclick="moti();" id="Display">
      <span class=""></span>   Display </a>
      </center>
            <tr style="color:Blue">
                <td align="center" style="width: 5%; color:Blue; font-weight:bold;">
                    <b>Sr No</b>
                </td>               
                <td align="center" style="width: 25%; color:Blue; font-weight:bold;">
                   <b>Reason</b>
                </td>               
                <td align="center" style="width: 5%; color:Blue; font-weight:bold;">
                <b>UPDATE</b>
                </td>
               
            </tr>
        </table>
         
    </div>
</asp:Content>




