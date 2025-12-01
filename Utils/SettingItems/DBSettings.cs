namespace DAL.UnitOfWork
{
    public class DBSettings
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string Database { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string SslMode { get; set; }
        
        // Pooling und Timeout-Einstellungen
        public bool Pooling { get; set; }
        public int MaxPoolSize { get; set; }
        public int MinPoolSize { get; set; }
        public int ConnectionTimeout { get; set; }
        public int CommandTimeout { get; set; }
    }
}
