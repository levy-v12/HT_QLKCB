using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using AutomationTest.Controllers;
using AutomationTest.DataTest;    // Đã sửa: dùng Data thay cho DataTest
using AutomationTest.TestPages;

namespace AutomationTest.TestScenarios
{
    /// <summary>
    /// Test Scenario: Kiểm thử chức năng đăng nhập trang Admin
    /// Mỗi TestCase mô tả 1 tình huống đăng nhập khác nhau
    /// </summary>
    [TestClass]
    public class AdLoginTest
    {
        private IWebDriver driver;
        private AdLoginPage loginPage;
        private AdHomePage homePage;

        /// <summary>
        /// Khởi tạo browser và mở trang Login trước mỗi test
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            driver = BrowserDriver.CreateDriver();
            driver.Navigate().GoToUrl(Data.Admin.LoginUrl);   // Đã sửa DataTest → Data

            loginPage = new AdLoginPage(driver);
            homePage = new AdHomePage(driver);
        }

        /// <summary>
        /// Đóng browser sau mỗi test để tránh memory leak
        /// </summary>
        [TestCleanup]
        public void TearDown()
        {
            driver?.Quit();
        }

        // ============================================================
        // TEST CASE 01
        // Đăng nhập thành công với tài khoản hợp lệ
        // ============================================================
        [TestMethod]
        public void TC01_ValidLogin_Success()
        {
            loginPage.Login(Data.Admin.ValidUsername, Data.Admin.ValidPassword);

            // Kiểm tra dashboard hiển thị là dấu hiệu đăng nhập thành công
            Assert.IsTrue(homePage.IsDashboardVisible(), "Đăng nhập thất bại!");
        }

        // ============================================================
        // TEST CASE 02
        // Đăng nhập thất bại khi bỏ trống Username
        // ============================================================
        [TestMethod]
        public void TC02_EmptyUsername()
        {
            loginPage.Login("", Data.Admin.ValidPassword);

            Assert.IsTrue(loginPage.IsErrorPopupDisplayed(Data.Admin.ErrorMessage),
                "Không hiển thị lỗi khi username rỗng");

            Assert.IsTrue(loginPage.WaitErrorPopupDisappear(),
                "Popup lỗi không biến mất đúng thời gian");

            Assert.IsTrue(loginPage.IsOnLoginPage(),
                "Không quay lại đúng trang Login sau lỗi");
        }

        // ============================================================
        // TEST CASE 03
        // Đăng nhập thất bại khi bỏ trống Password
        // ============================================================
        [TestMethod]
        public void TC03_EmptyPassword()
        {
            loginPage.Login(Data.Admin.ValidUsername, "");

            Assert.IsTrue(loginPage.IsErrorPopupDisplayed(Data.Admin.ErrorMessage),
                "Không hiển thị lỗi khi password rỗng");

            Assert.IsTrue(loginPage.WaitErrorPopupDisappear(),
                "Popup lỗi không biến mất đúng thời gian");

            Assert.IsTrue(loginPage.IsOnLoginPage(),
                "Không quay lại đúng trang Login sau lỗi");
        }

        // ============================================================
        // TEST CASE 04
        // Đăng nhập thất bại khi sai Password
        // ============================================================
        [TestMethod]
        public void TC04_WrongPassword()
        {
            loginPage.Login(Data.Admin.ValidUsername, Data.Admin.WrongPassword);

            Assert.IsTrue(loginPage.IsErrorPopupDisplayed(Data.Admin.ErrorMessage),
                "Không hiển thị lỗi khi password sai");

            Assert.IsTrue(loginPage.WaitErrorPopupDisappear(),
                "Popup lỗi không biến mất đúng thời gian");

            Assert.IsTrue(loginPage.IsOnLoginPage(),
                "Không quay lại đúng trang Login");
        }

        // ============================================================
        // TEST CASE 05
        // Đăng nhập thất bại khi sai Username
        // ============================================================
        [TestMethod]
        public void TC05_WrongUsername()
        {
            loginPage.Login(Data.Admin.WrongUsername, Data.Admin.ValidPassword);

            Assert.IsTrue(loginPage.IsErrorPopupDisplayed(Data.Admin.ErrorMessage),
                "Không hiển thị lỗi khi username sai");

            Assert.IsTrue(loginPage.WaitErrorPopupDisappear(),
                "Popup lỗi không biến mất đúng thời gian");

            Assert.IsTrue(loginPage.IsOnLoginPage(),
                "Không quay lại đúng trang Login");
        }
    }
}
