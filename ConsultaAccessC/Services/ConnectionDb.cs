using System.Data.OleDb;
using System.Data;
using System;


namespace ConsultaAccessC.Services
{


    internal class ConnectionDb
    {
        public string ConnectionString { get; set; }
    
        public void setConnectionString(string pathDb, string password)
        {
            if (!string.IsNullOrEmpty(password))
            {
                ConnectionString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={pathDb};Jet OLEDB:Database Password={password};Persist Security Info=False;";
                return;
            }
            ConnectionString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={pathDb};Persist Security Info=False;";
        }

        public OleDbConnection openConnectionQuery()
        {
            var connection = new OleDbConnection(ConnectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch (OleDbException ex)
            {
                // inspeccionar el mensaje para detectar que la base requiere contraseña
                var msg = (ex.Message ?? string.Empty).ToLowerInvariant();

                if (msg.Contains("password") || msg.Contains("contraseña") || msg.Contains("not a valid password") || msg.Contains("no es una contraseña válida"))
                {
                    connection.Dispose();
                    throw new DatabaseRequiresPasswordException("La base de datos requiere una contraseña o la contraseña proporcionada es inválida.", ex);
                }

                // otros errores OLE DB: volver a lanzar para que el llamador los gestione
                throw;
            }


        }

        public void closeConnection(OleDbConnection connection)
        {
            if (connection != null && connection.State == ConnectionState.Open)
            {
                connection.Close();
                Console.WriteLine("Conexión cerrada con éxito.");
            }
        }

    }

}
