using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace AutomationTest.Controllers
{
    public static class BrowserDriver
    {
        public static IWebDriver CreateDriver()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");

            return new ChromeDriver(options);
        }
    }
}
