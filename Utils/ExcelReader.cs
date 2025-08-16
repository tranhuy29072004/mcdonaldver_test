using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test_DBCLPM.Configs;

namespace Test_DBCLPM.Utils
{
    public class ExcelReader
    {
        public static void WriteActualResult(string filePath, int rowIndex, int colummIndex, string actualResult, int sheetCount)
        {
            filePath = AppConfig.filePath;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            FileInfo file = new FileInfo(filePath);
            using (var package = new ExcelPackage(file))
            {
                var worksheet = package.Workbook.Worksheets[sheetCount];
                worksheet.Cells[rowIndex, colummIndex].Value = actualResult;
                package.Save();
            }
        }
        public static void WriteTestResult(string filePath, int rowIndex, string result, int sheetCount)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Mở file Excel để ghi
            FileInfo file = new FileInfo(filePath);
            using (var package = new ExcelPackage(file))
            {
                var worksheet = package.Workbook.Worksheets[sheetCount];
                worksheet.Cells[rowIndex, 6].Value = result;
                package.Save();
            }
        }
    }
}
