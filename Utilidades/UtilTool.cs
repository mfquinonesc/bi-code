using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace BI_REYMON.Utilidades
{
    public class UtilTool
    {
        public static DataTable Consultar(string sentencia, string CadenaConexion)
        {
            //var connectionString = ConfigurationManager.ConnectionStrings["BI_REYMONEntities"].ConnectionString;
            //connectionString =connectionString
            //    .Replace("metadata=res://*/Models.DAO_BI.csdl|res://*/Models.DAO_BI.ssdl|res://*/Models.DAO_BI.msl;provider=System.Data.SqlClient;provider connection string=\"", "")
            //    .Replace("multipleactiveresultsets=True;application name=EntityFramework\"", "");
            SqlConnection cnx = new SqlConnection();
            cnx.ConnectionString = "data source=10.0.0.5;initial catalog=BI_REYMON;user id=unoeeadmon;password=Unoeeadm0n;";
            cnx.Open();
            SqlCommand comando = new SqlCommand(sentencia, cnx);
            comando.CommandTimeout = 120;
            SqlDataReader read = comando.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(read);
            read.Close();
            return table;
        }

        public static string CryptPasswd(string data, string cryptKey)
        {
            if (string.IsNullOrEmpty(data))
                return "";


            Crypto cpt = new Crypto(Crypto.SymmProvEnum.DES);
            return cpt.Encrypting(data, cryptKey).Trim();
            //return Encriptar(data);
        }

        public static string DeCryptPasswd(string value, string key)
        {
            if (string.IsNullOrEmpty(value))
                return "";

            Crypto cpt = new Crypto(Crypto.SymmProvEnum.DES);
            return cpt.Decrypting(value, key);

        }

        public static string obtenerDiaSemana(DateTime? fecha)
        {
            CultureInfo obj = new CultureInfo("Es-Co");

            string diaSemana = obj.DateTimeFormat.GetDayName(fecha.Value.DayOfWeek);

            return diaSemana;
        }
        public static string obtenerMes(DateTime? fecha)
        {
            CultureInfo obj = new CultureInfo("Es-Co");

            string mes = obj.DateTimeFormat.GetMonthName(fecha.Value.Month);

            return mes;
        }

        public static DateTime GetDateTime()
        {
            try
            {
                TimeZoneInfo zona = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");

                return TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local, zona);
            }
            catch
            {
                return DateTime.Now;
            }
        }

        private static readonly Random _rng = new Random();
        private const string _chars = "1234567890abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public static string ClaveRandomString(int size)
        {
            char[] buffer = new char[size];

            for (int i = 0; i < size; i++)
            {
                buffer[i] = _chars[_rng.Next(_chars.Length)];
            }
            return new string(buffer).Trim();
        }
    }

    class Adapter
    {
        public static System.Data.DataSet ReturnDataSet(string Query, string sWhere, string tableName, SqlConnection connection)
        {
            DataSet result;
            try
            {
                DataSet dataSet = new DataSet();
                sWhere = (string.IsNullOrEmpty(sWhere) ? sWhere : (" AND " + sWhere));
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(Query + sWhere, connection);
                sqlDataAdapter.Fill(dataSet, tableName);
                result = dataSet;
            }
            catch (Exception)
            {
                result = null;
            }
            return result;
        }

        internal DataSet DirectSQLQueryDS(string query, string swhere, string tableName, string cnnString)
        {
            //  return ReturnDataSet(query, swhere, tableName, new SqlConnection("Data Source = PANGEA-INTEGRAC; Initial Catalog = DB_A168DA_wmsreymon; User Id = sa; Password = 2289"));

            return ReturnDataSet(query, swhere, tableName, new SqlConnection(cnnString));
        }
    }
}
