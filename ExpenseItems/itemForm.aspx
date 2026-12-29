<%@ Page language="c#" Codebehind="itemForm.aspx.cs" AutoEventWireup="True" Inherits="expenseItems.itemForm" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML XMLNS:KESCO>
	<HEAD>
		<title>itemForm</title>
		<meta http-equiv="X-UA-Compatible" content="IE=edge" >
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">

        
        
       
		<script language="javascript">

<!--
            function _saveDocument() {
                id = 0;
                //alert(wsdirectCollectValues("columnName","value", "dbType"));
                if (!checkNecessaryFields()) return;

                if (vID = kescoParams_get('id'))
                    id = vID[2];

                event.srcElement.disabled = true;

                //alert(wsdirectCollectValues("columnName","value", "dbType"));
                //return;

                var obj = wsdirect('srv.asmx', 'Save', new Array('id', id, 'data', wsdirectCollectValues("columnName", "value", "dbType")));
                if (obj.error) alert(obj.errorMsg);
                //else window.navigate("itemForm.aspx?id="+obj.value);
                //else location.href = "itemForm.aspx?id="+obj.value;

                //event.srcElement.disabled=false;
                SetDlgRez(1);
                window.opener = this;
                window.close();
            }

            function _deleteDocument() {
                if (vID = kescoParams_get('id'))
                    id = vID[2];

                event.srcElement.disabled = true;

                var obj = wsdirect('srv.asmx', 'Delete', new Array('id', id));
                if (obj.error) alert(obj.errorMsg);
                SetDlgRez(1);
                window.opener = this;
                window.close();
            }

            function _sync() {
                if (vID = kescoParams_get('id')) {
                    id = vID[2];
                    location.href += "&1s=" + id;
                }
            }

            function _sync1s() {                  
                window.showModalDialog(uri_1s, null, "dialogheight:500px;dialogwidth:500px;resizable:yes;scroll:yes");
            }
//-->
        </script>
	</HEAD>

	<body MS_POSITIONING="GridLayout">

		<form id="Form1" method="post" runat="server">

			<table width="100%">
				<tr>
					<td align="right" width="10%"><nobr>Статья родитель:</nobr></td><td><input id="parent" type="hidden" kescoType="select" style="WIDTH: 100%" runat="server" allownulls="true" funcCount="Search" funcCaption="GetCaption" dbType="8"></td>
				</tr>
				<tr>
					<td align="right" width="10%"><nobr>Название статьи:</nobr></td><td><input id="name" type="hidden" kescoType="string" style="WIDTH: 100%" runat="server" dbType="22"></td>
				</tr>
				<tr>
					<td align="right" width="10%"><nobr>Вид расходов:</nobr></td><td><input id="List1C" type="hidden" kescoType="list" style="WIDTH: 100%" runat="server" allownulls="false" dbType="8"></td>
				</tr>
				<tr>
					<td colspan="2" runat="server" align="right"><KESCO:UTCZONE><span id="changed" runat="server"></span></KESCO:UTCZONE></td>
				</tr>
				<tr>
					<td colspan="2" align="center"><input type="button" value="Сохранить" onclick="_saveDocument()"><input type="button" value="Удалить" onclick="_deleteDocument()"><input type="button" value="Отмена" onclick="window.close();"></td>
				</tr>
				<tr id="row1s" runat="server">
					<td colspan="2" align="center"><input type="button" value="Перенести в 1С" onclick="_sync()"></td>
				</tr>
                <tr id="row1sAdv"  runat="server">
                    <td colspan="2" align="center">
                        <input type="button" style="background: buttonface url(/Styles/1s.gif) no-repeat left center; width: 120px; height: 30px; padding-top:3px;" value=" Экспорт в 1С" onclick="_sync1s();">
                    </td>
                </tr>
			</table>

		</form>

        <script src='/styles/js/jquery-1.12.4.min.js?v=<%=styles_cache %>' type='text/javascript'></script>
        <script src='/styles/json2.js?v=<%=styles_cache %>' type='text/javascript'></script>
        <script src='/styles/js/jquery.cookie.js?v=<%=styles_cache %>' type='text/javascript'></script>
        <script src='/styles/js/Kesco.js?v=<%=styles_cache %>' type='text/javascript'></script>

        <script language="javascript">
            try { { uri_1s = '<%=uri_1S%>'; } } catch (e) { { } }
            try { { kescoDomain = '<%=domain%>'; } } catch (e) { { } }
            try { { Kesco.globals.settingsFormLocation = '<%=Kesco.Lib.Web.Config.Settings.settings_form_location%>'; } } catch (e) { { } }
            try { { Kesco.globals.settingsFormLocationAdv = '<%=Kesco.Lib.Web.Config.Settings.settings_form_location_adv%>'; } } catch (e) { { } }
            try { { Kesco.globals.version = '<%=version%>'; } } catch (e) { { } }
        </script>

	</body>
</HTML>
