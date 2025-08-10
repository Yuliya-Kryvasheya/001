using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SeleniumWebDriver
{
    [TestFixture]
    public class EpamSearchTests
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void Setup()
        {
           driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void SearchPositionByCriteria_CSharp_AllLocations()
        {
            var programmingLanguage = "C#";
            var locationName = "All Locations";

            driver.Navigate().GoToUrl("https://www.epam.com/");

            // Step 2: Click “Careers” link
            driver.FindElement(By.CssSelector("a.top-navigation__item-link[href='/careers']")).Click();

            // Step 3: Enter keyword
            driver.FindElement(By.Id("new_form_job_search-keyword")).SendKeys(programmingLanguage);

            // Step 4: Select location
            driver.FindElement(By.Name(locationName)).Click();

            // Step 5: Select “Remote”
            driver.FindElement(By.XPath("//*[contains(@id,'remote')]")).Click();

            // Step 6: Click “Find” button
            driver.FindElement(By.XPath("//button[@type='submit']")).Click();

            // Step 7: Wait for job search results
            wait.Until(d => d.FindElements(By.ClassName("search-result__item")).Count > 0);

            // Step 8: Click latest “View and apply” button
            driver.FindElement(By.XPath("//ul[@class='search-result__list']//li[@class='search-result__item'][last()]")).Click();

            // Step 9: Validate that the language is on the page
            var validationXPath = $"//body//*[contains(text(),'{programmingLanguage}')]";
            var mentions = driver.FindElements(By.XPath(validationXPath));

            Assert.That(mentions.Count, Is.GreaterThan(0), $"'{programmingLanguage}' not found on the job page.");
            Console.WriteLine($"'{programmingLanguage}' found on job description page.");
        }

        [TestCase("Blockchain")]
        [TestCase("Cloud")]
        [TestCase("Automation")]
        public void GlobalSearchValidation(string searchTerm)
        {
            driver.Navigate().GoToUrl("https://www.epam.com/");

            // Step 2: Click on magnifier icon
            driver.FindElement(By.CssSelector("button.header-search__button")).Click();

            // Step 3: Wait and input search term
            wait.Until(d => d.FindElement(By.Name("q")));
            var searchInput = driver.FindElement(By.Name("q"));
            searchInput.Clear();
            searchInput.SendKeys(searchTerm);

            // Step 4: Click Find button
            driver.FindElement(By.ClassName("bth-dark-gradient")).Click();

            // Step 5: Wait for search results
            wait.Until(d => d.FindElements(By.XPath("//a[contains(@class,'search-results__title-link')]")).Count > 0);
            var results = driver.FindElements(By.XPath("//a[contains(@class,'search-results__title-link')]"));

            // Validate all result links contain the search term
            var invalidResults = results.Where(el => !el.Text.ToLower().Contains(searchTerm.ToLower())).ToList();

            Assert.That(invalidResults.Count, Is.EqualTo(0), $"Some results do not contain the keyword '{searchTerm}'.");

            Console.WriteLine($"All search results contain the keyword '{searchTerm}'.");
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}