using OpenQA.Selenium;
using OpenQA.Selenium.Edge;

namespace CoreLayer.WebDriver
{
    public class Factory
    {
        public static IWebDriver CreateWebDriver()
        {
            return new EdgeDriver();
        }
    }
}
