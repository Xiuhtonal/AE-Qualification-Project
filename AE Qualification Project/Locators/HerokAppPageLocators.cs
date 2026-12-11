using OpenQA.Selenium;

namespace AE_Qualification_Project.Locators
{
    public static class HerokAppPageLocators
    {
        public static By SortableDataTableLink = By.XPath("//*[@href='/tables']");
        public static By SecondDataTable = By.XPath("//*[@id='table2']");
        public static By SortDataTableButton = By.XPath("//*[@class='header']/*[@class='first-name']");
        public static By SecondTableFirstEntry = By.XPath("//tr[1]/*[@class='last-name']");
        public static By SecondTableLastNames = By.XPath("//tr/*[@class='last-name']");
        public static By SecondTableFirstNames = By.XPath("//tr/*[@class='first-name']");

        public static string SecondDataTableEntry = "//*[@id='table2']//td[text()='{0}']";
    }
}
