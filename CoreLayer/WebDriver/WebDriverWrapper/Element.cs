using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;

namespace CoreLayer.WebDriver.WebDriverWrapper
{
    public partial class WebDriverWrapper
    {
        public void Click(By by)
        {
            WaitForElement(_driver, by, _timeout).Click();
        }

        public void EnterText(By by, string text)
        {
            var element = WaitForElement(_driver, by, _timeout);
            element.Clear();
            element.SendKeys(text);
        }

        public IWebElement FindElement(By by)
        {
            var element = WaitForElement(_driver, by, _timeout);
            return element.FindElement(by);
        }

        public void ClearInput(By by)
        {
            var element = _driver.FindElement(by);

            element.Click();

            new Actions(_driver)
                .KeyDown(Keys.Control)
                .SendKeys("a")
                .KeyUp(Keys.Control)
                .SendKeys(Keys.Backspace)
                .Perform();
        }

        public string GetErrorMessage(By by)
        {
            string message = WaitForElement(_driver, by, _timeout).Text;

            return message;
        }

        public IWebElement WaitForElement(IWebDriver driver, By by, TimeSpan timeout)
        {
            var wait = new WebDriverWait(driver, timeout);

            return wait.Until(drv =>
            {
                try
                {
                    var element = drv.FindElement(by);
                    if (element != null && element.Displayed)
                    {
                        return element;
                    }
                }
                catch (NoSuchElementException)
                {
                    Console.WriteLine("WaitForElementToBePresent method: 'NoSuchElementException' is found.");
                }

                return null;
            });
        }
    }
}
