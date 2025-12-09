using System.Data;
using System.Data.OleDb;

namespace ConsultaAccessC.Services
{
    internal class QueryDatabases
    {
        internal DataSet EjecutarQuery(string query, string path, string clave)
        {
            var connectionDb = new ConnectionDb();

            connectionDb.setConnectionString(path, clave);
            var conn = connectionDb.openConnectionQuery();

            try
            {
                var adoAdappter = new OleDbDataAdapter(query, conn);
                var dataSet = new DataSet();

                adoAdappter.Fill(dataSet);

                connectionDb.closeConnection(conn);

                return dataSet;
            }
            catch (Exception)
            {

                throw;
            }
        }

        internal List<string> ObtenerTablas(string path, string clave)

        {

            var connectionDb = new ConnectionDb();
            List<string> tablas = new List<string>();

            connectionDb.setConnectionString(path, clave);

            var conn = connectionDb.openConnectionQuery();

            try
            {
                string[] restrictions = new string[] { null, null, null, "TABLE" };
                DataTable SchemaTable = conn.GetSchema("Tables", restrictions);

                if (SchemaTable != null && SchemaTable.Rows.Count > 0)
                {
                    foreach (DataRow row in SchemaTable.Rows)
                    {

                        var nombre = row["TABLE_NAME"].ToString();
                        tablas.Add(nombre);
                    }
                }
                connectionDb.closeConnection(conn);
            }
            catch (Exception)
            {

                throw;
            }


            return tablas;
        }
    }
}
