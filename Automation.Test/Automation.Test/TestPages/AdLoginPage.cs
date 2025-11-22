using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace AutomationTest.TestPages
{
    public class AdLoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public AdLoginPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        private IWebElement TxtUsername => driver.FindElement(By.Id("Username"));
        private IWebElement TxtPassword => driver.FindElement(By.Id("Password"));
        private IWebElement BtnLogin => driver.FindElement(By.Id("btnLogin"));
        private By ErrorPopup => By.Id("floating-top-right");

        public void EnterUsername(string username)
        {
            TxtUsername.Clear();
            TxtUsername.SendKeys(username);
        }

        public void EnterPassword(string password)
        {
            TxtPassword.Clear();
            TxtPassword.SendKeys(password);
        }

        public void Login(string user, string pass)
        {
            EnterUsername(user);
            EnterPassword(pass);
            BtnLogin.Click();
        }

        public bool IsErrorPopupDisplayed(string expectedMessage)
        {
            try
            {
                var popup = wait.Until(d =>
                {
                    var el = d.FindElement(ErrorPopup);
                    return el.Displayed && el.Text.Trim() == expectedMessage ? el : null;
                });
                return popup != null;
            }
            catch { return false; }
        }

        public bool WaitErrorPopupDisappear()
        {
            try
            {
                return wait.Until(d =>
                {
                    try
                    {
                        var popup = d.FindElement(ErrorPopup);
                        return !popup.Displayed;
                    }
                    catch (NoSuchElementException) { return true; }
                    catch (StaleElementReferenceException) { return true; }
                });
            }
            catch { return false; }
        }

        public bool IsOnLoginPage()
        {
            return driver.Url.ToLowerInvariant().Contains("/admin/login");
        }
    }
}
