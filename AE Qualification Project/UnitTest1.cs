using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace AE_Qualification_Project
{
    public class Tests
    {
        private ChromeDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();

            driver.Manage().Window.Maximize();
        }

        [TestCase("https://www.google.com", "Google")]
        public void NavigateToUrl(string url, string expectedTitle)
        {
            driver.Navigate().GoToUrl(url);
            Assert.That(driver.Title, Does.Contain(expectedTitle));
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}
