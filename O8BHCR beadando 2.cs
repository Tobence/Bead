using System;
using System.Runtime.Intrinsics.Arm;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using static OpenQA.Selenium.PrintOptions;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace O8BHCR_beadando_2
{

        [TestClass]
    public sealed class LoginTests
    {
            IWebDriver driver;

            [TestInitialize]
            public void Setup()
            {
                driver = new ChromeDriver();

                driver.Navigate().GoToUrl("https://index.hu/");
            }

            [TestCleanup]
            public void Teardown()
            {
                // Thread.Sleep(10000);
                driver.Quit();
            }

            [TestMethod]
            public void PositiveLogin()
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
                var cookie = wait.Until(d => d.FindElement(By.XPath("//*[@id=\"accept-btn\"]/span")));
                cookie.Click();

                var bejelen = driver.FindElement(By.Id("icon-user"));
                bejelen.Click();

                var username = driver.FindElement(By.Id("_iph_login_username"));
                username.SendKeys("reagandonald663@gmail.com");

                var password = driver.FindElement(By.Name("password"));
                password.SendKeys("Asd123");

                var submit = driver.FindElement(By.XPath("//*[@id=\"user-dropdown\"]/ul/li[3]/form/input[4]"));
                submit.Submit();
               
               var ellen = driver.FindElement(By.CssSelector("#icon-user"));
               ellen.Click();
               var logout = driver.FindElement(By.XPath("//*[@id=\"user-dropdown\"]/ul/li[8]/a"));
               Assert.IsTrue(logout.Displayed);
        }   


        [TestMethod]
        public void ErrorLogin()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            var cookie = wait.Until(d => d.FindElement(By.XPath("//*[@id=\"accept-btn\"]/span")));
            cookie.Click();

            var bejelen = driver.FindElement(By.Id("icon-user"));
            bejelen.Click();

            var username = driver.FindElement(By.Name("username"));
            username.SendKeys("reagandonald667@gmail.com");

            var password = driver.FindElement(By.Name("password"));
            password.SendKeys("Asd123");

            var submit = driver.FindElement(By.XPath("//*[@id=\"user-dropdown\"]/ul/li[3]/form/input[4]"));
            submit.Submit();

            WebDriverWait wait2 = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            var asd = wait.Until(d => d.FindElement(By.ClassName("errormsg")));
            var error = driver.FindElement(By.ClassName("errormsg"));
            Assert.IsTrue(error.Displayed);

            Assert.AreEqual("Hibás felhasználónév vagy jelszó!", error.Text);

        }
    }
}