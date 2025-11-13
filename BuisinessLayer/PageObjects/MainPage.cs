using CoreLayer.WebDriver.WebDriverWrapper;
using OpenQA.Selenium;

namespace BuisinessLayer.PageObjects
{
    public class MainPage
    {
        private WebDriverWrapper _driver;

        public MainPage(WebDriverWrapper driver)
        {
            this._driver = driver;
        }

        public string GetMainPageTitle()
        {
            return _driver.GetTitle();
        }
    }
}
