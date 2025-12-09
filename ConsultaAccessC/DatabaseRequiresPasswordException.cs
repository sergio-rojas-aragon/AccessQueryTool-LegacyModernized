
namespace ConsultaAccessC
{
    // Excepción específica para facilitar el manejo por parte del UI/llamador
    internal class DatabaseRequiresPasswordException : Exception
    {
        public DatabaseRequiresPasswordException() { }
        public DatabaseRequiresPasswordException(string message) : base(message) { }
        public DatabaseRequiresPasswordException(string message, Exception inner) : base(message, inner) { }
    }
}
