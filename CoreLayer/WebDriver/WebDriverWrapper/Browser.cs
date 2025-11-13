using OpenQA.Selenium;

namespace CoreLayer.WebDriver.WebDriverWrapper
{
    public partial class WebDriverWrapper
    {
        private readonly IWebDriver _driver;

        private readonly TimeSpan _timeout;

        private const int waitTimeInSeconds = 10;

        public WebDriverWrapper()
        {
            this._driver = Factory.CreateWebDriver();
            this._timeout = TimeSpan.FromSeconds(waitTimeInSeconds);
        }

        public void StartBrowser(int implicitWait = 10)
        {
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(implicitWait);
        }

        public void Close()
        {
            _driver.Quit();
            _driver.Dispose();
        }

        public void NavigateTo(string url)
        {
            _driver.Navigate().GoToUrl(url);
        }

        public string GetTitle()
        {
            return _driver.Title;
        }
    }
}
