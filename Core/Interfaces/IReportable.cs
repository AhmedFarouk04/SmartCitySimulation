using SmartCity.Core.Entities;

namespace SmartCity.Core.Interfaces
{
    public interface IReportable
    {
        void GenerateReport(Report report);
    }
}
