using static AE_Qualification_Project.Locators.HerokAppPageLocators;
using OpenQA.Selenium;
using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;

namespace AE_Qualification_Project.Pages
{
    public class HerokAppPage
    {
        IWebDriver driver;

        public HerokAppPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        [AllureStep("Go To Data Tables")]
        public void GoToDataTables()
        {
            var sortableTablesLink = driver.FindElement(SortableDataTableLink);
            sortableTablesLink.Click();
        }

        [AllureStep("Is Data Tables Page Opened")]
        public bool IsDataTablesPageOpen()
        {
            var sortableTablesPage = driver.FindElement(SecondDataTable);
            return sortableTablesPage.Displayed;
        }

        [AllureStep("Find Entry In Table")]
        public string FindEntryInTable(string entryData)
        {
            var entryXpath = By.XPath(string.Format(SecondDataTableEntry, entryData));
            var entryElement = driver.FindElement(entryXpath);
            return entryElement.Text;
        }

        [AllureStep("Sort Second Table By Name")]
        public void SortSecondTableByName()
        {
            var sortTableButton = driver.FindElement(SortDataTableButton);
            sortTableButton.Click();
        }

        [AllureStep("Obtain First Entry On Table")]
        public string GetFirstEntry()
        {
            var entryElement = driver.FindElement(SecondTableFirstEntry);
            return entryElement.Text;
        }

        [AllureStep("Are Specified Names On Table")]
        public bool HasNamesPresentOnTable(List<string> names)
        {
            var pageLastNames = driver.FindElements(SecondTableLastNames).Select(element => element.Text).ToList();
            var missingNames = pageLastNames.Except(names);

            return !missingNames.Any();
        }

        [AllureStep("Get First Names On Table")]
        public List<string> GetFirstNameEntries()
        {
            var namesList = driver.FindElements(SecondTableFirstNames).Select(element => element.Text).ToList();
            return namesList;
        }
    }
}
