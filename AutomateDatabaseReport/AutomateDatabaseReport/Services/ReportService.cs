using AutomateDatabaseReport.Data;

namespace AutomateDatabaseReport.Services
{
    public class ReportService
    {

        public readonly DatabaseRepository _databaseRepository;
        public readonly ExcelService _excelService;

        public ReportService(DatabaseRepository databaseRepository, ExcelService excelService)
        {
            _databaseRepository = databaseRepository;
            _excelService = excelService;
        }

        public async Task<Byte[]> GenerateReport()
        {
           var person = await _databaseRepository.GetPersonData();
           return _excelService.GenerateExcel(person);
        }
    }
}
