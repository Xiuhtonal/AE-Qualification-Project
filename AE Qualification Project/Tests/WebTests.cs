using AE_Qualification_Project.Pages;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using OpenQA.Selenium.Chrome;

namespace AE_Qualification_Project.Tests
{
    [Parallelizable]
    [AllureNUnit]
    public class WebTests
    {
        const string URL = "https://the-internet.herokuapp.com/";

        readonly List<string> ExpectedNames = ["Smith", "Bach", "Doe", "Conway"];

        private ChromeDriver driver;
        private HerokAppPage Page;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl(URL);

            Page = new HerokAppPage(driver);
        }

        [TestCase("jsmith@gmail.com")]
        [TestCase("jdoe@hotmail.com")]
        [TestCase("false@email.com")]
        [AllureName("Validate Sortable Tables")]
        public void ValidateSortableTables(string email)
        {
            // Act
            Page.GoToDataTables();

            // Assert
            var originalTableEntry = Page.GetFirstEntry();
            Assert.That(originalTableEntry, Is.Not.Null);

            // Act
            var tableEntry = Page.FindEntryInTable(email);

            // Assert
            Assert.That(tableEntry, Is.Not.Null);

            // Act
            Page.SortSecondTableByName();

            // Assert
            Assert.That(IsListSorted(Page.GetFirstNameEntries()));
            Assert.That(Page.FindEntryInTable(email), Is.Not.Null);
            Assert.That(Page.HasNamesPresentOnTable(ExpectedNames));
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
            driver?.Dispose();
        }

        [AllureStep("Is List Sorted")]
        private bool IsListSorted(List<string> list)
        {
            var sortedList = list;
            sortedList.Sort();
            return list.Equals(sortedList);
        }
    }
}
