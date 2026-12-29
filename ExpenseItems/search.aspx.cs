using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using Kesco.Lib.Log;
using Microsoft.Web.UI.WebControls;


namespace expenseItems {
	/// <summary>
	/// Summary description for frameTree.
	/// </summary>
	public partial class search : Kesco.Web.DialogPage {

        protected string styles_cache = "";
        protected string version = "";
        protected string domain = "";


        static byte[] uSep = {0x1f};
		static byte[] rSep = {0x1e};
		public string styleUrl = Global.styles;

		SqlConnection cn = new SqlConnection(Global.ds_person);

		string val = "";
		object rez;
		public bool multy = false;
		public string cnodes = "";
		public string cNodeCookie = "";
		public string cExpNodes = "";


		protected void Page_Load(object sender, System.EventArgs e) {
			if (Request.QueryString["buh1s"] != null && Request.QueryString["1s"] != null) {
				Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_СтатьиЗатрат(int.Parse(Request.QueryString["buh1s"]), int.Parse(Request.QueryString["1s"]));
				Response.Redirect("http://ok.htm?id=" + Request.QueryString["1s"], true);
			}

			multy = (Request.QueryString["return"] == "2") || (Request.QueryString["return"] == "3");

			if (multy)
				if (Request.QueryString["selectedid"] != null)
					cnodes = Request.QueryString["selectedid"];

            styles_cache = Global.styles_cache;
            version = Kesco.Lib.Web.DataObjectModel.Env.Version;
            domain = Global.domain;

            tView.Nodes.Clear();
			FillTree();

			if (tView.Nodes.Count == 0) {
				Kesco.Web.jScripts.Alert(Page, "У Вас нет доступных статей затрат. \n Обратитесь к своему руководителю.");
				Close();
				return;
			}

			rez = Kesco.Lib.Web.DataObjectModel.Temp.Settings.GetControlValueWS("EITreeTemplate", Request.QueryString.ToString(), Global.setting_srv);

			if (((object[]) rez)[0] != null) {
				val = ((object[]) rez)[0].ToString();
				cExpNodes = val;
				//ColTree(tView.Nodes, val);
				ExpTree(tView, tView.Nodes, val, "");
			}

			tView.HoverStyle.CssText = "BACKGROUND-COLOR: transparent;COLOR: blue; TEXT-DECORATION: underline";
		}


		private void CheckNodes(TreeNodeCollection nodes, string id) {
			foreach (TreeNode nd in nodes) {
				if (System.Text.RegularExpressions.Regex.Match(id, "(,|^)\\s{0,}" + nd.ID + "\\s{0,}(,|$)").Success) {
					nd.Checked = true;
					nd.ImageUrl = Global.styles + "Ok.gif";

					if (cNodeCookie.Length == 0)
						cNodeCookie = nd.ID + System.Text.Encoding.ASCII.GetString(uSep) + System.Text.RegularExpressions.Regex.Replace(nd.Text, "[\"']", "\\\"");
					else
						cNodeCookie += System.Text.Encoding.ASCII.GetString(rSep) + nd.ID + System.Text.Encoding.ASCII.GetString(uSep) + System.Text.RegularExpressions.Regex.Replace(nd.Text, "[\"']", "\\\"");
				}

				if (nd.Nodes.Count > 0)
					CheckNodes(nd.Nodes, id);
			}
		}


		static private bool ExpTree(TreeView trv, TreeNodeCollection nodes, string id, string SelectedId) {
			bool r = false;
			foreach (TreeNode nd in nodes) {
				if (System.Text.RegularExpressions.Regex.IsMatch(id, "(,|^)" + nd.ID + "(,|$)") || System.Text.RegularExpressions.Regex.IsMatch(SelectedId, nd.ID.ToString())) {
					nd.Expanded = true;
					if (System.Text.RegularExpressions.Regex.IsMatch(SelectedId, nd.ID.ToString()))
						trv.SelectedNodeIndex = nd.GetNodeIndex();
					r = true;
				}

				if (nd.Nodes.Count > 0)
					if (ExpTree(trv, nd.Nodes, id, SelectedId)) {
						nd.Expanded = true;
						r = true;
					}
			}

			return r;
		}


		static private void ColTree(TreeNodeCollection nodes, string id) {
			bool r = false;

			foreach (TreeNode nd in nodes) {
				if (System.Text.RegularExpressions.Regex.Match(id, "(,|^)" + nd.ID + "(,|$)").Success) {
					nd.Expanded = true;
					r = true;

				}

				if (nd.Nodes.Count > 0 && !r)
					ColTree(nd.Nodes, id);
			}
		}


		private void FillTree() {
			SqlCommand cm = new SqlCommand(@"	SELECT сз.*, ВидРасходовНУ FROM Справочники.dbo.СтатьиЗатрат сз INNER JOIN ВидыРасходовНУ вр ON сз.КодВидаРасходовНУ=вр.КодВидаРасходовНУ", cn);

			try {
				cm.Connection.Open();

				DataTable dt = new DataTable();
				dt = FillDataTable(cm);

				trLoadChild(null, dt);
			}
			catch (SqlException sex) {
				throw new DetailedException(sex.Message, sex, cm);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}
			finally {
				cn.Close();
			}
		}


		private void trLoadChild(TreeNode node, DataTable dt) {
			try {
				if (dt == null || dt.Rows.Count == 0)
					return;

				TreeNode n;
				DataView dv = new DataView();
				dv.Table = dt;

				if (node != null)
					dv.RowFilter = "[Parent] = " + node.ID;
				else {
					string КодыТем = "";

					for (int i = 0; i < dt.Rows.Count; i++) {
						if (КодыТем.Length == 0)
							КодыТем += dt.Rows[i]["КодСтатьиЗатрат"].ToString();
						else
							КодыТем += ", " + dt.Rows[i]["КодСтатьиЗатрат"].ToString();
					}

					if (КодыТем.Length != 0)
						dv.RowFilter = "[Parent] NOT IN (" + КодыТем + ") OR [Parent] IS NULL";
					else
						dv.RowFilter = "[Parent] IS NULL";
				}

				dv.Sort = "L";

				for (int i = 0; i < dv.Count; i++) {
					n = new TreeNode();

					if (multy)
						n.CheckBox = true;

					n.Text = dv[i]["СтатьяЗатрат"].ToString();
					n.ID = dv[i]["КодСтатьиЗатрат"].ToString();
					//n.ImageUrl= Global.styles + "users.gif";

					n.ToolTip = dv[i]["ВидРасходовНУ"].ToString();

					if (node != null)
						node.Nodes.Add(n);
					else
						tView.Nodes.Add(n);

					if ((Int32) dv[i]["R"] - (Int32) dv[i]["L"] > 1) {
						//n.Expanded = true;
						trLoadChild(n, dt);
					}
				}
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}
		}


		static public DataTable FillDataTable(SqlCommand cm) {
			DataTable dt = null;
			DataRow myDataRow;
			DataColumn myDataColumn;

			try {
				SqlDataReader dr = cm.ExecuteReader();

				//if (!(bool)dr.GetType().GetProperty("HasRows").GetValue(dr,null)) return null;

				dt = new DataTable(dr.GetSchemaTable().TableName);

				for (int i = 0; i < dr.FieldCount; i++) {
					myDataColumn = new DataColumn(dr.GetName(i), dr.GetFieldType(i));
					dt.Columns.Add(myDataColumn);
				}

				while (dr.Read()) {
					myDataRow = dt.NewRow();

					for (int i = 0; i < dr.FieldCount; i++)
						myDataRow[dr.GetName(i)] = dr.GetValue(i);

					dt.Rows.Add(myDataRow);
				}

				dr.Close();
			}
			catch (SqlException sex) {
				throw new DetailedException(sex.Message, sex, cm);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}

			return dt;
		}

		#region Web Form Designer generated code

		override protected void OnInit(EventArgs e) {
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			base.OnInit(e);
		}


		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
			InitComp();
		}


		private void InitComp() {
			try {
				//string et_postbackEvent  = "javascript: Ret(getTreeNode(event.newTreeNodeIndex).findAttribute('ID'), getTreeNode(event.newTreeNodeIndex).getAttribute('text'));";
				//string et_postbackEvent  = "javascript: if (tView.clickedNodeIndex != null) kescoTree_NodeClick(getTreeNode(tView.clickedNodeIndex).findAttribute('ID'), getTreeNode(tView.clickedNodeIndex).getAttribute('text'));";
				string et_postbackEvent = "javascript: if (tView.clickedNodeIndex != null){openItem(); kescoTree_NodeClick();}";
				string et_ExpandEvent = "javascript: kescoTree_Expand(true);";
				string et_CollapseEvent = "javascript: kescoTree_Expand(false);";
				string et_CheckEvent = "javascript: kescoTree_CheckBoxClick();";

				//tv.Attributes["onselectedindexchange"] = et_postbackEvent;
				tView.Attributes["onclick"] = et_postbackEvent;
				tView.Attributes["onexpand"] = et_ExpandEvent;
				tView.Attributes["oncollapse"] = et_CollapseEvent;
				tView.Attributes["oncheck"] = et_CheckEvent;
				//				tView.Attributes["onmousedown"] = "javascript:event.srcElement.dragDrop();";
				//				tView.Attributes["ondragstart"] = "javascript:fnSetInfo();";
				//				tView.Attributes["ondragover"] = "javascript:fnCancelDefault();";
				//				tView.Attributes["ondrop"] = "javascript:fnGetInfo();";


				this.Load += new System.EventHandler(this.Page_Load);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}
		}

		#endregion
	}
}