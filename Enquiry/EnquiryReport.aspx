<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="EnquiryReport.aspx.cs" Inherits="Enquiry_EnquiryReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<style>
.table
{
    
}
th
{
    font-weight:bold;
      border: 1px solid #dddddd;
      text-align:center;
      color:Blue;
    }
</style>
<%--=================================================================JAva script====================================================================--%>
  <script type="text/javascript" language="javascript">
      $(document).ready(function () {
          $("#txtStartDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
          $('#txtStartDate')[0].value = fngetDate();

          $("#txtEndDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
          $('#txtEndDate')[0].value = fngetDate();

          Enquiry();

          $('input[type="checkbox"]').on('change', function () {
              debugger;
              $('input[name="' + this.name + '"]').not(this).prop('checked', false);

              if ($("#chkinterest").is(":checked") == true) {

              }
              else if ($("#chlnotineterest").is(":checked") == true) {

              }
              else if ($("#chkwrong").is(":checked") == true) {

              }
              else if ($("#chkadmitted").is(":checked") == true) {

              }
              else if ($("#chkall").is(":checked") == true) {

              }
          });
      });


      function Disable() {
          debugger;
          if ($('#Select2 option:selected').val()== "3") {
              debugger;
              $('#Select3').attr('disabled', 'disabled');
          }
          else {
              $('#Select3').show();
          }
      }

      function statandard() {
          debugger;
          $.ajax({
              type: "POST",
              data:"{}",
              url: "EnquiryReport.aspx/Getstatndards",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  debugger;
                  $("#ddlstd").empty();
                  $("#ddlstd").append("<option value='0'>YYY</option>");
                  $.each(JSON.parse(msg.d), function (index, obj) {
                      $("#ddlstd").append("<option value='" + obj.std_code + "'>" + obj.standard_name + "</option>");
                  });
              },
              error: function (msg) {
                  jAlert('Statndard cannot be added. Try again.', 'Error Message', function (r) {
                  });
              }
          });
      }

      statandard();

      function GetCourse() {
          debugger;
          $.ajax({
             data:"{}",
              type: "POST",
        
              url: "EnquiryReport.aspx/GetCours",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  debugger;
                  $("#ddlcourse").empty();
                  $("#ddlcourse").append("<option value='0'>YYY</option>");
                  $.each(JSON.parse(msg.d), function (index, obj) {
                      $("#ddlcourse").append("<option value='" + obj.ID + "'>" + obj.Course_name + "</option>");
                  });
              },
              error: function (msg) {
                  jAlert('Course cannot be added. Try again.', 'Error Message', function (r) {
                  });
              }
          });
      }

      GetCourse();

      function Enquiry() {
          debugger;
          $.ajax({
              type: "POST",
              data: "{type:'" + $('#Select2 option:selected').text() + "'}",
              url: "EnquiryReport.aspx/GetEnquiry",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  debugger;
                  $("#Select3").empty();
                  $("#Select3").append("<option value='0'>YYY</option>");
                  $.each(JSON.parse(msg.d), function (index, obj) {
                  $("#Select3").append("<option value='" + obj.Enquiry + "'>" + obj.self  + "</option>");
                  });
              },
              error: function (msg) {
                  jAlert('Enquiry cannot be added. Try again.', 'Error Message', function (r) {
                  });
              }
          });
      }

      function fninsert() {
          debugger;
          $('#wait').show();
          $.ajax({
              type: "POST",
              data: "{startdate:'" + $('#txtStartDate')[0].value + "',enddate:'" + $('#txtEndDate')[0].value + "',Standard:'" + $('#ddlstd option:selected')[0].value + "',Course:'" + $('#ddlcourse option:selected')[0].value + "',year:'" + $("input[name='year']:checked").val() + "'}",
              url: "EnquiryReport.aspx/InsertUpdate",
              contentType: "application/json; charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  debugger;
                  if (msg != "null" && msg != null) {
                      if (msg.d != "null" && msg.d != null) {
                          if (msg.d.length > 0) {
                              deleteRow('autocompleteTable1');
                              addTableRow('#autocompleteTable1', msg);
                           
                              $("#wait").hide();
                          }
                          else {
                              $("#wait").hide();
                              jAlert('Record not found.', 'Information Message', function (r) {
                                  $('#txtstartdate').focus();
                              });
                          }
                      }
                  }
              },
              error: function (msg) {
                  alert(msg.d);
                  $("#wait").hide();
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
                  var n = 12;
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
                              tds += "<td style='width:8%;'align='center' >";
                              tds += msg.d[z].ID;
                              tds += "</td>";
                              break;
                          case 2:
                              tds += "<td style='width:7%;'align='center' >";
                              tds += msg.d[z].Date
                              tds += "</td>";
                              break;
                          case 3:
                              tds += "<td style='width:18%;'align='center' >";
                              tds += msg.d[z].Name;
                              tds += "</td>";
                              break;
                          case 4:
                              tds += "<td style='width:7%;'align='center' >";
                              tds += msg.d[z].FatherMobile + ',' + msg.d[z].MotherMobile;
                              tds += "</td>";
                              break;
                          case 5:
                              tds += "<td style='width:8%;'align='center' >";
                              tds += msg.d[z].SelfMobile;
                              tds += "</td>";
                              break;
                          case 6:
                              tds += "<td style='width:7%;'align='center' >";
                              tds += msg.d[z].Classname;
                              tds += "</td>";
                              break;
                          case 7:
                              tds += "<td style='width:7%;'align='center' >";
                              tds += msg.d[z].Subject;
                              tds += "</td>";
                              break;

                          case 8:
                              tds += "<td style='width:7%;'align='center' >";
                              tds += msg.d[z].Acadmicyear;
                              tds += "</td>";
                              break;
                          case 9:
                              tds += "<td style='width:12%;'align='center' >";
                              tds += msg.d[z].Reference;
                              tds += "</td>";
                              break;
                          case 10:
                              tds += "<td style='width:7%;'align='center' >";
                              tds += msg.d[z].Remark2;
                              tds += "</td>";
                              break;
                          case 11:
                              tds += "<td style='width:7%;'align='center' >";
                              tds += msg.d[z].Datenew; 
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

      function ShowmodaldialogueBox() {
          debugger;
          $.ajax({
              type: "post",
              url: "EnquiryReport.aspx/viewfile",

              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  window.open('../Reports/ReportViewer.aspx?filename=EnquiryReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
              },
              error: function (msg) {
              }
          });
      }
  </script>

<%--=================================================================HTML====================================================================--%>
  <input type="hidden" value="STOCK" class="pageHead"  />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Enquiry >>Enquiry Reports </span>
    <table style="width: 100%; text-transform:uppercase;font-family: Book Antiqua;" class="data-table" id="tableAddition" align="right"
        border="0">
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 45px ;">
          <b>  Start Date :</b> 
            </td>
            <td style="vertical-align: middle; text-align: center; width:50px;">
              <input type="text" class="form-control input-sm" style="width: 140px;" id="txtStartDate" placeholder="DD/MM/YYYY" />
              </td>
                <td style="vertical-align: middle; text-align: center; width: 80px ;">
           <b>  End Date :</b>
            </td>
            <td style="vertical-align: middle; text-align: right; width:50px;">
              <input type="text" class="form-control input-sm" style="width:200px;" id="txtEndDate" placeholder="DD/MM/YYYY" />
              </td>
        </tr>
        <tr>
      <td class="Label" align="right" style="width: 40%; text-transform:uppercase;">
             <b>Standard</b>&nbsp;&nbsp;
                </td>
                   <td>
                     <select id="ddlstd" class="form-control input-sm" style="width: 140px;">
                       <option value="1">YYY</option>
                         </select>
                           </td>
      <td class="Label" align="right" style="width: 40px; text-align:center; text-transform:uppercase;">
                  <b>Course</b>&nbsp;&nbsp;
                </td>
                  <td>
                    <select id="ddlcourse" class="form-control input-sm" style="width: 200px;">
                      <option value="1">YYY</option>
                       </select>
                        </td>
                          </tr>
            <tr>
      <td class="Label" align="right" style="width: 40%; text-transform:uppercase;">
                  <b>Type Of Enquiry</b>&nbsp;&nbsp;
                    </td>
                 <td>
                    <select id="Select2" class="form-control input-sm" style="width: 140px;" onchange="Disable();">
                      <option value="1">YYY</option>
                       <option value="2">By Reference</option>
                        <option value="3">By Self</option>
                    </select>
                </td>
      
      <td class="Label" align="right" style="width: 40%; text-align:center; text-transform:uppercase;">
                  <b>Marketing Agent</b>&nbsp;&nbsp;
                </td>
                 <td>
                    <select id="Select3" class="form-control input-sm" >
                    <option value="1">YYY</option>
                    </select>
                  </td>
                    </tr>
                      <tr>
           <td class="Label" align="right" style="width: 10%; padding-right:20px;">
                  <b>REPORT OF</b>&nbsp;&nbsp;
                </td>
                <td colspan="3" align="left" style="PADDING-RIGHT: 150px;">
                   <input type="checkbox" id="chkinterest" name="year" value="1" checked="checked"/>
                <b> Interested</b>&nbsp;&nbsp;&nbsp;&nbsp
                  <input type="checkbox" id="chlnotineterest" name="year" value="2"  style="padding-right:50px;" />
                <b> Not Interested</b>&nbsp;&nbsp;&nbsp;&nbsp
                <input type="checkbox" id="chkwrong" name="year" value="3" style="padding-right:455px;"/>
                 <b>Wrong Data</b>&nbsp;&nbsp;&nbsp;&nbsp
               <input type="checkbox" id="chkadmitted" name="year" value="4" />
                 <b> Admitted</b>&nbsp;&nbsp;&nbsp;&nbsp  
               <input type="checkbox" id="chkall" name="year" value="5" />
                 <b> all</b> &nbsp;&nbsp;&nbsp;&nbsp
                </td></tr>
               </table>
             <table class="data-table" id="table4" style=" width:100%; font-family: Book Antiqua;">
               <tr id="trbutton">
                <td colspan="4" align="center">
                    <input type="button" id="btnSubmit" class="btn btn-primary" value="Submit" onclick="fninsert();"/>
                      <input class="btn btn-info"  id="btndisplayandprint" value="DISPLAY & PRINT" type="button" onclick="ShowmodaldialogueBox()" />
                      <asp:Button ID="Button1" class="btn btn-warning" runat="server" Text="Download (EXCEL)" OnClick="Button1_Click" Enabled="true"/>
                    <input type="button" id="btnClear" class="btn btn-success" value="Clear" onclick="window.location.reload();"/>
                    <input type="button" id="btnexit" class="btn btn-danger" value="Exit" onclick="window.location='../Home/HomPg.aspx'" />
                     </td>
                      </tr>
                        </table>
                     <table class="data-table"  id="autocompleteTable1" style=" width:100%; text-transform : uppercase; text-align:center;font-family: Book Antiqua;" >
                                 <tr >
                                    <th>Sr.No</th>
                                    <th>Enquiry Code</th> 
                                    <th>Date</th> 
                                    <th>Student name </th>
                                  <%-- <th>Father Name</th>--%>    
                                    <th>Father Mobile No </th>
                                    <th> Student Mobile No</th> 
                                    <th>Standard</th> 
                                    <th>Course</th>
                                    <th>Academic Year</th> 
                                    <th>Type Of Enquiry</th>
                                    <th>Report Of</th> 
                                     <th>LAst called</th> 
                                 </tr>
                                 </table>
                    </asp:Content>

