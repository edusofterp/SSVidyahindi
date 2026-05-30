<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="SuggestionFormforstudent.aspx.cs" Inherits="ParentsLogin_SuggestionFormforstudent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            $('#wait').hide();
            var elementName = $('.pageHead').val();
            $('#pageHead').text(elementName).attr("href", "../MENUS/MasterMenu.aspx");
            $('#subHead').text('News Announcement');
            debugger;
            $('#txtdate')[0].value = fngetDate();

           
            
            debugger;
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            
            
            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                debugger;
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            debugger;
            $('#txtEventTime')[0].value = fngettime();
            debugger;
            $("#txtEventTime").mask("99:99", { placeholder: 'HH:MM' });
            debugger;
         //   $("#txtEventTime").mask("99:99", { placeholder: 'HH:MM' });
            //$("#txtEventTime").click(function () {
            //    return validateDate($("#txtdate")[0].value, "#txtdate");
            //});
            //$("#txtEventTime").blur(function () {
            //    debugger;
            //    if ($("#txtEventTime")[0].value != "")
            //        return validateDate($("#txtEventTime")[0].value, "#txtEventTime");
            //    else
            //        $("#txtEventTime").focus();
            //});
        });

        function OnRadioClick(radio) {
            if (radio.value == 1) {
                $('#tableAdd').show();
                $('#newsupdation').hide();

                $('#btnsubmit')[0].value = "Submit";
            }
            else {
                $('#newsupdation').show();            
                $('#tableAdd').hide();
                getexistingnews();
            }
        }
        function addnews() {
            debugger;
          //  $('#wait').show();



            $('#btnsubmit').prop('disabled', null);
           // $('#btnsubmit').prop('disabled', 'disabled');
            var Ischecked = "0";
            if ($('#txtdate')[0].value == "") {
                jAlert('Please enter date.', 'Information Message', function (r) {
                    $('#txtdate').focus();
                });
                return;
            }
            //if ($('#txtEventTime')[0].value == "") {
            //    jAlert('Please enter time.', 'Information Message', function (r) {
            //        $('#txtEventTime').focus();
            //    });
            //    return;
            //}
            if ($('#txtDesc')[0].value == "") {
                jAlert('Please enter Request Description', 'Information Message', function (r) {
                    $('#txtDesc').focus();
                });
                return;
            }
            //if ($('#chkisselected').is(':checked')) {
            //    //                var Ischecked = "1";
            //    var Ischecked = "1";
            //}
            //else {
            //    var Ischecked = "1";
            //}
            var ListDetails = [
        $('#txtdate')[0].value,
        $('#txtEventTime')[0].value,
        $('#ddlTimeFormat option:selected').val(),
        $('#txtsubject')[0].value,
        $('#txtDesc')[0].value,
        Ischecked,
        $('input[name=Chknewupdate]:checked').val()
        ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "SuggestionFormforstudent.aspx/insertnews",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#wait').hide();
                    if (msg != null) {
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d == "100") {
                                jAlert('Record save successfully', 'Information Message', function (r) {
                                    window.location.reload();
                                    $('#btnsubmit').attr('disabled', 'disabled');
                                });
                            }
                            if (msg.d == "101") {
                                jAlert('Already Data Inserted', 'Information Message', function (r) {
                                    window.location.reload();
                                    $('#btnsubmit').attr('disabled', 'disabled');
                                });
                            }
                        }
                    }
                },
                error: function (r) {
                    $('#wait').hide();
                    jAlert('Sorry' + r.d, 'Please try again ');
                }
            });
        }
        function cleartext() {
            debugger;
            $('#txtdate')[0].value = "",
        $('#txtEventTime')[0].value = "",
        $('#ddlTimeFormat option:selected').val(),
        $('#txtsubject')[0].value = "",
        $('#txtDesc')[0].value = "",
        $('#chkisselected').attr('checked', false);
        }
      
        function getexistingnews() {
            debugger;
            $.ajax({
                type: "POST",
                url: "SuggestionFormforstudent.aspx/getdetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg !== "") {
                        if (msg.d != "" && msg.d != null) {
                            $('#newsupdation').find("tr:gt(0)").remove();
                            $.each(msg.d, function (index, item) {
                                $('#newsupdation').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>" + item.Date + "</td><td align='center'>" + item.Time + "</td><td align='center'>" + (item.Subject).toUpperCase() + "</td><td align='center'>" + (item.School).toUpperCase() + "</td></tr>");                             
                            });
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message');
                    }
                },
                error: function (msg) {
                    jAlert('Error Describe', 'Error Message');
                }
            });
        }        
    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Master" class="pageHead" />
  <%--  <div style="float: left; margin-top: -8px; margin-left: -5px; width: 30px; z-index: 9;">
    </div> --%>  
    <br />
    <%--<div class="header" style="color:White;padding-left:0px;display:none; font-family:Book Antiqua;">
        
           <center> <label for="rbtnew"><input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;Apply Suggestion Form&nbsp;&nbsp;</label><label for="rbtexisting"><input
                    type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
                    name="Chknewupdate" />&nbsp;&nbsp;Result of Suggestion Form</label></center>
    </div>--%>
     <table style="width: 100%;">
            <tr align="center">
                <br />
                <td class="header"> 
                    <b> Apply Suggestion Form  </b>
                </td>
            </tr>
        </table>
    <table style="width: 60%; font-family:Book Antiqua" class="table table-bordered" id="tableAdd" align="center" border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td>
                <input type="text" class="input-sm form-control inputText" style="width: 120px;"
                    id="txtdate" placeholder="DD/MM/YYYY"  disabled="disabled"/>
            </td>
           <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; display:none;">
                Timing
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
             <td style="width: 355px; display:none;">
             <table>
             <tr style="display:none;">
             <td><input type="text" size="10" id="txtEventTime" style="width: 72px;" class="form-control input-sm" /></td>
             <td><select id="ddlTimeFormat" style="width: 65px;" class="form-control input-sm">
                                <option id="1">AM</option>
                                <option id="2">PM</option>
                            </select></td>
             </tr>
             </table>

                        </td>
        </tr>
           
            <tr>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">                  
                    Suggestion For
                </td>
                <td colspan="3">
                    <input type="text" style="width: 527px;"  id="txtsubject" class="form-control input-sm" />
                </td>
               
            </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
              Suggestion Description
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td colspan="3">
                <textarea class="input-sm form-control input-sm" style="width: 530px;" rows="9" id="txtDesc"></textarea>
            </td>
            
        </tr>
        <tr style="display:none;">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Active
            </td>
            <td>
                <input type="checkbox" id="chkisselected" name="active"/>
            </td>
            <td colspan="2">
            </td>
        </tr>
        <tr>
            <td align="center" colspan="4">
                <input class="btn btn-github btn-primary" id="btnsubmit" value="SUBMIT" type="button" onclick="addnews(this)" />&nbsp&nbsp&nbsp&nbsp&nbsp                             
                <input class="btn btn-github btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location = '../ParentsLogin/ParentsLogin.aspx'" />
            </td>
        </tr>
    </table>
    <table id="newsupdation" class="table table-bordered" style="display: none; font-family:Book Antiqua">
        <tr style=" color:Blue;  font-weight:bold;">
            <td align="center">
                Sr.no
            </td>
            <td align="center">
                Date
            </td>
            <td align="center">
                Time
            </td>
            <td align="center">
             Suggestion For
            </td>
            <td align="center" style="width:200px; height:30px;">
               Suggestion Description
            </td>
           <%-- <td align="center">
           Status
            </td>--%>
            <%--<td align="center">
            Feedback by institute
            </td>
             <td align="center">
             Status
            </td>--%>
        </tr>
    </table>



  <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>
