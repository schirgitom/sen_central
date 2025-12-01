using DAL.UnitOfWork;

namespace Utils
{
    public interface ISettings
    {
        public DBSettings DbSettings { get; set; }

        public String LoggerSettings { get; set; }

    }
}
