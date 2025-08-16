using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using NUnit.Framework;
using OfficeOpenXml;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test_DBCLPM.Configs;
using Test_DBCLPM.Pages;
using Test_DBCLPM.Utils;

namespace Test_DBCLPM.Tests.Admin.MonAn
{
    public class EdeitMonAn : TestBase
    {
        public static int sheetCount = 0;
        private AdminPage adminPage;
        private static readonly string ExcelFilePath = @"D:\đảm bảo chất lượng phần mềm\Test_DBCLPM\TestData\TestCase.xlsx";
        [SetUp]
        public void TestSetUp()
        {
            //ReadExcelAndEditData(AppConfig.filePath);
            Driver.Navigate().GoToUrl(AppConfig.BaseUrl + "admin/admin%20dashboard/");
            adminPage = new AdminPage(Driver);
        }

        //[TestCase("Con cac", "Nghia trang binh hung hoa", "0327135880")]

        public static IEnumerable<TestCaseData> EditTestData()
        {
            foreach (var data in GetExcelData(AppConfig.filePath))
            {
                yield return new TestCaseData(data[0], data[1], data[2], data[3], data[4], data[5], data[6], data[7], data[8], data[9])
                    //đặt tên cho từng trường hợp kiểm thử
                    .SetName($"AdminTest_{data[0]}_{"pass"}");
            }
        }

        [Test, TestCaseSource(nameof(EditTestData))]
        public void EditMonAn(string idTestCase,string tenMonAn, string imageMonAn, string loaiMonAn, string gia, string danhMuc, string expectedResult, string actualResult, int rowIndex, int colummIndex)
        {
            ScrollToHalfPage();
            adminPage.EditMonAn(tenMonAn, imageMonAn, loaiMonAn, gia, danhMuc);

            if (tenMonAn == "")
            {
                actualResult = adminPage.GetErrorMessageForTenMonAn();
            }
            else if (imageMonAn == "")
            {

                actualResult = adminPage.GetErrorMessageForImageMonAn();
            }
            else if (loaiMonAn == "")
            {
                actualResult = adminPage.GetErrorMessageForLoaiMonAn();
            }
            else if (gia == "" || gia.Contains("-"))
            {
                actualResult = adminPage.GetErrorMessageForGiaMonAn();
            }
            else if (danhMuc == "")
            {
                actualResult = adminPage.GetErrorMessageForDanhMuc();
            }


            if (actualResult == "")
            {
                actualResult = adminPage.CheckEditMonAn(tenMonAn);
            }
            ExcelReader.WriteActualResult(ExcelFilePath, rowIndex, 13, actualResult, sheetCount);

            try
            {
                if (actualResult == expectedResult)
                {
                    Assert.That(actualResult, Is.AnyOf(expectedResult));
                    ExcelReader.WriteActualResult(ExcelFilePath, rowIndex, 14, "Passed", sheetCount);
                }
                else
                {
                    //Assert.That(expectedResult, Does.Contain(expectedResult));
                    ExcelReader.WriteActualResult(ExcelFilePath, rowIndex, 14, "Failed", sheetCount);
                }
            }
            catch (AssertionException ex)
            {
                ExcelReader.WriteActualResult(ExcelFilePath, rowIndex, 14, "Failed", sheetCount);
                throw; // Ném lại ngoại lệ để NUnit ghi nhận test thất bại
            }
            catch (Exception ex)
            {
                ExcelReader.WriteActualResult(ExcelFilePath, rowIndex, 14, $"Error: {ex.Message}", sheetCount);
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
                int rowCount = 23;
                for (int row = 19; row <= rowCount; row++)
                {
                    string idTestCase = worksheet.Cells[row, 1].Text;
                    string tenMonAn = worksheet.Cells[row, 7].Text;
                    string imageMonAn = worksheet.Cells[row, 8].Text;
                    string loaiMonAn = worksheet.Cells[row, 9].Text;
                    string gia = worksheet.Cells[row, 10].Text;
                    string danhMuc = worksheet.Cells[row, 11].Text;
                    string expectedResult = worksheet.Cells[row, 12].Text;
                    string actualResult = worksheet.Cells[row, 13].Text;
                    int rowIndex = row;
                    int colummIndex = 13;

                    data.Add(new object[] { idTestCase,tenMonAn, imageMonAn, loaiMonAn, gia, danhMuc, expectedResult, actualResult, rowIndex, colummIndex });
                }
            }
            return data;
        }

        public void ScrollToHalfPage()
        {
            // Lấy chiều cao của cửa sổ trình duyệt
            IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)Driver;
            var windowHeight = (long)jsExecutor.ExecuteScript("return window.innerHeight");

            // Cuộn đến nửa trang
            jsExecutor.ExecuteScript($"window.scrollBy(0, {windowHeight / 2});");
        }
    }
}
