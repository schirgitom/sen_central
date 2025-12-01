using DAL.UnitOfWork;

namespace Utils
{
    public class CentralSettings : ISettings
    {
        public DBSettings DbSettings { get; set; }
        public string LoggerSettings { get; set; }
    }
}
