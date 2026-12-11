using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using AutomateDatabaseReport.Models;


namespace AutomateDatabaseReport.Services
{
    public class ExcelService
    {
        public byte[] GenerateExcel(List<Models.Person> persons)
        {
            //create sheet
            var workbook = new XLWorkbook();

            //Add worksheet name
           var worksheet= workbook.AddWorksheet("PersonsReport");

            //add name of the columns in the worksheet
            worksheet.Cell(1, 1).Value = "PersonID";
            worksheet.Cell(1, 2).Value = "PersonName";
            worksheet.Cell(1, 3).Value = "Email";
            worksheet.Cell(1, 4).Value = "Address";

            //make column name bold
            worksheet.Range("A1:D1").Style.Font.Bold = true;
            //add background color to column name
            worksheet.Range("A1:D1").Style.Fill.BackgroundColor = XLColor.Yellow;

            //add value of each column one by one
            for (int i = 0; i < persons.Count; i++)
            {
                worksheet.Cell(i + 2, 1).Value = persons[i].PersonID.ToString();
                worksheet.Cell(i + 2, 2).Value = persons[i].PersonName;
                worksheet.Cell(i + 2, 3).Value = persons[i].Email;
                worksheet.Cell(i + 2, 4).Value = persons[i].Address;
            }

            //ADD BRODERS TO COMPLETE TABLE 
            // Find the last row containing data
            int lastRow = worksheet.LastRowUsed().RowNumber();
            // Select the complete data range
            var dataRange = worksheet.Range($"A1:D{lastRow}");
            // Add borders around and inside the data
            dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thick;
            dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;


            // STEP 6: Automatically adjust column width. so columns wont overlap
            worksheet.Columns().AdjustToContents();
            // STEP 7: Create a memory stream.
            var stream = new MemoryStream();
            // STEP 8: Save Excel workbook into the memory stream.
            workbook.SaveAs(stream);
            // STEP 9: Convert Excel file into byte array and return it.
            return stream.ToArray();

        }
    }
}
