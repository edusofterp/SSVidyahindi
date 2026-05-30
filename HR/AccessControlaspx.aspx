<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="AccessControlaspx.aspx.cs" Inherits="Templates_AccessControlaspx"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
/* Main Table */
#dataTable {
    width: 100%;
    border-collapse: separate;
    border-spacing: 0 8px;
    font-family: 'Segoe UI', sans-serif;
}

/* All rows */
#dataTable tr {
    transition: all 0.25s ease;
}

/* Parent Row */
#dataTable > tr.even td {
    background: linear-gradient(135deg, #667eea, #764ba2);
    color: #fff;
    font-weight: 600;
    border-radius: 10px;
    padding: 10px;
}

/* Child Rows */
#dataTable table tr td {
    background: #f8f9ff;
    border-radius: 8px;
    padding: 8px 10px;
    color: #2c3e50;
}

/* Checkbox Styling */
#dataTable input[type="checkbox"] {
    width: 18px;
    height: 18px;
    accent-color: #5a67d8;
    cursor: pointer;
    transition: 0.2s;
}

#dataTable input[type="checkbox"]:hover {
    transform: scale(1.2);
}

/* Indentation Line */
#dataTable table {
    margin-left: 25px;
    border-left: 3px solid #dcdcdc;
    padding-left: 15px;
}


    </style>
    <script type="text/javascript" language="javascript">
        var AllMenus = [];
    $(document).ready(function(){
        BindGroupName();
//        onclickMenu(60);
       // GetMenuDetail(0,'dataTable');
        LoadAllMenus();
    })

        function LoadAllMenus() {

            $.ajax({
                type: "POST",
                url: "AccessControlaspx.aspx/GetAllMenus",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    AllMenus = msg.d;

                    $('#dataTable').html("");   // clear table
                    BuildMenu(0, "dataTable");  // start from parent 0
                }
            });
        }
        function BuildMenu(parentId, tableID) {

            var filtered = AllMenus.filter(x => x.ParentID == parentId);

            if (filtered.length == 0)
                return;

            var table = $("#" + tableID);

            for (var i = 0; i < filtered.length; i++) {

                var row = "<tr class='even'>";
                row += "<td style='width:5%;' align='right'>";
                row += "<input id='Checkbox" + filtered[i].MenuID + "' type='checkbox' value='" + filtered[i].MenuID + "' onclick='CheckBoxFunction(this)' />";
                row += "</td>";
                row += "<td style='width:95%;' align='left'>" + filtered[i].MenuName + "</td>";
                row += "</tr>";

                table.append(row);

                if (filtered[i].ChildCount > 0) {

                    var childTableRow = "<tr>";
                    childTableRow += "<td></td>";
                    childTableRow += "<td>";
                    childTableRow += "<table id='tbl" + filtered[i].MenuID + "' width='100%'></table>";
                    childTableRow += "</td>";
                    childTableRow += "</tr>";

                    table.append(childTableRow);

                    BuildMenu(filtered[i].MenuID, "tbl" + filtered[i].MenuID);
                }
            }
        }

    //Bind Group Name
     function BindGroupName()
     {
        $.ajax(
         {
             type: "POST",
             url: "CreateUser.aspx/GetGroups",
             data: "{}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function(msg) {
                 $('#ddlGroupName').get(0).options.length = 0;
                 $('#ddlGroupName').get(0).options[0] = new Option("Select", "0");
                 $.each(msg.d, function(index, item) {
                     $('#ddlGroupName').get(0).options[$('#ddlGroupName').get(0).options.length] = new Option(item.GroupName, item.GroupId);
                 });
                 $('#ddlGroupName').bind("change", function(){
                    ClearForm();
                    $('#tduserName')[0].innerText="Access for [" + $('#ddlGroupName option:selected')[0].innerHTML + "] Group" 
                     $('#tduserName')[0].textContent = "Access for [" + $('#ddlGroupName option:selected')[0].innerHTML + "] Group"
                    BindUserName($(this).val());
                 })
             },
             error: function() {
                 alert("Failed to load group name.");
             }
         });
      }
      //Bind User Name
     function BindUserName(GroupID)
     {
        $.ajax(
         {
             type: "POST",
             url: "AccessControlaspx.aspx/GetuserName",
             data: "{strGroupId:'"+GroupID+"'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function(msg) {
                 $('#ddlUserName').get(0).options.length = 0;
                 $('#ddlUserName').get(0).options[0] = new Option("ALL", "0");
                 $.each(msg.d, function(index, item) {
                     $('#ddlUserName').get(0).options[$('#ddlUserName').get(0).options.length] = new Option(item.UserName + '-' + item._Stdand, item.UserId);
                 });
                 $('#ddlUserName').bind("change", function(){
                    if($(this).val()=="0"){
                        $('#tduserName')[0].innerText = "Access for [" + $('#ddlGroupName option:selected')[0].innerHTML +"] Group.";
                    }
                    else{
                        fnDisabledAdministratortool();
                        ClearForm();
                        fnCheckAssignmenu($(this).val());
                        
                        $('#tduserName')[0].innerText = "Access for " + $('#ddlUserName option:selected')[0].innerHTML + " of [" + $('#ddlGroupName option:selected')[0].innerHTML +"] Group.";
                        $('#tduserName')[0].textContent = "Access for " + $('#ddlUserName option:selected')[0].innerHTML + " of [" + $('#ddlGroupName option:selected')[0].innerHTML +"] Group.";
                    }
                 })
             },
             error: function() {
                 alert("Failed to load group name.");
             }
         });
      }
      //Get Parent menu details
      function GetMenuDetail(ParentID,tableID)
      {
        $.ajax({
            type:"POST",
            url:"AccessControlaspx.aspx/GetMenu",
            data:"{ParentId:'"+ParentID+"'}",
            contentType:"application/json; charset=utf-8",
            dataType:"json",
            success:function(msg){
                if(msg.d.length > 0 )
                {
                    addTableRow($('#'+tableID),msg,2);
                    AddChildMenu(msg);
                }
            },
            error:function(){
                //alert('Error occured load.')
            }
        });
      }
     //add /del col in table
      function addTableRow(jQtable,msg,tdNumber){
         jQtable.each(function(){
              var $table = $(this);
              // Number of td's in the last table row         
              var n = tdNumber;//$('tr:last td', this).length +1;    
              var tds = "<tr class='even'>";
             
              for(var z = 0; z < msg.d.length;z++){         
                  for(var i = 0; i < n; i++){             
                    switch(i)
                    {
                        case 0:
                             tds += "<td style='width:5%;'align='right' >";
                             tds +="<input id='Checkbox"+msg.d[z].MenuID+"' type='checkbox' value="+msg.d[z].MenuID+" class='Label' onclick='CheckBoxFunction(this);'  /></td>";                      
                        break;
                        case 1:
                             tds += "<td class='Label' style='width:15%;' align='left'>"+msg.d[z].MenuName+'</td>';
                        break;
                      }
                    }
                   tds += '</tr>';
                   if(msg.d[z].ChildCount > 0 ){
                        tds += "<tr align='left'><td style='width:2%;'></><td style='width:40%;' align='left'><table border='1' id='tbl"+msg.d[z].MenuID+"'></table> </td></tr>";
                   }
               }         
              if($('tbody', this).length > 0){             
                 $('tbody', this).append(tds);         
              }
              else{             
                 $(this).append(tds);         
              }
          }); 
        }
        function AddChildMenu(msg)
        {
            for(var w=0;w< msg.d.length;w++){
              GetMenuDetail(msg.d[w].MenuID,'tbl'+msg.d[w].MenuID);
          }
        }
        //Check Child check boxes
        function CheckBoxFunction(fld)
        {
         if($('#ddlGroupName option:selected').val()!="0"){
//            if($('#ddlUserName option:selected').val()!="0"){
                if($('#ddlUserName option:selected').val()!="1"){
                if(fld.checked==true){
                    if($('#HiddenCheckedCheckbox')[0].value=="")
                    {
                        $('#HiddenCheckedCheckbox')[0].value= fld.value;
                    }
                    else{
                            $('#HiddenCheckedCheckbox')[0].value=$('#HiddenCheckedCheckbox')[0].value+","+ fld.value;
                    }
                }
                else
                {
                    //Remove checkbox value
                    if($('#HiddenCheckedCheckbox')[0].value!=""){
                        var arr = $('#HiddenCheckedCheckbox')[0].value.split(",");
                        $('#HiddenCheckedCheckbox')[0].value="";
                        if(arr.length > 0)
                        {
                            for(var z=0;z < arr.length;z++)
                            {
                                if(fld.value!= arr[z]){
                                    if($('#HiddenCheckedCheckbox')[0].value==""){
                                        $('#HiddenCheckedCheckbox')[0].value= arr[z];
                                    }
                                    else{
                                        $('#HiddenCheckedCheckbox')[0].value=$('#HiddenCheckedCheckbox')[0].value+","+ arr[z];
                                    }
                                }
                            }
                        }
                    }
                }
                $.ajax({
                    type:"POST",
                    url:"AccessControlaspx.aspx/GetMenu",
                    data:"{ParentId:"+fld.value+"}",
                    contentType:"application/json; charset=utf-8",
                    dataType:"json",
                    success:function(msg){
                        if(msg.d.length > 0 ){
                            document.body.style.cursor="wait";
                            for(var i=0;i < msg.d.length;i++)
                            {
                                var Ele = "Checkbox" + msg.d[i].MenuID;
                                var Chk = document.getElementById(Ele);
                                if (Chk != null) 
                                {
                                    if(fld.checked==true){
                                        Chk.checked = true;
                                        //add checkbox value
                                        if($('#HiddenCheckedCheckbox')[0].value==""){
                                            $('#HiddenCheckedCheckbox')[0].value= Chk.value;
                                        }
                                        else{
                                                $('#HiddenCheckedCheckbox')[0].value=$('#HiddenCheckedCheckbox')[0].value+","+ Chk.value;
                                        }
                                     }
                                     else
                                     {
                                        Chk.checked = false;
                                        //Remove checkbox value
                                        if($('#HiddenCheckedCheckbox')[0].value!="")
                                        {
                                            var arr = $('#HiddenCheckedCheckbox')[0].value.split(",");
                                            $('#HiddenCheckedCheckbox')[0].value="";
                                            if(arr.length > 0){
                                                for(var z=0;z < arr.length;z++){
                                                    if(Chk.value!= arr[z]){
                                                        if($('#HiddenCheckedCheckbox')[0].value==""){
                                                            $('#HiddenCheckedCheckbox')[0].value= arr[z];
                                                        }
                                                        else{
                                                            $('#HiddenCheckedCheckbox')[0].value=$('#HiddenCheckedCheckbox')[0].value+","+ arr[z];
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                     }
                                     //check all child checkbox
                                     CheckBoxFunction(Chk)   
                                }
                            } 
                            document.body.style.cursor="default";
                        }else{
                              fnCheckParent(fld);
                        }
                    },
                    error:function(){
                        alert('Check Box Error occured.')
                    }
                });
                }
                else{
                    jAlert('Cannot change admin user access right.', 'Information Message', function(r){
                        $('#ddlUserName').focus();
                        fld.checked=true;
                     });
                }
             }
//             else{
//                 jAlert('Plz select user name to assign menu access', 'Information Message', function(r){
//                    $('#ddlUserName').focus();
//                    fld.checked=false;
//                 });
//             }      
//          }
          else{
             jAlert('Plz select group name to assign menu access', 'Warnning Message', function(r){
                $('#ddlGroupName').focus();
                fld.checked=false;
             });
          }
        }
        function fnCheckParent(checkbox)
        {
                $.ajax({
                    type:"POST",
                    url:"AccessControlaspx.aspx/GetMenuChildParent",
                    data:"{ParentId:"+checkbox.value+"}",
                    contentType:"application/json; charset=utf-8",
                    dataType:"json",
                    success:function(msg){
                        if(msg.d.length > 0 )
                        {
                            document.body.style.cursor="wait";
                            for(var i=0;i < msg.d.length;i++){
                                var Ele = "Checkbox" + msg.d[i].MenuID;
                                var Chk = document.getElementById(Ele);
                                if (Chk != null) {
                                    if(checkbox.checked==true)
                                    {
                                        Chk.checked = true;
                                        if($('#HiddenCheckedCheckbox')[0].value==""){
                                            $('#HiddenCheckedCheckbox')[0].value= Chk.value;
                                        }
                                        else{
                                            $('#HiddenCheckedCheckbox')[0].value=$('#HiddenCheckedCheckbox')[0].value+","+ Chk.value;
                                        }
                                     }
                                     else{
                                        Chk.checked = false;
                                        if($('#HiddenCheckedCheckbox')[0].value!=""){
                                            var arr = $('#HiddenCheckedCheckbox')[0].value.split(",");
                                            $('#HiddenCheckedCheckbox')[0].value="";
                                            if(arr.length > 0){
                                                for(var z=0;z < arr.length;z++){
                                                    if(Chk.value!= arr[z]){
                                                        if($('#HiddenCheckedCheckbox')[0].value==""){
                                                            $('#HiddenCheckedCheckbox')[0].value= arr[z];
                                                        }
                                                        else{
                                                            $('#HiddenCheckedCheckbox')[0].value=$('#HiddenCheckedCheckbox')[0].value+","+ arr[z];
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                     }
                                     fnCheckParent(Chk)   
                                }
                            } 
                            document.body.style.cursor="default";
                        }
                    },
                    error:function(){
                        alert('Check Box Error occured.')
                    }
                });
        }
        function fnCheckAssignmenu(UserID)
        {

            $.ajax({
                type: "POST",
                url: "AccessControlaspx.aspx/GetMenuAssign",
                data: "{UserID:" + UserID + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {

                        alert('Menu Access Already Given.')

                        document.body.style.cursor = "wait";
                        for (var i = 0; i < msg.d.length; i++) {
                            var Ele = "Checkbox" + msg.d[i].MenuID;
                            var Chk = document.getElementById(Ele);
                            if (Chk != null) {
                                Chk.checked = true;
                                //add checkbox value
                                if ($('#HiddenCheckedCheckbox')[0].value == "") {
                                    $('#HiddenCheckedCheckbox')[0].value = Chk.value;
                                }
                                else {
                                    $('#HiddenCheckedCheckbox')[0].value = $('#HiddenCheckedCheckbox')[0].value + "," + Chk.value;
                                }
                            }
                        }
                        document.body.style.cursor = "default";
                    }
                },
                error: function (msg) {
                    alert('Check Box Error occured.')
                }
            });
        }        
        function ClearForm(){
            $('#dataTable input:checkbox').each(function(){
                $(this).prop("checked",null);
            });
            $('#HiddenCheckedCheckbox')[0].value="";
        }
        function fnDisabledAdministratortool()
        {
            $.ajax({
                    type:"POST",
                    url:"AccessControlaspx.aspx/GetAdminMenu",
                    data:"{}",
                    contentType:"application/json; charset=utf-8",
                    dataType:"json",
                    success:function(msg){
                        if(msg.d.length > 0 ){
                          for(var z=0;z < msg.d.length;z++){
                            if($('#ddlUserName option:selected').val()!="1"){
                                $('#Checkbox'+msg.d[z].MenuID).attr({disabled:"disabled",style:"background-color:Red;"});
                            }
                            else{
                                $('#Checkbox'+msg.d[z].MenuID).attr({style:"background-color:Window;"});
                                $('#Checkbox'+msg.d[z].MenuID).prop("disabled",null);
                            }
                          }   
                        }
                    },
                    error:function(){
                        alert('Error occured disabled.')
                    }
            });
        }
        function fnInsert()
        {
           if($('#HiddenCheckedCheckbox')[0].value!=""){
                var arr = $('#HiddenCheckedCheckbox')[0].value.split(",");
                $('#HiddenCheckedCheckbox')[0].value="";
                if(arr.length > 0)
                {
                    for(var z=0;z < arr.length;z++)
                    {
                        if($('#HiddenCheckedCheckbox')[0].value==""){
                            $('#HiddenCheckedCheckbox')[0].value= arr[z];
                        }
                        else{
                            var duparr = $('#HiddenCheckedCheckbox')[0].value.split(",");
                            var IsDuplicate = false;
                            for(var i=0;i < duparr.length;i++){
                                if(arr[z]==duparr[i]){
                                    IsDuplicate=true;
                                    break;
                                }
                            } 
                            if(!IsDuplicate){
                               $('#HiddenCheckedCheckbox')[0].value=$('#HiddenCheckedCheckbox')[0].value+","+ arr[z];
                            }   
                        }
                    }
                }
            }
            $('#btnsubmit').prop('disabled','disabled');
            if($('#HiddenCheckedCheckbox')[0].value!=""){
                $.ajax({
                    type:"POST",
                    url:"AccessControlaspx.aspx/InsertDetails",
                    data:"{MenuID:'"+$('#HiddenCheckedCheckbox')[0].value+"',GroupID:"+$('#ddlGroupName option:selected').val()+",UserID:"+$('#ddlUserName option:selected').val()+"}",
                    contentType:"application/json; charset=utf-8",
                    dataType:"json",
                    success:function(msg)
                    {
                        if(msg.d.length > 0 )
                        {
                                
                           jAlert('Record inserted.', 'Information Message', function(r)
                           {
                            ClearForm();
                            $('#ddlGroupName').val("0");$('#ddlUserName').val("0");
                           });  
                        }
                    },
                    error:function()
                    {
                        alert('Error occured insert.')
                    }
                });
            }
            else{
             jAlert('Plz select menu', 'Warnning Message', function(r){
             }); 
            }
        }
        
     
    </script>

    <input type="hidden" id="HiddenCheckedCheckbox" enableviewstate="true" />
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       HR  >> Menu Access Management</span>--%>
  
    <div class="form">
        <table cellpadding="4" class="data-table" cellspacing="4" width="100%" id="table1">
            
            <tr>
                <td class="Label" align="right" style="width:40%;">
                    Group Name&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlGroupName" style="width: 50%;">
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    User&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlUserName" style="width: 50%;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="2" style="height: 10px;text-align:center;" id="tduserName" class="header">
                    Access for
                </td>
            </tr>
           <tr>
                <td colspan="2">
                    <div class="menu-wrapper" style="overflow: auto; height: auto; width:100%;">
                        <table id="dataTable" border="1" cellpadding="0" cellspacing="1" width='100%' class="data-table">
                        
                        </table>
                    </div>


                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnInsert();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
