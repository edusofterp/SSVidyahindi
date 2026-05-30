<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="holidaylistforparent.aspx.cs" Inherits="ParentsLogin_holidaylistforparent" %>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        debugger;
        existhlydetail("0");
    });
    function existhlydetail(id) {
        debugger;
        $.ajax({
            type: "POST",
            data: "{ID:'" + id + "'}",
            url: "holidaylistforparent.aspx/existholydetail",
            contentType: "application/json; charset=utf-8",
            datatype: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    deleteRow("autocompleteTable");
                    $('#autocompleteTable').show();
                    addTableRowDetails('#autocompleteTable', msg);
                }
                else
                {
                    jAlert('No Data found', 'Information Message', function (r) { $('#txtorgid').focus(); });
                }
            },

            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
            }
        });
    }

    function addTableRowDetails(jQtable, msg) {
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);
        //            var Access = '<%= Session["Access"] %>';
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
                            tds += "<td style='width:5%;' align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                       

                        case 2:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[z].BatchFor;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[z].ClassFor;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:15%;' align='center' >";
                            tds += msg.d[z].ClassGroup;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:25%;' align='center' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                     


                    }
                }
                tds += '</tr>';
                if ($('tbody', this).length > 0)
                    $('tbody', this).append(tds);
                else
                    $(this).append(tds);
            });
        }
        $('#autocompleteTable input:text').each(function (index) {
            var textbox = $(this)[0];
        });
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
</script>
    <table align="center" class="table table-condensed table-bordered data-table" style="width: 80%;"
        id="autocompleteTable">
        <tr align="center" style=" color:Blue;">
            <td style="width: 5%; font-weight: bold;" align="center">
                Sr.No.
            </td>
            <td style="width: 5%; font-weight: bold;" align="center">
                Date
            </td>
            <td style="width: 5%; font-weight: bold;" align="center">
                Day
            </td>
            <td style="width: 5%; font-weight: bold;" align="center">
                Holiday
            </td>
          
        </tr>
    </table>
</asp:Content>
