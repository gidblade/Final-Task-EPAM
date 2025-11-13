using BuisinessLayer.PageObjects;

namespace Final_Task.Tests
{
    [TestClass]
    public class UC_1
    {
        public required WebDriverWrapper driver;
        public required LoginPage loginPage;

        [TestInitialize]
        public void Setup()
        {
            driver = new WebDriverWrapper();
            driver.StartBrowser();
            driver.NavigateTo("https://www.saucedemo.com/");

            loginPage = new LoginPage(driver);
        }

        [TestCleanup]
        public void Cleanup()
        {
            driver.Close();
        }


        [DataTestMethod]
        [DataRow("error_user", "password")]
        [DataRow("problem_user", "Cridentials")]
        public void UC_1_LoginWithoutUserName(string login, string password)
        {
            string message = "Epic sadface: Username is required";

            loginPage.LoginWithoutUserNameAndPassword(login, password);

            loginPage.GetError().Should().Contain(message);
        }

        [DataTestMethod]
        [DataRow("locked_out_user", "password")]
        [DataRow("performance_glitch_user", "Cridentials")]
        public void UC_2_LoginWithoutPassword(string login, string password)
        {
            string message = "Epic sadface: Password is required";

            loginPage.LoginWithoutPassword(login, password);

            loginPage.GetError().Should().Contain(message);
        }

        [DataTestMethod]
        [DataRow("standart_user", "secret_sauce")]
        [DataRow("visual_user", "secret_sauce")]
        public void UC_3_LoginWithUserNameAndPassword(string login, string password)
        {
            string title = "Swag Labs";

            var actualTitle = loginPage.Login(login, password).GetMainPageTitle();

            actualTitle.Should().Be(title);
        }
    }
}