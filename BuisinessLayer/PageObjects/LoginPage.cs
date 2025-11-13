using CoreLayer.WebDriver.WebDriverWrapper;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BuisinessLayer.PageObjects
{
    public class LoginPage
    {
        private readonly WebDriverWrapper _driver;

        public LoginPage(WebDriverWrapper driver)
        {
            this._driver = driver;
        }

        private readonly By userNameLocator = By.CssSelector("input#user-name");

        private readonly By passwordLocator = By.CssSelector("input#password");

        private readonly By loginButtonLocator = By.CssSelector("input#login-button");

        private readonly By errorMessageLocator = By.CssSelector("h3[data-test=\"error\"]");


        public MainPage Login(string login, string password)
        {
            _driver.EnterText(userNameLocator, login);
            _driver.EnterText(passwordLocator, password);
            _driver.Click(loginButtonLocator);

            return new MainPage(_driver);
        }

        public void LoginWithoutUserNameAndPassword(string login, string password)
        {
            _driver.EnterText(userNameLocator, login);
            _driver.EnterText(passwordLocator, password);
            _driver.ClearInput(userNameLocator);
            _driver.ClearInput(passwordLocator);
            _driver.Click(loginButtonLocator);
        }

        public void LoginWithoutPassword(string login, string password)
        {
            _driver.EnterText(userNameLocator, login);
            _driver.EnterText(passwordLocator, password);
            _driver.ClearInput(passwordLocator);
            _driver.Click(loginButtonLocator);
        }

        public string GetError()
        {
            return _driver.GetErrorMessage(errorMessageLocator);
        }
    }
}
