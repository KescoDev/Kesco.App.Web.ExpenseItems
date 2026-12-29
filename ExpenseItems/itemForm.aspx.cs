using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using Kesco.Lib.Log;
using System.Reflection;

namespace expenseItems {
	/// <summary>
	/// Summary description for itemForm.
	/// </summary>
	public partial class itemForm : Kesco.Web.DialogPage {

        public string styles_cache = "";
        public string uri_1S = "";
        protected string version = "";
        protected string domain = "";

        public int id = 0;

		SqlCommand cm = null;
		SqlConnection cn = new SqlConnection(Global.ds_person);

        

		protected void Page_Load(object sender, System.EventArgs e) {
			row1s.Visible = false;

			if (Request.QueryString["buh1s"] != null) {
				row1s.Visible = true;
				if (Request.QueryString["1s"] != null) {
					Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_СтатьиЗатрат(int.Parse(Request.QueryString["buh1s"]), int.Parse(Request.QueryString["1s"]));
					Response.Redirect("http://ok.htm?id=" + Request.QueryString["1s"], true);
				}
			}

            row1sAdv.Visible = !row1s.Visible;
           
            styles_cache = Global.styles_cache;
            version = Kesco.Lib.Web.DataObjectModel.Env.Version;
            domain = Global.domain;

            if (Request.QueryString["id"] != null)
                id = int.Parse(Request.QueryString["id"]);
            else
                row1sAdv.Visible = false;

            uri_1S = $"{Kesco.Lib.Web.Config.Settings.export1s_dir}{Kesco.Lib.Web.DataObjectModel.Web.Handlers.Export1SDictPage.GetReference(id, (int)Kesco.Lib.Web.DataObjectModel.Business.V2.Buh.СправочникиОУ.СтатьиЗатрат, 16)}"; 
            
            if (Request.QueryString["title"] != null)
				this.Title = "Статья: " + Request.QueryString["title"];
			else
				this.Title = "Новая статья...";


			parent.Attributes["columnname"] = "Parent";
			List1C.Attributes["columnname"] = "КодВидаРасходовНУ";
			List1C.Attributes["data-displayname"] = "Вид расходов";
			name.Attributes["columnname"] = "СтатьяЗатрат";

			List1C.Attributes["list"] = list();

			parent.Attributes.Add("wsdl", "srv.asmx");
			parent.Attributes.Add("url", "search.aspx?return=1");
			parent.Attributes.Add("urlForm", "itemForm.aspx");

			if (id != 0) loadDG();

		}


		private string list() {
			string _ret = "";
			cn.Open();
			cm = new SqlCommand("SELECT * FROM Справочники.dbo.ВидыРасходовНУ", cn);

			try {
				SqlDataReader dr = cm.ExecuteReader();

				while (dr.Read())
					_ret += (_ret.Length == 0 ? "" : ";") + dr[0].ToString() + ";" + dr[1].ToString();

				dr.Close();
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
			return _ret;
		}


		private void loadDG() {
			cn.Open();
			cm = new SqlCommand("SELECT s.*, i.ФИО FROM Справочники.dbo.СтатьиЗатрат s LEFT OUTER JOIN  Инвентаризация.dbo.Сотрудники i ON s.Изменил = i.КодСотрудника WHERE КодСтатьиЗатрат = @ID", cn);
			cm.Parameters.Add("@ID", id);

			try {
				SqlDataReader dr = cm.ExecuteReader();

				if (!dr.HasRows)
					return;

				dr.Read();
				int nn;
				string name = "";

				Control root = Controls[0];

				for (int i = 0; i < root.Controls.Count; i++)
					if (typeof (HtmlInputControl).IsInstanceOfType(root.Controls[i])) {
						try {
							name = ((HtmlInputControl) root.Controls[i]).Attributes["columnname"];
							if (name == null) continue;
							nn = dr.GetOrdinal(name);
						}
						catch (IndexOutOfRangeException) {
							continue;
						}

						((HtmlInputControl) root.Controls[i]).Value = dr.GetValue(nn).ToString();
					}

				if (!dr.IsDBNull(dr.GetOrdinal("ФИО")))
					changed.InnerText = "Изменил: " + dr.GetString(dr.GetOrdinal("ФИО")) + "  " + System.Xml.XmlConvert.ToString(dr.GetDateTime(dr.GetOrdinal("изменено"))).Substring(0, 19) + "F11";

				dr.Close();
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

		}

		#endregion
	}
}