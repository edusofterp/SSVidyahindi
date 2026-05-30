<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Password.aspx.cs" Inherits="Home_Password"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

   <script type="text/javascript">
       $(document).ready(function () {
           GetPostList();
           GetDepartment();
           $('#wait').hide();

           $('#txtName').bind('keyup', function (e) {
               fnStaffDetails($('#txtName'));
           });
           $('#chkselectall').bind('change', function (e) {
               var a;
               var cnt = $('input[class="checkbox1"]:checked').length;
               if ($("#chkselectall").is(':checked')) {
                   $('input[class="checkbox1"]').attr("checked", "checked");

               }
               else {
                   $('input[class="checkbox1"]').attr("checked", false);
               }
           });
           $('#ddlbatch').focus();
           $('#autocompleteTableMonth').hide();

           fngetbatchcode("3");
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
           $('#txtapplicant').bind('keyup', function (e) {
               if (($('#txtapplicant')[0].value).toLowerCase() != "yyy") {
                   fngetStudentCode($('#txtapplicant')[0].value);
               }
           });

       });

       function GetPostList() {

           $.ajax({
               type: "POST",
               data: "{}",
               //url: "Interview.aspx/GetDepartment",
               url: "Password.aspx/GetPostList",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   $("#ddlPost").append("<option value='YYY'>YYY</option>");
                   $.each(JSON.parse(msg.d), function (index, obj) {
                       // $("#ddlPost").append("<option value='" + obj.GroupName + "'>" + obj.GroupName + "</option>");
                       $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                   });
               },
               error: function (msg) {
                   jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                   });
               }
           });
       }

       function GetDepartment() {
           $.ajax({
               type: "POST",
               data: "{}",
               url: "Password.aspx/GetDepartment",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   $("#ddlDept").append("<option value='YYY'>YYY</option>");
                   $.each(JSON.parse(msg.d), function (index, obj) {
                       $("#ddlDept").append("<option value='" + obj.Department + "'>" + obj.Department + "</option>");
                   });
               },
               error: function (msg) {
                   jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                   });
               }
           });
       }

       function fnStaffDetails(control) {
           debugger;
           $.ajax({
               type: "POST",
               url: "Password.aspx/GetStaffName",
               data: "{Name:'" + $(control)[0].value + "'}",
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {

                   $(control).autocomplete
                       ({
                           source: msg.d,
                           select: function (event, ui) {

                               var loc_array = ui.item.value.split('|');
                               debugger;
                               $('#StaffID')[0].value = LTrim(RTrim(loc_array[7]));
                               $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                               return false;
                           }
                       });
               },
               error: function (msg) {
                   jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                   });
                   return;
               }
           });
       }

       function Clear() {
           $("#txtName")[0].value = "";
           $("#StaffID")[0].value = "";
       }

       function getStaffData() {
           debugger;
           $('#wait').show();

           $.ajax({
               type: "POST",
               url: "Password.aspx/getStaffData",
               data: "{ID:'" + $('#StaffID')[0].value + "',Post:'" + $('#ddlPost option:selected').text() + "',Department:'" + $('#ddlDept option:selected').text() + "'}",
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   if (msg.d.length > 0) {
                       deleteRow("autoTable");
                       $('#wait').hide();

                       addTableRow($('#autoTable'), msg);
                   }
                   else {
                       jAlert('Record not found', 'Information Message', function (r) {
                           $('#wait').hide();

                       });
                   }
               },
               error: function (msg) {
                   jAlert('Error Occured.Please Try again.', 'Error Message', function (r) {
                       $('#wait').hide();

                   });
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

       function addTableRow(jQtable, msg) {
           debugger;
           jQtable.each(function () {
               var $table = $(this);
               var srno = 1;

               for (var z = 0; z < msg.d.length; z++) {
                   var row = "<tr>";

                   // ✅ Checkbox + Sr No
                   row += "<td align='center'><input type='checkbox' class='checkbox1' /></td>";
                   row += "<td align='center'>" + srno + "</td>";

                   // ✅ Name
                   row += "<td align='left'>" + msg.d[z].Name + "</td>";

                   // ✅ Post (Designation)
                   row += "<td align='left'>" + msg.d[z].GroupName + "</td>";

                   // ✅ User ID
                   row += "<td align='center'>" + msg.d[z].UserName + "</td>";

                   // ✅ Password (span for display + hidden input for editing)
                   row += "<td align='center'>" +
                       "<span class='pwdText'>" + msg.d[z].Password + "</span>" +
                       "<input type='text' class='form-control pwdInput' value='" + msg.d[z].Password + "' style='display:none; width:120px;' />" +
                       "</td>";

                   // ✅ Change Password column (Edit, Save, Cancel)
                   row += "<td align='center'>" +
                       "<button type='button' class='btn btn-sm btn-primary btnEdit'>Edit</button> " +
                       "<button type='button' class='btn btn-sm btn-success btnSave' style='display:none;'>Save</button> " +
                       "<button type='button' class='btn btn-sm btn-secondary btnCancel' style='display:none;'>Cancel</button>" +
                       "</td>";

                   row += "</tr>";
                   srno++;

                   // Append row into table
                   if ($('tbody', this).length > 0)
                       $('tbody', this).append(row);
                   else
                       $(this).append(row);
               }
           });

           // ✅ Attach events after rows are created
           bindEditEvents();
           //$('#btnaddmobile').css('display', 'inline');
           //$('#btnaddemail').css('display', 'inline');
           //$('#btnmoti').show();
           //jQtable.each(function () {
           //    var $table = $(this);
           //    var n = $('tr:last td', this).length + 1;
           //    var srno = 1;
           //    for (var z = 0; z < msg.d.length; z++) {
           //        var tds;
           //        if (((z + 1) % 2) === 0)
           //            tds = "<tr class='odd'>";
           //        else
           //            tds = "<tr class='even'>";
           //        for (var i = 0; i < n; i++) {
           //            switch (i) {
           //                case 0:
           //                    tds += "<td style='width:5%;'align='center'>";
           //                    tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + srno + " id='chk_" + srno + "' value='' /> ";
           //                    tds += "<input type='hidden' id='hiddenphn_" + srno + "' value='" + msg.d[z].ContactNo + "' enableviewstate='true' />"
           //                    tds += "<input type='hidden' id='hiddenchat_" + srno + "' value='" + msg.d[z].Email + "' enableviewstate='true' />"
           //                    tds += "<td style='width:10%;'align='center' >";
           //                    tds += srno;
           //                    tds += "</td>";
           //                    srno++;
           //                    break;
           //                //                          case 1:
           //                //                              tds += "<td style='width:10%;'align='center' >";
           //                //                              tds += msg.d[z].Applicant;
           //                //                              tds += "</td>";
           //                //                              break;
           //                case 2:
           //                    tds += "<td style='width:30%;'align='left' >";
           //                    tds += msg.d[z].Name;
           //                    tds += "</td>";
           //                    break;
           //                case 3:
           //                    tds += "<td style='width:15%;'align='left' >";
           //                    tds += msg.d[z].GroupName;
           //                    tds += "</td>";
           //                    break;
           //                case 4:
           //                    tds += "<td style='width:15%;'align='center' >";
           //                    tds += msg.d[z].UserName;
           //                    tds += "</td>";
           //                    break;
           //                case 5:
           //                    tds += "<td style='width:15%; text-transform:none;'align='center' >";
           //                    tds += msg.d[z].Password;
           //                    tds += "</td>";
           //                    break;
           //                case 6:
           //                    tds += "<td style='width:15%; text-transform:none;'align='center' >";
           //                    tds += msg.d[z].Email;
           //                    tds += "</td>";
           //                    break;
           //                case 7:
           //                    tds += "<td style='width:15%;'align='center' >";
           //                    tds += msg.d[z].ContactNo;
           //                    tds += "</td>";
           //                    break;
           //            }
           //        }
           //        tds += '</tr>';

           //        if ($('tbody', this).length > 0)
           //            $('tbody', this).append(tds);
           //        else
           //            $(this).append(tds);
           //    }
           //});
       }


       function bindEditEvents() {
           // Edit button
           $(".btnEdit").off().on("click", function () {
               var row = $(this).closest("tr");
               row.find(".pwdText").hide();
               row.find(".pwdInput").show();
               row.find(".btnEdit").hide();
               row.find(".btnSave, .btnCancel").show();
           });

           // Cancel button
           $(".btnCancel").off().on("click", function () {
               var row = $(this).closest("tr");
               row.find(".pwdInput").hide();
               row.find(".pwdText").show();
               row.find(".btnSave, .btnCancel").hide();
               row.find(".btnEdit").show();
           });

           // Save button
           $(".btnSave").off().on("click", function () {
               var row = $(this).closest("tr");
               var newPassword = row.find(".pwdInput").val();
               var userId = row.find("td:eq(4)").text(); // UserID column

               $.ajax({
                   type: "POST",
                   url: "Password.aspx/UpdatePassword",
                   data: JSON.stringify({ userId: userId, newPassword: newPassword }),
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       if (msg.d === "OK") {
                           row.find(".pwdText").text(newPassword).show();
                           row.find(".pwdInput").hide();
                           row.find(".btnSave, .btnCancel").hide();
                           row.find(".btnEdit").show();
                           alert("Password updated successfully!");
                       } else {
                           alert("Error updating password.");
                       }
                   },
                   error: function (xhr) {
                       console.error(xhr.responseText);
                       alert("Server error: " + xhr.responseText);
                   }
               });
           });
       }

       function addmobile(tableID, isCheck) {
           try {
               debugger;
               var table = document.getElementById(tableID);
               var rowCount = table.rows.length;
               var phn = "";
               for (var i = 1; i < rowCount; i++) {
                   var row = table.rows[i];
                   if (isCheck == 1) {
                       var chkbox = row.cells[0].childNodes[0];
                       if (null != chkbox && true == chkbox.checked) {
                           var array = chkbox.id.split("_");
                           var phnid = "#hiddenphn_" + array[1];
                           var phoneno = $(phnid)[0].value;
                           if (phn == "")
                               phn = phoneno;
                           else {
                               if (phoneno != "0")
                                   phn = phn + "," + phoneno;
                           }
                           //  phn=phn+"|"+
                           //  table.addmobile(i);
                           // rowCount--;
                           // i--;
                       }
                   }
                   //else {
                   //    table.addmobile(i);
                   //rowCount--;
                   //  i--;
                   // }
               }
               if (phn == "" || phn == "0") {
                   jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
                   });
               }
               else {
                   debugger;
                   $.ajax({
                       type: "POST",
                       url: "Password.aspx/addTOSessionMobile",
                       data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                       contentType: "application/json; charset=utf-8",
                       dataType: "json",
                       success: function (msg) {
                           if (msg.d[0] == "100")
                               jAlert('PLEASE SELECT VALID Phone', 'Information MESSAGE', function (r) {
                               });
                           else
                               fnGetPage();

                           //window.open("../SMS/Send_SMS.aspx");
                       },
                       error: function () {
                           debugger;
                           jAlert('Loading Error', 'Error Message', function (r) {
                           });
                       }
                   });
                   //replace text
                   // CheckCellValue(tableID);
               }

           } catch (e) {
               alert(e);
           }
       }
       function motichatting(tableID, isCheck) {
           $('#wait').show();
           try {
               debugger;
               var table = document.getElementById(tableID);
               var rowCount = table.rows.length;
               var moti_l = "";
               for (var i = 1; i < rowCount; i++) {
                   var spflt = table.rows[i];
                   if (isCheck == 1) {
                       var chkbox = spflt.cells[0].childNodes[0];
                       if (null != chkbox && true == chkbox.checked) {
                           var chal_be = chkbox.id.split("_");
                           var oohoo = "#hiddenchat_" + chal_be[1];
                           var love = $(oohoo)[0].value;
                           if (love.length > 0) {
                               if (moti_l == "")
                                   moti_l = love;
                               else {

                                   moti_l = moti_l + "," + love;
                               }
                           }
                       }
                   }
               }
               moti_l = LTrim(RTrim(moti_l));
               if (moti_l == "" || moti_l == "0") {
                   jAlert('Please Insert Staff Email ID/Valid Email ID', 'Alert', function (r) {
                       $('#wait').hide();
                   });
               }
               else {
                   $.ajax({
                       type: "POST",
                       url: "Password.aspx/SendMail",
                       data: "{StaffEmailID:'" + moti_l + "'}",
                       contentType: "application/json; charset=utf-8",
                       dataType: "json",
                       success: function (msg) {
                           debugger;
                           if (msg.d == 143) {
                               jAlert('Email Send Successfully', 'Information Message', function (r) {
                                   $('#' + love).css({
                                       "background-color": "#D6E5F5"
                                   });
                                   $('#wait').hide();
                               });
                           }
                           else if (msg.d == -1) {
                               jAlert('Something is missing', 'Alert', function (r) {
                                   $('#wait').hide();
                               });
                           }
                           else {
                               jAlert('Sorry Techincal Issue Please contact administrator', 'Alert', function (r) {
                                   $('#wait').hide();
                               });
                           }
                       },
                       error: function () {
                           jAlert('Loading Error', 'Error Message', function (r) {
                               $('#wait').hide();
                           });
                       }
                   });
               }

           } catch (e) {
               $('#wait').hide();
               alert(e);
           }
       }

   </script>

<%--  -------------------------------  aryan_new_code---------------------------------------------%>
    
 <script>
     function onRadioClick(value) {
         if (value === "student") {
             document.getElementById("studentDiv").style.display = "block";
             document.getElementById("staffDiv").style.display = "none";
         } else if (value === "staff") {
             document.getElementById("staffDiv").style.display = "block";
             document.getElementById("studentDiv").style.display = "none";
         }
     }

     // Example placeholder functions
     function searchStudent() {
         let code = document.getElementById("txtStudent").value;
         alert("Searching Student: " + code);
     }

     function searchStaff() {
         let code = document.getElementById("txtStaff").value;
         alert("Searching Staff: " + code);
     }
 </script>
    
    
    
<%--    ------------------------------------------------aryan_new_code-- ------------------------------------------%>


<%--    ------------------------------------------------DO_NOT_TOUCH-- ------------------------------------------%>

       <input type="hidden" id="StaffID" />
       <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
<%--    ------------------------------------------------DO_NOT_TOUCH-- ------------------------------------------%>


   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Administrator  >> Change Password</span>--%>

    <div class="form">
<div class="header" style="padding-left:0%;background-color:LIGHTSEAGREEN; font-family:Book Antiqua">
    <table align="center" style="font-size: 16px;">
        <tr>
            <td>
                <input type="radio" checked="checked" value="staff" id="rbtStaff" class="inputRadio"
                    name="menu" onclick="onRadioClick(this.value)" />
                &nbsp;&nbsp;STAFF&nbsp;&nbsp;
            </td>
            <td>
                <input type="radio" value="student" id="rbtStudent" class="inputRadio"
                    name="menu" onclick="onRadioClick(this.value)" />
                &nbsp;&nbsp;STUDENT&nbsp;&nbsp;
            </td>
        </tr>
    </table>
</div>

<!-- Staff Div -->
<div id="staffDiv" style="margin-top:20px; font-family:Book Antiqua; font-size:16px;">
    <table style="width: 100%; font-family:Book Antiqua" class="table table-bordered" id="tableAdd" align="center" border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 40%;">Department</td>
            <td style="width: 60%;">
                <select id="ddlDept" class="form-control input-sm" style="width: 225px;"></select>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">Designation</td>
            <td>
                <select id="ddlPost" class="form-control input-sm" style="width: 225px;"></select>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">Staff Name</td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 225px;" id="txtName" value="YYY" />
            </td>
        </tr>
        <tr>
            <td colspan="2" style="text-align: left;padding-left: 530px;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" onclick="getStaffData();" />
                <input type="button" class="btn btn-danger btn-sm" id="btnclear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-success btn-sm" id="btnexit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>

   <%-- <table style="width: 100%; font-family:Book Antiqua" class="table table-bordered" id="autoTable" align="center" border="0">
        <tr>
            <td style="width: 5%;" align="center"><input id="chkselectall" type="checkbox" /></td>
            <td align="center" style="color:Blue;">Sr. No</td>
            <%-- <td align="center" style="color:Blue;">Staff ID</td>--%>
            <%--<td align="left" style="color:Blue;">Staff Name</td>
            <td align="left" style="color:Blue;">Designation</td>
            <td align="center" style="color:Blue;">User ID</td>
            <td align="center" style="color:Blue;">Password</td>
            <td align="center" style="color:Blue;">Email</td>
            <td align="center" style="color:Blue;">Mobile No.</td>
        </tr>
    </table>--%>
    <table style="width: 100%; font-family:Book Antiqua" class="table table-bordered" id="autoTable" align="center" border="0">
    <tr>
        <td style="width: 5%;" align="center"><input id="chkselectall" type="checkbox" /></td>
        <td align="center" style="color:Blue;">Sr. No</td>
        <td align="left" style="color:Blue;">Staff Name</td>
        <td align="left" style="color:Blue;">Designation</td>
        <td align="center" style="color:Blue;">User ID</td>
        <td align="center" style="color:Blue;">Password</td>
        <td align="center" style="color:Blue;">Change Password</td>
    </tr>
</table>
</div>

<!-- Student Div -->
<%--<div id="studentDiv" style="margin-top:20px; text-align:center; font-family:Book Antiqua; font-size:16px; display:none;">
    <label for="txtStudent">Student Code/Name:</label>
    <input type="text" id="txtStudent" placeholder="Enter Student Code or Name" />
    <button onclick="searchStudent()">Search</button>
</div>--%>















        <%----------------------------------------------------------OLD_CODE-------------------------------------------------------------------------%>
      <%--  <table class="data-table" width="100%" id="table1" style=" font-family:Book Antiqua">
            
           
            <tr>
                <td class="Label" align="right">
                    User Name&nbsp;&nbsp;<span style="color:red;">*</span>
                </td>
                <td>
                    <%--<input type="text" id="txtUserName"  onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        onclick="this.value=''" class="inputText"/>--%>
                    <%--<input type="text" id="txtUserName"  onblur="DoBlur(this);" onfocus="DoFocus(this);" value='<%=Session["Name"]%> '" class="inputText"/ disabled="disabled">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    <span style="color:red;">Current Password&nbsp;&nbsp;*</span>
                </td>
                <td>
                    <input type="password" id="txtOldPassword" onclick="this.value=''" onblur="DoBlur(this);"
                        onfocus="DoFocus(this);" class="inputPassword" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    <span style="color:blue;">Type New Password&nbsp;&nbsp;</span><span style="color:red;">*</span>
                </td>
                <td>
                    <input type="password" id="txtNewPassword" onclick="this.value=''" onblur="DoBlur(this);"
                        onfocus="DoFocus(this);" class="inputPassword"/>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    <span style="color:blue;">Type Confirm Password&nbsp;&nbsp;</span><span style="color:red;">*</span>
                </td>
                <td>
                    <input type="password" id="txttConfirmPassword" onclick="this.value=''" onblur="DoBlur(this);"
                        onfocus="DoFocus(this);" class="inputPassword" />
                </td>
            </tr>           
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="return fnRequiredConfirmPassword();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>--%>

        <%----------------------------------------------------------OLD_CODE---------------------------------------------------------------------------%>
    </div>
</asp:Content>
