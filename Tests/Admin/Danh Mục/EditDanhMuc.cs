using NUnit.Framework;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test_DBCLPM.Configs;
using Test_DBCLPM.Pages;
using Test_DBCLPM.Utils;

namespace Test_DBCLPM.Tests.Admin.Danh_Mục
{
    public class EditDanhMuc : TestBase
    {
        public static int sheetCount = 1;
        private AdminPage adminPage;
        private static readonly string ExcelFilePath = @"D:\đảm bảo chất lượng phần mềm\Test_DBCLPM\TestData\TestCase.xlsx";
        [SetUp]
        public void TestSetUp()
        {
            //ReadExcelAndEditData(AppConfig.filePath);
            Driver.Navigate().GoToUrl(AppConfig.BaseUrl + "admin/admin%20dashboard/");
            adminPage = new AdminPage(Driver);
        }

        public static IEnumerable<TestCaseData> EditTestData()
        {
            foreach (var data in GetExcelData(AppConfig.filePath))
            {
                yield return new TestCaseData(data[0], data[1], data[2], data[3], data[4], data[5])
                    //đặt tên cho từng trường hợp kiểm thử
                    .SetName($"AdminTest_{data[0]}_{"pass"}");
            }
        }

        [Test, TestCaseSource(nameof(EditTestData))]
        public void DeeleeteeDanhMuc(string idTestCase, string tenDanhMuc, string expectedResult, string actualResult, int rowIndex, int colummIndex)
        {
            adminPage.EditDanhMucMonAn(tenDanhMuc);
            if (tenDanhMuc == "")
            {
                actualResult = adminPage.GetErrorMessageForTenDanhMuc();
            }
            if (actualResult == "")
            {
                actualResult = adminPage.CheckEditMonAn(tenDanhMuc);
            }
            ExcelReader.WriteActualResult(ExcelFilePath, rowIndex, 9, actualResult, sheetCount);
            try
            {
                if (actualResult == expectedResult)
                {
                    Assert.That(actualResult, Is.AnyOf(expectedResult));
                    ExcelReader.WriteActualResult(ExcelFilePath, rowIndex, 10, "Passed", sheetCount);
                }
                else
                {
                    //Assert.That(expectedResult, Does.Contain(expectedResult));
                    ExcelReader.WriteActualResult(ExcelFilePath, rowIndex, 10, "Failed", sheetCount);
                }
            }
            catch (AssertionException ex)
            {
                ExcelReader.WriteActualResult(ExcelFilePath, rowIndex, 10, "Failed", sheetCount);
                throw; // Ném lại ngoại lệ để NUnit ghi nhận test thất bại
            }
            catch (Exception ex)
            {
                ExcelReader.WriteActualResult(ExcelFilePath, rowIndex, 10, $"Error: {ex.Message}", sheetCount);
                throw;
            }


        }

        private static IEnumerable<object[]> GetExcelData(string filePath)
        {

            filePath = AppConfig.filePath;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var data = new List<object[]>();
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[sheetCount];
                int rowCount = 17;
                for (int row = 12; row <= rowCount; row++)
                {
                    string idTestCase = worksheet.Cells[row, 1].Text;
                    string tenDanhMuc = worksheet.Cells[row, 7].Text;
                    string expectedResult = worksheet.Cells[row, 8].Text;
                    string actualResult = worksheet.Cells[row, 9].Text;
                    int rowIndex = row;
                    int colummIndex = 10;

                    data.Add(new object[] { idTestCase, tenDanhMuc, expectedResult, actualResult, rowIndex, colummIndex });
                }
            }
            return data;
        }
    }
}
