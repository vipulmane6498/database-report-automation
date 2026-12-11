using AutomateDatabaseReport.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutomateDatabaseReport.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly ReportService _reportService;
        private readonly EmailService _emailService;

        public ReportController(ReportService reportService, EmailService emailService)
        {
            _reportService = reportService;
            _emailService = emailService;
        }


        [HttpGet("download")]
        public async Task<IActionResult> DownloadReport()
        {
            var excelFile = await _reportService.GenerateReport();

            //Get current date in dd-mm-yyyy
            string currentDate = DateTime.Now.ToString("dd-MM-yyyy");

            //give file name with date
            string fileName = $"PersonsReport_{currentDate}.xlsx";

            return File(
                excelFile,
                 "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);

        }

        [HttpPost("send-email")]
        public async Task<IActionResult> SendEmail()
        {
            //get report
           var excelFile=await _reportService.GenerateReport();


            //get current date to add in file name
           string currentDate= DateTime.Now.ToString("dd-MM-yyyy");


            //add file name with current date
            string fileName = $"PersonReport_{currentDate}.xlsx";



            //email details hard code
            string toEmail = "vipulmane6498@gmail.com";
            string ccEmail = "vipulmane6498@gmail.com";
            string subject = $"Person Report - {currentDate}";
            string body = $"Hello,\n\nPlease find attached Persons Report for date {currentDate}.\n\nRegards,\nVipul Mane\nvipulmane6498@gmail.com";


            //call service sendEmail and supply above all inputs
           await _emailService.SendEmail(toEmail, ccEmail, subject, body, excelFile, fileName);

            return Ok($"Email sent sucessfully to {toEmail}");
        }
    }
}
