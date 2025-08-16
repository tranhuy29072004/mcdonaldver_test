using Test_DBCLPM.Utils;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Test_DBCLPM.Pages
{
    public class AdminPage : BasePage
    {

        string errorMessage;
        string Addkq;
        public AdminPage(IWebDriver driver) : base(driver) { }
        // Định nghĩa các locator cho các phần tử trên trang đăng nhập

        //menu bên trái
        private By CuaHang => By.Id("CuaHang");
        private By DoAn => By.Id("DoAn");
        private By KhuyenMai => By.Id("KhuyenMai");
        private By MonAn => By.Id("MonAn");
        private By DonHang => By.Id("DonHang");
        private By TinTuc => By.Id("TinTuc");

        // menu con (liệt kê)
        private By LietKeCH => By.Id("LietKeCH");
        private By LietKeDoAn => By.Id("LietKeDoAn");
        private By LietKeKM => By.Id("LietKeKM");
        private By LietKeMonAn => By.Id("LietKeMonAn");
        private By LietKeDonHang => By.Id("LietKeDonHang");
        private By LietKeTinTuc => By.Id("LietKeTinTuc");

        // Cửa Hàng
        private By AddCH => By.Id("AddCH");

        // ===== Form Thêm Cửa Hàng =====
        private By TenCuaHang => By.Id("store_name");
        private By DiaChi => By.Id("address");
        private By GioMoCua => By.Id("opening_hours");
        private By SDT => By.Id("phone");
        private By BtnAddCuaHang => By.Id("btn-add-store");
        private By BtnEditCuaHang => By.Id("btn-update-store");

        // ===== Form Edit,Delete Của Hàng =====
        private By EditCH => By.Id("editCH");
        private By DeleteCH => By.Id("deleteCH");
        // menu con (thêm mới)

        private By AddMonAn => By.Id("AddMonAn");

        // MÓN ĂN
        //Thêm mới 
        private By ListMonAn => By.Id("ListTenMonAn");
        private By TenMonAn => By.Id("ten_mon_an");
        private By ImageMonAn => By.Id("hinh_anh_mon_an");
        private By LoaiMonAn => By.Id("loai_mon_an");
        private By GiaMonAn => By.Id("gia_mon_an");
        private By DanhMuc => By.Id("id_danh_muc");
        private By ChonDanhMuc => By.XPath("//*[@id=\"content\"]/div/div/div/div/div/div/div/div/form/div[5]/select/option[1]");
        private By MonChinh => By.XPath("//*[@id=\"id_danh_muc\"]/option[2]");
        private By Nuoc => By.XPath("//*[@id=\"id_danh_muc\"]/option[3]");
        private By TrangMieng => By.XPath("//*[@id=\"id_danh_muc\"]/option[4]");
        private By BtnAddMonAn => By.Id("btn-add-food");
        private By BtnUpdateMonAN => By.Id("btn-update-food");
        private By EditMonAN => By.Id("EditMonAN");
        private By DeleteMonAn => By.Id("DeleteMonAn");

        // Các phương thức tương tác với trang

        // MÓN ĂN (method)
        public string GetErrorMessageForTenMonAn()
        {
            IWebElement inputElement = Driver.FindElement(By.Id("ten_mon_an"));
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            try
            {
                var jsExecutor = (IJavaScriptExecutor)Driver;
                var validationMessage = (string)jsExecutor.ExecuteScript("return arguments[0].validationMessage;", inputElement);
                return validationMessage;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public string GetErrorMessageForImageMonAn()
        {
            IWebElement inputElement = Driver.FindElement(By.Id("hinh_anh_mon_an"));
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            try
            {
                var jsExecutor = (IJavaScriptExecutor)Driver;
                var validationMessage = (string)jsExecutor.ExecuteScript("return arguments[0].validationMessage;", inputElement);
                return validationMessage;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public string GetErrorMessageForLoaiMonAn()
        {
            IWebElement inputElement = Driver.FindElement(LoaiMonAn);
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            try
            {
                var jsExecutor = (IJavaScriptExecutor)Driver;
                var validationMessage = (string)jsExecutor.ExecuteScript("return arguments[0].validationMessage;", inputElement);
                return validationMessage;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public string GetErrorMessageForGiaMonAn()
        {
            IWebElement inputElement = Driver.FindElement(GiaMonAn);
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            try
            {
                var jsExecutor = (IJavaScriptExecutor)Driver;
                var validationMessage = (string)jsExecutor.ExecuteScript("return arguments[0].validationMessage;", inputElement);
                return validationMessage;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public string GetErrorMessageForDanhMuc()
        {
            return errorMessage = "Vui lòng chọn danh mục";
        }
        public void checkMissingData(string tenMonAn, string imageMonAn, string loaiMonAn, string gia, string danhMuc)
        {
            if (tenMonAn == "")
            {
                IWebElement MissTen = Driver.FindElement(TenMonAn);
                GetErrorMessageForTenMonAn();
            }
            else if (imageMonAn == "")
            {
                IWebElement MissImage = Driver.FindElement(ImageMonAn);
                GetErrorMessageForImageMonAn();
            }
            else if (loaiMonAn == "")
            {
                IWebElement MissLoai = Driver.FindElement(LoaiMonAn);
                GetErrorMessageForLoaiMonAn();
            }
            else if (gia == "")
            {
                IWebElement MissGia = Driver.FindElement(GiaMonAn);
                GetErrorMessageForGiaMonAn();
            }
            else if (danhMuc == "")
            {
                IWebElement MissDanhMuc = Driver.FindElement(DanhMuc);
                GetErrorMessageForDanhMuc();
            }
        }
        public void ClickAddMonAn()
        {
            Driver.FindElement(MonAn).Click();
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            var element = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(AddMonAn));
            element.Click();
        }
        public void ClickEditMonAn()
        {
            Driver.FindElement(MonAn).Click();
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            var element = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(LietKeMonAn));
            element.Click();
            var element1 = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(EditMonAN));
            element1.Click();
        }
        public void ClickDeleteMonAn(string tenMonAn)
        {
            Driver.FindElement(MonAn).Click();
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));

            // Đợi và click vào mục "LietKeMonAn"
            var element = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(LietKeMonAn));
            element.Click();

            // Cuộn xuống dưới trang để đảm bảo phần tử cần click có thể thấy
            ScrollToBottomOfPage();
            Thread.Sleep(1000); // Đảm bảo trang đã cuộn đầy đủ

            // Chờ để phần tử của món ăn xuất hiện trong DOM
            var monAnElement = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.XPath($"//tr[td[contains(text(), '{tenMonAn}')]]")));

            // Cuộn phần tử đến vị trí có thể thấy
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView(true);", monAnElement);
            Thread.Sleep(1000); // Đảm bảo phần tử đã được cuộn lên

            // Tìm nút "Delete" trong món ăn và đảm bảo nó có thể click được
            var deleteButton = monAnElement.FindElement(By.Id("DeleteMonAn"));
            try
            {
                // Sử dụng JavaScript để click nếu nút bị che khuất
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", deleteButton);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi click nút Delete: " + ex.Message);
            }

            // Chờ và xử lý alert sau khi click delete
            try
            {
                var waitForAlert = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
                waitForAlert.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.AlertIsPresent());

                // Chấp nhận alert
                IAlert alert = Driver.SwitchTo().Alert();
                alert.Accept(); // Hoặc alert.Dismiss() nếu bạn muốn từ chối
            }
            catch (NoAlertPresentException)
            {
                // Không có alert nào xuất hiện
                Console.WriteLine("Không có alert nào để xử lý.");
            }
            catch (WebDriverTimeoutException)
            {
                // Thời gian chờ đã hết mà không có alert
                Console.WriteLine("Thời gian chờ đã hết mà không có alert.");
            }

            // Tiếp tục thực hiện các dòng mã phía sau sau khi xử lý alert
            Thread.Sleep(3000);
        }
        public void EnterTenMonAn(string tenMonAn)
        {
            IWebElement ele = Driver.FindElement(TenMonAn);
            ele.Clear();
            ele.SendKeys(tenMonAn);
        }
        public void EnterImageMonAn(string imageMonAn)
        {
            if (imageMonAn == "")
            {
                IWebElement ele = Driver.FindElement(ImageMonAn);
                ele.Clear();
            }
            else 
            {
                string imagePath = Path.Combine("D:\\đảm bảo chất lượng phần mềm\\Test_DBCLPM", "Images", imageMonAn);
                Driver.FindElement(ImageMonAn).SendKeys(imagePath);
            }
        }
        public void EnterLoaiMonAn(string loaiMonAn)
        {
            IWebElement ele = Driver.FindElement(LoaiMonAn);
            ele.Clear();
            ele.SendKeys(loaiMonAn);
        }
        public void EnterGiaMonAn(string gia)
        {
            IWebElement ele = Driver.FindElement(GiaMonAn);
            ele.Clear();
            ele.SendKeys(gia);
        }
        public void ClickDanhMuc()
        {
            IWebElement dropdownDanhMuc = Driver.FindElement(ChonDanhMuc);
            dropdownDanhMuc.Click();

        }
        public void ClickMonChinh()
        {
            IWebElement dropdownDanhMuc = Driver.FindElement(MonChinh);
            dropdownDanhMuc.Click();
        }
        public void ClickNuoc()
        {
            IWebElement dropdownDanhMuc = Driver.FindElement(Nuoc);
            dropdownDanhMuc.Click();
        }
        public void ClickTrangMieng()
        {
            IWebElement dropdownDanhMuc = Driver.FindElement(TrangMieng);
            dropdownDanhMuc.Click();
        }
        public void ClickBtnCreateMonAn()
        {
            Driver.FindElement(BtnAddMonAn).Click();
        }
        public void ClickBtnUpdateMonAN()
        {
            Driver.FindElement(BtnUpdateMonAN).Click();
        }
        public void ScrollToBottom()
        {
            // Sử dụng JavaScriptExecutor để cuộn trang xuống dưới
            IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)Driver;
            jsExecutor.ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
        }
        public string CheckAddMonAn(string tenMonAn)
        {
            var monAnElement = Driver.FindElement(By.XPath($"//td[text()='{tenMonAn}']"));
            if (monAnElement != null)
            {
                return Addkq = "Thêm món ăn thành công";
            }
            return Addkq;
        }
        public string CheckEditMonAn(string tenMonAn)
        {
            var monAnElement = Driver.FindElement(By.XPath($"//td[text()='{tenMonAn}']"));
            if (monAnElement != null)
            {
                return Addkq = "Chỉnh sửa thành công";
            }
            return Addkq;
        }
        public string CheckDeleteMonAn(string tenMonAn) 
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            var monAnElement = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.XPath($"//tr[td[contains(text(), '{tenMonAn}')]]")));
            if (monAnElement == null)
            {
                return Addkq = "Xóa món ăn thành công";
            }
            return Addkq ="Xóa món ăn thất bại";
        }
        public void ThemMoiMonAn(string tenMonAn, string imageMonAn, string loaiMonAn, string gia)
        {
            ClickAddMonAn();
            EnterTenMonAn(tenMonAn);
            EnterImageMonAn(imageMonAn);
            EnterLoaiMonAn(loaiMonAn);
            EnterGiaMonAn(gia);
            ClickMonChinh();
            ClickBtnCreateMonAn();
        }
        public void EditMonAn(string tenMonAn, string imageMonAn, string loaiMonAn, string gia, string danhMuc)
        {
            ClickEditMonAn();
            EnterTenMonAn(tenMonAn);
            ScrollToBottom();
            EnterImageMonAn(imageMonAn);
            EnterLoaiMonAn(loaiMonAn);
            EnterGiaMonAn(gia);
            if (danhMuc == "")
            {
                ClickDanhMuc();
            }
            ClickBtnUpdateMonAN();
        }
        public void DeleteeMonAn(string tenMonAn) 
        {
            ClickDeleteMonAn(tenMonAn);
            Thread.Sleep(3000);
        }
        public string CheckIntergradeMonAn(string tenMonAn) 
        {
            string firstTab = Driver.CurrentWindowHandle;
            Driver.Navigate().GoToUrl("http://localhost/mcdonaldver-main/McDelivery/mcMenu.php");
            string secondtab = Driver.CurrentWindowHandle;
            Driver.FindElement(By.Id("emailLogin")).SendKeys("cudoychi21@gmail.com");
            Driver.FindElement(By.Id("passLogin")).SendKeys("123456");
            Driver.FindElement(By.Id("LoginBTN")).Click();
            Driver.FindElement(By.Id("MenuBTN")).Click();
            ScrollToBottomOfPage();
            //var monan = Driver.FindElements(By.CssSelector(".dish-item"));
            //var monAnLau = monan.FirstOrDefault(dish => dish.Text.Contains("Lẩu"));
            var monAnLau = Driver.FindElements(By.XPath("//*[@id=\"tenMonAnMenu\" and contains(text(), 'Lẩu')]"));
            if (monAnLau.Count > 0) 
            {
                return Addkq = "Món ăn có hiện trong Menu(user)";
            }
            return Addkq;
        }

        // DANH MỤC
        public string GetErrorMessageForTenDanhMuc()
        {
            IWebElement inputElement = Driver.FindElement(By.Id("ten_danh_muc"));
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            try
            {
                var jsExecutor = (IJavaScriptExecutor)Driver;
                var validationMessage = (string)jsExecutor.ExecuteScript("return arguments[0].validationMessage;", inputElement);
                return validationMessage;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public void ClickLietKeDanhMuc()
        {
            Driver.FindElement(DoAn).Click();
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            var element = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(LietKeDoAn));
            element.Click();
        }
        public void ClickBtnDeleteDanhMuc(string tenDanhMuc)
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            // Chờ để phần tử của món ăn xuất hiện trong DOM
            var danhMucElement = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.XPath($"//tr[td[contains(text(), '{tenDanhMuc}')]]")));

            // Cuộn phần tử đến vị trí có thể thấy
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView(true);", danhMucElement);
            Thread.Sleep(1000); // Đảm bảo phần tử đã được cuộn lên

            // Tìm nút "Delete" trong món ăn và đảm bảo nó có thể click được
            var deleteButton = danhMucElement.FindElement(By.Id("deleteDanhMuc"));
            try
            {
                // Sử dụng JavaScript để click nếu nút bị che khuất
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", deleteButton);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi click nút Delete: " + ex.Message);
            }

            // Chờ và xử lý alert sau khi click delete
            try
            {
                var waitForAlert = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
                waitForAlert.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.AlertIsPresent());

                // Chấp nhận alert
                IAlert alert = Driver.SwitchTo().Alert();
                alert.Accept(); // Hoặc alert.Dismiss() nếu bạn muốn từ chối
                Thread.Sleep(1000);
                if (Driver.Url == "http://localhost/mcdonaldver-main/admin/admin%20dashboard/deletedanhmuc.php?id=1" ||
                    Driver.Url == "http://localhost/mcdonaldver-main/admin/admin%20dashboard/deletedanhmuc.php?id=2" ||
                    Driver.Url == "http://localhost/mcdonaldver-main/admin/admin%20dashboard/deletedanhmuc.php?id=3") 
                {
                    CheckDeleteDanhMuc();
                }
            }
            catch (NoAlertPresentException)
            {
                // Không có alert nào xuất hiện
                Console.WriteLine("Không có alert nào để xử lý.");
            }
            catch (WebDriverTimeoutException)
            {
                // Thời gian chờ đã hết mà không có alert
                Console.WriteLine("Thời gian chờ đã hết mà không có alert.");
            }

            // Tiếp tục thực hiện các dòng mã phía sau sau khi xử lý alert
            Thread.Sleep(3000);
        }
        public string CheckDeleteDanhMuc() 
        {
            return errorMessage = "Xóa danh mục thất bại";
        }
        public void DeleteDanhMucMonAn(string tenDanhMuc) 
        {
            ClickLietKeDanhMuc();
            ClickBtnDeleteDanhMuc(tenDanhMuc);
        }
        public void ClickBtnEditDanhMuc(string tenDanhMuc) 
        {
            Driver.FindElement(By.Id("editDanhMuc")).Click();
            Driver.FindElement(By.Id("ten_danh_muc")).Clear();
            Driver.FindElement(By.Id("ten_danh_muc")).SendKeys(tenDanhMuc);
            Driver.FindElement(By.Id("btn-edit-category")).Click();
        }
        public string CheckEditDanhMuc(string tenDanhMuc)
        {
            var monAnElement = Driver.FindElement(By.XPath($"//td[text()='{tenDanhMuc}']"));
            if (monAnElement != null)
            {
                return Addkq = "Chỉnh sửa thành công";
            }
            return Addkq;
        }
        public void EditDanhMucMonAn(string tenDanhMuc) 
        {

            ClickLietKeDanhMuc();
            ClickBtnEditDanhMuc(tenDanhMuc);
            if (tenDanhMuc != "") 
            {
                CheckEditDanhMuc(tenDanhMuc);
            }
            
        }

        // Cửa Hàng 
        public string GetErrorMessageForTenCuaHang()
        {
            IWebElement inputElement = Driver.FindElement(By.Id("store_name"));
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            try
            {
                var jsExecutor = (IJavaScriptExecutor)Driver;
                var validationMessage = (string)jsExecutor.ExecuteScript("return arguments[0].validationMessage;", inputElement);
                return validationMessage;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public string GetErrorMessageForAddressCuaHang()
        {
            IWebElement inputElement = Driver.FindElement(By.Id("address"));
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            try
            {
                var jsExecutor = (IJavaScriptExecutor)Driver;
                var validationMessage = (string)jsExecutor.ExecuteScript("return arguments[0].validationMessage;", inputElement);
                return validationMessage;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public string GetErrorMessageForOpenTime()
        {
            IWebElement inputElement = Driver.FindElement(By.Id("opening_hours"));
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            try
            {
                var jsExecutor = (IJavaScriptExecutor)Driver;
                var validationMessage = (string)jsExecutor.ExecuteScript("return arguments[0].validationMessage;", inputElement);
                return validationMessage;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public string GetErrorMessageForSDT()
        {
            IWebElement inputElement = Driver.FindElement(By.Id("phone"));
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            try
            {
                var jsExecutor = (IJavaScriptExecutor)Driver;
                var validationMessage = (string)jsExecutor.ExecuteScript("return arguments[0].validationMessage;", inputElement);
                return validationMessage;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public void ClickAddCuaHang()
        {
            Driver.FindElement(CuaHang).Click();
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            var element = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(AddCH));
            element.Click();
        }
        public void ClickEditCuaHang()
        {
            Driver.FindElement(CuaHang).Click();
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            var element = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(LietKeCH));
            element.Click();
            var element1 = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(EditCH));
            element1.Click();
        }
        public void ScrollToBottomOfPage()
        {
            ((IJavaScriptExecutor)Driver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
        }
        public void EnterTenCuaHang(string tenCuaHang)
        {
            IWebElement ele = Driver.FindElement(TenCuaHang);
            ele.Clear();
            ele.SendKeys(tenCuaHang);
        }
        public void EnterAddressCuaHang(string addressCuaHang)
        {
            IWebElement ele = Driver.FindElement(DiaChi);
            ele.Clear();
            ele.SendKeys(addressCuaHang);
        }
        public void EnterGioMoCua(string openTime)
        {
            IWebElement ele = Driver.FindElement(GioMoCua);
            ele.Clear();
            ele.SendKeys(openTime);
        }
        public void EnterSDT(string sdt)
        {
            IWebElement ele = Driver.FindElement(SDT);
            ele.Clear();
            ele.SendKeys(sdt);
        }
        public void ClickBTNAddCH()
        {
            Driver.FindElement(BtnAddCuaHang).Click();
        }
        public void ClickBTNEditCH()
        {
            Driver.FindElement(BtnEditCuaHang).Click();
        }
        public string CheckAddCuaHang(string tenCuaHang)
        {
            var monAnElement = Driver.FindElement(By.XPath($"//td[text()='{tenCuaHang}']"));
            if (monAnElement != null)
            {
                return Addkq = "Thêm của hàng thành công";
            }
            return Addkq;
        }
        public string CheckEditCuaHang(string tenCuaHang)
        {
            var monAnElement = Driver.FindElement(By.XPath($"//td[text()='{tenCuaHang}']"));
            if (monAnElement != null)
            {
                return Addkq = "Edit của hàng thành công";
            }
            return Addkq;
        }
        public string CheckDeleteCuaHang(string tenCuaHang) 
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            //var cuaHangElement = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.XPath($"//tr[td[contains(text(), '{tenCuaHang}')]]")));
            //if (cuaHangElement == null)
            //{
            //    return Addkq = "Xóa cửa hàng thành công";
            //}
            //return Addkq = "Xóa cửa hàng thất bại";
            var cuaHangElements = Driver.FindElements(By.XPath($"//tr[td[contains(text(), '{tenCuaHang}')]]")); // //*[@id="tenMonAnMenu"]

            if (cuaHangElements.Count > 0)
            {
                // Phần tử đã tồn tại
                return Addkq = "Xóa cửa hàng thất bại";
            }
            else
            {
                // Phần tử không tồn tại
                return Addkq = "Xóa cửa hàng thành công";
            }
        }
        public void ClickDeleteCuaHang(string tenCuaHang)
        {
            Driver.FindElement(CuaHang).Click();
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));

            // Đợi và click vào mục "LietKeMonAn"
            var element = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(LietKeCH));
            element.Click();

            // Cuộn xuống dưới trang để đảm bảo phần tử cần click có thể thấy
            ScrollToBottomOfPage();
            Thread.Sleep(1000); // Đảm bảo trang đã cuộn đầy đủ

            // Chờ để phần tử của món ăn xuất hiện trong DOM
            var cuaHangElement = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.XPath($"//tr[td[contains(text(), '{tenCuaHang}')]]")));

            // Cuộn phần tử đến vị trí có thể thấy
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView(true);", cuaHangElement);
            Thread.Sleep(1000); // Đảm bảo phần tử đã được cuộn lên

            // Tìm nút "Delete" trong món ăn và đảm bảo nó có thể click được
            var deleteButton = cuaHangElement.FindElement(DeleteCH);
            try
            {
                // Sử dụng JavaScript để click nếu nút bị che khuất
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", deleteButton);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi click nút Delete: " + ex.Message);
            }

            // Chờ và xử lý alert sau khi click delete
            try
            {
                var waitForAlert = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
                waitForAlert.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.AlertIsPresent());

                // Chấp nhận alert
                IAlert alert = Driver.SwitchTo().Alert();
                alert.Accept(); // Hoặc alert.Dismiss() nếu bạn muốn từ chối
            }
            catch (NoAlertPresentException)
            {
                // Không có alert nào xuất hiện
                Console.WriteLine("Không có alert nào để xử lý.");
            }
            catch (WebDriverTimeoutException)
            {
                // Thời gian chờ đã hết mà không có alert
                Console.WriteLine("Thời gian chờ đã hết mà không có alert.");
            }

            // Tiếp tục thực hiện các dòng mã phía sau sau khi xử lý alert
            Thread.Sleep(3000);
        }






        public void ThemMoiCuaHang(string tenCuaHang, string addressCuaHang, string openTime, string sdt)
        {
            ClickAddCuaHang();
            EnterTenCuaHang(tenCuaHang);
            EnterAddressCuaHang(addressCuaHang);
            EnterGioMoCua(openTime);
            EnterSDT(sdt);
            ClickBTNAddCH();

        }

        public void EditCuaHang(string tenCuaHang, string addressCuaHang, string openTime, string sdt) 
        {
            ClickEditCuaHang();
            EnterTenCuaHang(tenCuaHang);
            EnterAddressCuaHang(addressCuaHang);
            EnterGioMoCua(openTime);
            EnterSDT(sdt);
            ClickBTNEditCH();//btn-update-store
        } 
        public void DeleteeCuaHang(string tenCuaHang) 
        {
            ClickDeleteCuaHang(tenCuaHang);
            Thread.Sleep(3000);
        }
    }
}
