using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_DBCLPM.Pages
{
    public class UserPage : BasePage
    {
        string kq;
        public UserPage(IWebDriver driver) : base(driver) { }

        private By Email => By.Id("email");
        private By Password => By.Id("password");
        private By Name => By.Id("name");
        private By Phone => By.Id("phone");
        private By Address => By.Id("address");
        private By CheckBoxTerms => By.Id("terms");
        private By BtnRegister => By.Id("btnregister");




        public void NhapEmail(string emailUser)
        {
            IWebElement ele = Driver.FindElement(Email);
            ele.Clear();
            ele.SendKeys(emailUser);
        }
        public void NhapPass(string passUser)
        {
            IWebElement ele = Driver.FindElement(Password);
            ele.Clear();
            ele.SendKeys(passUser);
        }
        public void NhapName(string nameUser)
        {
            IWebElement ele = Driver.FindElement(Name);
            ele.Clear();
            ele.SendKeys(nameUser);
        }
        public void NhapPhone(string phoneUser)
        {
            IWebElement ele = Driver.FindElement(Phone);
            ele.Clear();
            ele.SendKeys(phoneUser);
        }
        public void NhapAddress(string addressUser)
        {
            IWebElement ele = Driver.FindElement(Address);
            ele.Clear();
            ele.SendKeys(addressUser);
        }
        public void ClickCheckBox()
        {
            Driver.FindElement(CheckBoxTerms).Click();
        }
        public void ClickDangKi()
        {
            Driver.FindElement(BtnRegister).Click();
        }
        public string CheckRegister() 
        {
            string sucessPath = "http://localhost/mcdonaldver-main/mcDelivery/mcDeliver.php";
            if (Driver.Url == sucessPath) 
            {
                return kq = "Đăng kí và chuyển đến trang đăng nhập thành công";
            }
            return kq = "Đăng kí thất bại";
        }
        public void ScrollToHalfPage()
        {
            // Lấy chiều cao của cửa sổ trình duyệt
            IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)Driver;
            var windowHeight = (long)jsExecutor.ExecuteScript("return window.innerHeight");

            // Cuộn đến nửa trang
            jsExecutor.ExecuteScript($"window.scrollBy(0, {windowHeight / 2});");
        }

        public void RegisterUser(string emailUser, string passUser, string nameUser, string phoneUser, string addressUser) 
        {
            NhapEmail(emailUser);
            NhapPass(passUser);
            NhapName(nameUser);
            NhapPhone(phoneUser);
            NhapAddress(addressUser);
            ScrollToHalfPage();
            ClickCheckBox();
            ClickDangKi();
            
        }
    }
}
