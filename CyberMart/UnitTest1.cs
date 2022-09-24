

using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium;
using System;
using System.Windows.Forms;
using Keys = System.Windows.Forms.Keys;
using System.Threading;

namespace CyberMart
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void SignupForm()
        {

            IWebDriver driver = new ChromeDriver();

            driver.Navigate().GoToUrl("https://cybermart.pk/customer/account/create/");

            driver.Manage().Window.Maximize();

            IWebElement name = driver.FindElement(By.Id("firstname"));
            name.SendKeys("Ahmad" + Keys.Tab);

            IWebElement lname = driver.FindElement(By.Id("lastname"));
            lname.SendKeys("Raza" + Keys.Tab);


            IWebElement chkb = driver.FindElement(By.XPath("//span[text()='Allow remote shopping assistance']"));
            chkb.Click();


            IWebElement email = driver.FindElement(By.Id("email_address"));
            email.SendKeys("ahmad1@gmail.com" + Keys.Tab);


            IWebElement password = driver.FindElement(By.Id("password"));
            password.SendKeys("Cyber12345@" + Keys.Tab);

            IWebElement cpassword = driver.FindElement(By.Id("password-confirmation"));
            cpassword.SendKeys("Cyber12345@" + Keys.Tab);




            IWebElement chkb1 = driver.FindElement(By.Id("remember_medJpTpG8sMj"));
            chkb1.Click();




            IWebElement btn = driver.FindElement(By.XPath("//span[text()='Create an Account']"));
            btn.Click();

        }
        [TestMethod]
        public void LoginForm()
        {
            IWebDriver driver = new ChromeDriver();

            driver.Navigate().GoToUrl("https://cybermart.pk/");

            driver.Manage().Window.Maximize();

            IWebElement acc = driver.FindElement(By.XPath("//span[text()='Your account']"));
            acc.Click();

            IWebElement emaill = driver.FindElement(By.Id("email"));
            emaill.SendKeys("ahmadraza11m18@gmail.com"+Keys.Tab);


            IWebElement pass = driver.FindElement(By.Id("email"));
            pass.SendKeys("Cybermart123@"+Keys.Tab);

            IWebElement rpass = driver.FindElement(By.XPath("//span[text()='Remember Me']"));
           

            if (rpass.Selected)
            {
                MessageBox.Show("Check boxk is selected");

            }
            else if (!rpass.Selected)
            {
                rpass.Click();
            }
            Thread.Sleep(3000);

            IWebElement btn2 = driver.FindElement(By.Id("send2"));
            btn2.Click();
        }
    }
}