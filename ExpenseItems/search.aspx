<%@ Register TagPrefix="iewc" Namespace="Microsoft.Web.UI.WebControls" Assembly="Microsoft.Web.UI.WebControls" %>
<%@ Page language="c#" Codebehind="search.aspx.cs" AutoEventWireup="True" Inherits="expenseItems.search" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Статьи затрат</title>
	<meta http-equiv="X-UA-Compatible" content="IE=edge" >
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">

        <script src='/styles/js/jquery-1.12.4.min.js?v=<%=styles_cache %>' type='text/javascript'></script>
        <script src='/styles/json2.js?v=<%=styles_cache %>' type='text/javascript'></script>
        <script src='/styles/js/jquery.cookie.js?v=<%=styles_cache %>' type='text/javascript'></script>
        <script src='/styles/js/Kesco.js?v=<%=styles_cache %>' type='text/javascript'></script>

        <script type="text/javascript">

            try { { kescoDomain = '<%=domain%>'; } } catch (e) { { } }
            try { { Kesco.globals.settingsFormLocation = '<%=Kesco.Lib.Web.Config.Settings.settings_form_location%>'; } } catch (e) { { } }
            try { { Kesco.globals.settingsFormLocationAdv = '<%=Kesco.Lib.Web.Config.Settings.settings_form_location_adv%>'; } } catch (e) { { } }
            try { { Kesco.globals.version = '<%=version%>'; } } catch (e) { { } }
        </script>

	</HEAD>
	<body MS_POSITIONING="GridLayout" style="OVERFLOW: hidden">
		<form id="Form1" method="post" runat="server">
			<table width="100%" height="100%">
				<tr height="100%">
					<td>
						<div style="OVERFLOW: auto; HEIGHT: 100%">
							<iewc:treeview id="tView" style="Z-INDEX: 101" runat="server" EnableViewState="false"></iewc:treeview>
						</div>
					</td>
				</tr>
				<tr id="trNewItem" height="10" style="DISPLAY: none">
					<td id="NewItem">
						<INPUT onclick="newItem();" type="button" value="Создать...">
					</td>
				</tr>
				<tr id="trButtons" height="0px" style="DISPLAY: none">
					<td id="buttons">
						<INPUT id="bSave" onclick="kescoTree_Save();" type="button" value="Сохранить"> 
						<INPUT onclick="exitForm();" id="bCancel" type="button" value="Отмена">
					</td>
				</tr>
			</table>
		</form>

		<script language="javascript">
<!--

    autoGenerateButtons(document.all("buttons"));
    SetDlgRez(0);
    window.focus();
    document.all('tView').focus();

    var cNodesFromQString;
    var cExpNodesServer = "";
    var _treeTemplateName = 'EITreeTemplate';

    var delGif = '<%=styleUrl%>Delete.gif';
            var okGif = '<%=styleUrl%>Ok.gif';


            function newItem() {
                var uurl = "itemForm.aspx?title=Новая статья затрат.";
                DialogPageOpen(uurl);
                if (GetDlgRez() == 0 || GetDlgRez() == null) {
                    if (event != null)
                        event.returnValue = false;
                }
                else
                    document.forms[0].submit();
            }

            function init() {
                if (val = kescoParams_get("return")) {
                    val = val[2];
                    document.all("trButtons").height = "10px";
                    document.all("trButtons").style.display = "block";
                    if (val == 1) document.all("bSave").style.display = "none";
                }
                else
                    document.all("trNewItem").style.display = "block";

                var cnodeServer = new String();
                cnodeServer ="<%=cNodeCookie%>";
            cExpNodesServer ="<%=cExpNodes%>";
            if (val = kescoParams_get('selectedid'))
                cNodesFromQString = val[2];

            kescoTree_selectedID = cnodeServer;
            }

            function openItem() {
                if (val = kescoParams_get("return")) return;

                var pNode = tView.getTreeNode(event.srcElement.clickedNodeIndex);
                var id = pNode.findAttribute('ID');
                var text = encodeURI(pNode.getAttribute('text'));

                var uurl = "itemForm.aspx?id=" + id + "&title=" + text;
               
                DialogPageOpen(uurl);
                if (GetDlgRez() == 0 || GetDlgRez() == null) {
                    if (event != null)
                        event.returnValue = false;
                }
                else
                    document.forms[0].submit();
            }

            function exitForm() {
                //if (val = kescoParams_get("return"))
                //{
                //	if (val[2]==4) window.navigate("http://cancel.htm");
                //	return;
                //}
                var version = parseFloat(navigator.appVersion.split('MSIE')[1]);
                if (version < 7)
                    window.opener = this;
                else
                    window.open('', '_parent', '');

                window.self.close();
            }

            function fnCancelDefault() {
                //alert("fnCancelDefault" + event.srcElement.tagName);
                if (event.dataTransfer.effectAllowed != "uninitialized")
                    if (event.dataTransfer.getData("Text").indexOf('dg;') == 0)
                        event.returnValue = false;
            }

            function fnGetInfo() {
                //alert(event.srcElement.tagName);
                return;
                td = event.srcElement;
                oldIndex = parseInt(event.dataTransfer.getData("Text").replace(/dg;/, "").split(':')[0]);
                newIndex = td.cellIndex;
                if (oldIndex == newIndex) return;

            }



            function fnSetInfo() {
                //alert("fnSetInfo" + event.srcElement.clickedNodeIndex.getAttribute('text'));
                alert("fnSetInfo" + event.srcElement.tagName);
                obj = event.srcElement;
                //event.dataTransfer.setData("Text","dg;"+obj.cellIndex+":"+obj.getAttribute('columnID'));
                event.dataTransfer.effectAllowed = "move";
            }


//-->
        </script>
	</body>
</HTML>
