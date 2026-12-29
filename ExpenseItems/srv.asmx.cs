using System;
using System.ComponentModel;
using System.Data;
using System.Web.Services;
using System.Data.SqlClient;
using System.Xml;
using Kesco.Lib.Log;


namespace expenseItems {
	/// <summary>
	/// Summary description for srv.
	/// </summary>
	public class srv : System.Web.Services.WebService {
		SqlConnection cn = new SqlConnection(Global.ds_person);
		SqlCommand cm;


		public srv() {
			//CODEGEN: This call is required by the ASP.NET Web Services Designer
			InitializeComponent();
		}

		#region Component Designer generated code

		//Required by the Web Services Designer 
		private IContainer components = null;


		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {}


		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose(bool disposing) {
			if (disposing && components != null) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#endregion

		// WEB SERVICE EXAMPLE
		// The HelloWorld() example service returns the string Hello World
		// To build, uncomment the following lines then save and build the project
		// To test this web service, press F5

//		[WebMethod]
//		public string HelloWorld()
//		{
//			return "Hello World";
//		}

		string updateString = "";
		string insertColumnsString = "";
		string insertValuesString = "";


		[WebMethod]
		public int Delete(int id) {
			SqlCommand cm = new SqlCommand("DELETE FROM СтатьиЗатрат WHERE КодСтатьиЗатрат = @КодСтатьиЗатрат", new SqlConnection(Global.ds_person));

			try {
				cm.Parameters.Add("@КодСтатьиЗатрат", id);

				cm.Connection.Open();
				cm.ExecuteNonQuery();
			}
			catch (SqlException sex) {
				throw new DetailedException(sex.Message, sex, cm);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}

			return id;
		}


		[WebMethod]
		public int Save(int id, string data) {
			DataSet ds = new DataSet();
			SqlCommand cm = new SqlCommand();
			try {
				cm.Connection = new SqlConnection(Global.ds_person);

				ds = new DataSet();
				System.IO.StringReader tr = new System.IO.StringReader(data);
				ds.ReadXml(tr);
				tr.Close();

				if (ds.Tables.Count == 0)
					return id;

				prepareStructure(ref cm, ds);

				if (id != 0)
					cm.Parameters["@КодСтатьиЗатрат"].Value = id;

				if (id == 0)
					id = Insert(cm);
					//				else if (CheckExists(id))
					//					Update(cm);
				else
					Update(cm);

				//Kesco.Env._1CInterop.SyncStatiZatrat(id);

			}
			catch (SqlException sex) {
				throw new DetailedException(sex.Message, sex, cm);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}

			return id;
		}


		private void _1сSync() {}


		private int Insert(SqlCommand cm) {
			int _retID = 0;

			cm.CommandText = @"INSERT Справочники.dbo.СтатьиЗатрат(" + insertColumnsString + ", L, R, Изменил, Изменено) values(" + insertValuesString + @", 0, 0, 0, getutcdate())
								SELECT @@identity";

			cm.Parameters.RemoveAt("@КодСтатьиЗатрат");

			try {
				cm.Connection.Open();

				_retID = (int) Convert.ChangeType(cm.ExecuteScalar(), typeof (int));
			}
			catch (SqlException sex) {
				throw new DetailedException(sex.Message, sex, cm);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}
			finally {
				cm.Connection.Close();
			}

			return _retID;
		}


		private void Update(SqlCommand cm) {
			cm.CommandText = "UPDATE Справочники.dbo.СтатьиЗатрат SET " + updateString + " WHERE КодСтатьиЗатрат =  @КодСтатьиЗатрат";

			try {
				cm.Connection.Open();
				cm.ExecuteScalar();
			}
			catch (Exception ex) {
				throw ex;
			}
			finally {
				cm.Connection.Close();
			}
		}


		private void prepareStructure(ref SqlCommand cm, DataSet ds) {
			for (int i = 0; i < ds.Tables[0].Rows.Count; i++) {
				string pName = "@" + ds.Tables[0].Rows[i]["columnName"].ToString();
				cm.Parameters.Add(pName, (SqlDbType) int.Parse(ds.Tables[0].Rows[i]["dbType"].ToString()));

				if (updateString.Length == 0) {
					updateString = ds.Tables[0].Rows[i]["columnName"].ToString() + " = " + pName;
					insertColumnsString = ds.Tables[0].Rows[i]["columnName"].ToString();
					insertValuesString = pName;
				}
				else {
					updateString += ", " + ds.Tables[0].Rows[i]["columnName"].ToString() + " = " + pName;
					insertColumnsString += ", " + ds.Tables[0].Rows[i]["columnName"].ToString();
					insertValuesString += ", " + pName;
				}

				switch (ds.Tables[0].Rows[i]["value"].ToString()) {
					case (""):
						if (int.Parse(ds.Tables[0].Rows[i]["dbType"].ToString()) == (int) SqlDbType.VarChar
							|| int.Parse(ds.Tables[0].Rows[i]["dbType"].ToString()) == (int) SqlDbType.NVarChar)
							cm.Parameters[pName].Value = ds.Tables[0].Rows[i]["value"].ToString();
						else if (int.Parse(ds.Tables[0].Rows[i]["dbType"].ToString()) == (int) SqlDbType.DateTime
							&& ds.Tables[0].Rows[i]["columnName"].ToString() == "ДатаДокумента")
							cm.Parameters[pName].Value = DateTime.Now.ToShortDateString();
						else
							cm.Parameters[pName].Value = DBNull.Value;

						break;
					default:
						if (int.Parse(ds.Tables[0].Rows[i]["dbType"].ToString()) == (int) SqlDbType.Money)
							cm.Parameters[pName].Value = double.Parse(ds.Tables[0].Rows[i]["value"].ToString().Replace(".", ","));
						else
							cm.Parameters[pName].Value = ds.Tables[0].Rows[i]["value"].ToString();
						break;
				}


			}

			cm.Parameters.Add("@КодСтатьиЗатрат", SqlDbType.Int);
			cm.Parameters["@КодСтатьиЗатрат"].Direction = ParameterDirection.InputOutput;
		}


		[WebMethod]
		public string getList(int root) {
			string _retval = "";
			cm = new SqlCommand("SELECT TT.КодСтатьиЗатрат, TT.СтатьяЗатрат FROM Справочники.dbo.СтатьиЗатрат TT INNER JOIN Справочники.dbo.СтатьиЗатрат ROOT ON  TT.L>ROOT.L AND TT.R<ROOT.R AND ROOT.КодСтатьиЗатрат = @ROOT ORDER BY TT.L", cn);
			cm.Parameters.Add("@ROOT", root);

			try {
				cm.Connection.Open();
				SqlDataReader dr = cm.ExecuteReader();

				while (dr.Read())
					_retval += (_retval.Length == 0 ? "" : ";") + dr.GetInt32(0).ToString() + ";" + dr.GetString(1);
			}
			catch (SqlException sex) {
				throw new DetailedException(sex.Message, sex, cm);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}
			finally {
				cm.Connection.Close();
			}

			return _retval;
		}


		[WebMethod]
		public string GetCaption(int id) {
			string _retval = "";
			cm = new SqlCommand("SELECT СтатьяЗатрат FROM Справочники.dbo.СтатьиЗатрат WHERE КодСтатьиЗатрат = @ID", cn);
			cm.Parameters.Add("@ID", id);

			try {
				cm.Connection.Open();
				SqlDataReader dr = cm.ExecuteReader();

				if (dr.Read())
					_retval = dr.GetString(0);
				else
					throw new Exception("Типа транзакции с кодом " + id.ToString() + " не найдено!");

			}
			catch (SqlException sex) {
				throw new DetailedException(sex.Message, sex, cm);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}
			finally {
				cm.Connection.Close();
			}

			return _retval;
		}


		[WebMethod]
		public string Search(string searchText, string searchParams) {
			//Kesco.Business.Corporate.Employee empl = new Kesco.Business.Corporate.Employee(0);
			//DataTable dt=empl.Find(searchText);

			string sqlWhere = "";

			string sStr = @"SELECT КодСтатьиЗатрат, СтатьяЗатрат FROM Справочники.dbo.СтатьиЗатрат
							WHERE СтатьяЗатрат like '{0}%' ORDER BY СтатьяЗатрат";

			sStr = string.Format(sStr, searchText);

			XmlElement el;
			XmlDocument doc = new XmlDocument();

			doc.AppendChild(doc.CreateElement("SearchResult")); //(1)	Корневой элемент должен называться SearchResult

			//doc.DocumentElement.SetAttribute("showColumnNames","true");	//(2)	Если колонка одно лучше не указывать

			//doc.DocumentElement.SetAttribute("showAdvancedSearchRow","true"); //(3)	Указывать если поиск производился по приоритетным элементам, для возможности поиска по всем элементам
			//doc.DocumentElement.SetAttribute("caption","лица по договору №123 от 23.23.23:"); //(3.1) Указывать если поиск производился по приоритетным элементам, для описания представленных элементов ("Почему не все"), например "лица по договору ..." лучше не указывать


			doc.DocumentElement.AppendChild(el = doc.CreateElement("Column"));
			el.SetAttribute("name", "Name"); //имя атрибута эл-та Row
			el.SetAttribute("caption", "Название");

			//doc.DocumentElement.AppendChild(el=doc.CreateElement("Column")); //(4) добавление колонки (должна быть хотя-бы одна)
			//el.SetAttribute("name","INN");//имя атрибута эл-та Row	(4.1) имя атрибута эл-та Row	
			//el.SetAttribute("caption","ИНН");					//(4.2) заголовок колонки (можно не указывать, если они не выводятся)
			//el.SetAttribute("width","50%");					//(4.3) ширина колонки (можно не указывать)

			cm = new SqlCommand(sStr, cn);

			try {
				cm.Connection.Open();

				SqlDataReader dr = cm.ExecuteReader();

				int i = 0;

				while (i < 12 && dr.Read()) {
					doc.DocumentElement.AppendChild(el = doc.CreateElement("Row"));
					el.SetAttribute("ID", dr.GetValue(0).ToString());
					el.SetAttribute("Name", dr.GetValue(1).ToString());
					i++;
				}

				if (i == 12)
					doc.DocumentElement.SetAttribute("showAdvancedSearchRow", "true"); //(2)	Если колонка одно лучше не указывать
			}
			catch (SqlException sex) {
				throw new DetailedException(sex.Message, sex, cm);
			}
			catch (Exception ex) {
				throw new DetailedException(ex.Message, ex);
			}

			return doc.OuterXml;
		}

	}
}