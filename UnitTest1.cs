using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

using System.ComponentModel.DataAnnotations;

namespace pract5
{

    public class TestSELENIUM
    {
        [Fact]
        public void TestTitle1()
        {
            IWebDriver driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://test.webmx.ru/");
            Assert.Equal(driver.Title, "Сервис заметок");
            driver.Close();
        }

        [Fact]
        public void TestLoginToRegister()
        {
            IWebDriver driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://test.webmx.ru/");

            var webElement = driver.FindElement(By.XPath("//*[@id=\"registerTab\"]"));
            webElement.Click();

            driver.FindElement(By.XPath("//*[@id=\"authSubmit\"]"));


            Assert.Equal(webElement.Text, "Регистрация");
            driver.Close();
        }


        [Fact]
        public void TestReg()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "yuhgybubouknnbkhbhgb";
            string pass = "iunnnuobuhb";
            string expected = "Регистрация успешна. Теперь выполните вход.";
            string xpath = "//*[@id=\"message\"]/span";

            driver.Url = url;

            driver.FindElement(By.Id("registerTab")).Click();
            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement result = driver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal(expected, result.Text);

            driver.Close();
        }

        [Fact]
        public void TestRegSushestvuishiiLogin()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string pass = "000000fdhdf";
            string expected = "Пользователь с таким логином уже существует.";
            string xpath = "//*[@id=\"message\"]/span";

            driver.Url = url;

            driver.FindElement(By.Id("registerTab")).Click();
            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement result = driver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal(expected, result.Text);

            driver.Close();
        }

        [Fact]
        public void TestLogin()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string pass = "000000";
            string expected = $"Здравствуйте, {login}!";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement result = driver.FindElement(By.Id("welcomeText"));
            Thread.Sleep(1000);

            Assert.Equal(expected, result.Text);

            driver.Close();
        }

        [Fact]
        public void TestLoginEmpty1Pole()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string pass = "000000";
            string expected = "Заполните это поле.";

            driver.Url = url;

            IWebElement passInput = driver.FindElement(By.Id("authPassword"));
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            string message = loginInput.GetAttribute("validationMessage");

            Thread.Sleep(1000);

            Assert.Equal(expected, message);

            driver.Close();
        }

        [Fact]
        public void TestLoginEmpty2Pole()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string expected = "Заполните это поле.";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys(login);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement passInput = driver.FindElement(By.Id("authPassword"));
            string message = passInput.GetAttribute("validationMessage");

            Thread.Sleep(1000);

            Assert.Equal(expected, message);

            driver.Close();
        }

        [Fact]
        public void TestLogin3Simbol1Pole()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "00";
            string expected = $"Минимально допустимое количество символов: 3. Длина текста сейчас: {login.Length}.";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys(login);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            string message = loginInput.GetAttribute("validationMessage");

            Thread.Sleep(1000);

            Assert.Equal(expected, message);

            driver.Close();
        }

        [Fact]
        public void TestLogin6Simbol2Pole()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string pass = "000";
            string expected = $"Минимально допустимое количество символов: 6. Длина текста сейчас: {pass.Length}.";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            string message = passInput.GetAttribute("validationMessage");

            Thread.Sleep(1000);

            Assert.Equal(expected, message);

            driver.Close();
        }

        [Fact]
        public void TestLoginNekorrectDannie1Pole()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "uybnyuibbybhuobuyybhn";
            string pass = "000000";
            string expected = "Неверный логин или пароль.";
            string xpath = "//*[@id=\"message\"]/span";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement result = driver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal(expected, result.Text);

            driver.Close();
        }

        [Fact]
        public void TestLoginNekorrectDannie2Pole()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string pass = "uyhbubyibknhjbyuhj";
            string expected = "Неверный логин или пароль.";
            string xpath = "//*[@id=\"message\"]/span";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement result = driver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal(expected, result.Text);

            driver.Close();
        }

        [Fact]
        public void TestExitProfile()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string pass = "000000";
            string expected = "Вы вышли из системы.";
            string xpath = "//*[@id=\"message\"]/span";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            driver.FindElement(By.Id("logoutBtn")).Click();
            Thread.Sleep(1000);

            IWebElement result = driver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal(expected, result.Text);

            driver.Close();
        }

        [Fact]
        public void TestCreateNote()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string pass = "000000";
            string title = "loxxxxxx";
            string content = "ti lox";
            string expected = "Заметка создана.";
            string xpath = "//*[@id=\"message\"]/span";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement titleInput = driver.FindElement(By.Id("noteTitle"));
            IWebElement descInput = driver.FindElement(By.Id("noteContent"));

            titleInput.SendKeys(title);
            descInput.SendKeys(content);

            driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(1000);

            IWebElement result = driver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal(expected, result.Text);

            driver.Close();
        }

        [Fact]
        public void TestCreateNoteNoTitle()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string pass = "000000";
            string content = "loxxxx";
            string expected = "Заполните это поле.";
            string xpath = "//*[@id=\"message\"]/span";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement titleInput = driver.FindElement(By.Id("noteTitle"));
            IWebElement descInput = driver.FindElement(By.Id("noteContent"));

            descInput.SendKeys(content);

            driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(1000);

            string message = titleInput.GetAttribute("validationMessage");

            Thread.Sleep(1000);

            Assert.Equal(expected, message);

            driver.Close();
        }


        [Fact]
        public void TestDeleteNote()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string pass = "000000";
            string title = "loxxxxxxxx";
            string content = "loshara";
            string expected = "Заметка удалена.";
            string xpath = "//*[@id=\"message\"]/span";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement titleInput = driver.FindElement(By.Id("noteTitle"));
            IWebElement descInput = driver.FindElement(By.Id("noteContent"));

            titleInput.SendKeys(title);
            descInput.SendKeys(content);

            driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(1000);

            driver.FindElement(By.Id("deleteBtn")).Click();
            Thread.Sleep(1000);

            driver.SwitchTo().Alert().Accept();
            Thread.Sleep(1000);

            IWebElement result = driver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal(expected, result.Text);

            driver.Close();
        }

        [Fact]
        public void TestEditNote()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string pass = "000000";
            string title = "loxxxx";
            string content = "tilox";
            string updatedTitle = "ya ne lox";
            string expected = "Заметка обновлена.";
            string xpath = "//*[@id=\"message\"]/span";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement titleInput = driver.FindElement(By.Id("noteTitle"));
            IWebElement descInput = driver.FindElement(By.Id("noteContent"));

            titleInput.SendKeys(title);
            descInput.SendKeys(content);

            driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(1000);

            titleInput.SendKeys(updatedTitle);
            Thread.Sleep(1000);

            driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(1000);

            IWebElement result = driver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal(expected, result.Text);

            driver.Close();
        }

        [Fact]
        public void TestShareNote()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string pass = "000000";
            string title = "ti lox";
            string content = "lox";
            string shareUser = "111";
            string expected = "Доступ успешно выдан.";
            string xpath = "//*[@id=\"message\"]/span";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement titleInput = driver.FindElement(By.Id("noteTitle"));
            IWebElement descInput = driver.FindElement(By.Id("noteContent"));

            titleInput.SendKeys(title);
            descInput.SendKeys(content);

            driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(1000);

            IWebElement shareInput = driver.FindElement(By.Id("shareUsername"));
            shareInput.SendKeys(shareUser);

            Thread.Sleep(1000);

            driver.FindElement(By.Id("shareBtn")).Click();
            Thread.Sleep(1000);

            IWebElement result = driver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal(expected, result.Text);

            driver.Close();
        }

        [Fact]
        public void TestShareNoUsernameNote()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string pass = "000000";
            string title = "ti lox";
            string content = "lox";
            string expected = "Укажите логин пользователя для совместного доступа.";
            string xpath = "//*[@id=\"message\"]/span";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement titleInput = driver.FindElement(By.Id("noteTitle"));
            IWebElement descInput = driver.FindElement(By.Id("noteContent"));

            titleInput.SendKeys(title);
            descInput.SendKeys(content);

            driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(1000);

            driver.FindElement(By.Id("shareBtn")).Click();
            Thread.Sleep(1000);

            IWebElement result = driver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal(expected, result.Text);

            driver.Close();
        }

        [Fact]
        public void TestShareNeverniiUsernameNote()
        {
            IWebDriver driver = new ChromeDriver();
            string url = "https://test.webmx.ru/";
            string login = "000";
            string pass = "000000";
            string title = "ti lox";
            string content = "lox";
            string shareUser = "@uyvyuiybhkyyugbyubiyybuhb";
            string expected = "Пользователь не найден.";
            string xpath = "//*[@id=\"message\"]/span";

            driver.Url = url;

            IWebElement loginInput = driver.FindElement(By.Id("authUsername"));
            IWebElement passInput = driver.FindElement(By.Id("authPassword"));

            loginInput.SendKeys(login);
            passInput.SendKeys(pass);

            driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(1000);

            IWebElement titleInput = driver.FindElement(By.Id("noteTitle"));
            IWebElement descInput = driver.FindElement(By.Id("noteContent"));

            titleInput.SendKeys(title);
            descInput.SendKeys(content);

            driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(1000);

            IWebElement shareInput = driver.FindElement(By.Id("shareUsername"));
            shareInput.SendKeys(shareUser);
            Thread.Sleep(1000);

            driver.FindElement(By.Id("shareBtn")).Click();
            Thread.Sleep(1000);

            IWebElement result = driver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);

            Assert.Equal(expected, result.Text);

            driver.Close();
        }
    }
}
