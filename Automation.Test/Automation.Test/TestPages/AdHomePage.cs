using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace AutomationTest.TestPages
{
    public class AdHomePage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public AdHomePage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        public bool IsDashboardVisible()
        {
            try
            {
                wait.Until(d => d.FindElement(By.Id("mainnav-menu")).Displayed);
                return true;
            }
            catch { return false; }
        }
    }
}
