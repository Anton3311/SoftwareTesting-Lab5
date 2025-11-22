using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using System.Collections.ObjectModel;

namespace Lab5
{
    public class Tests
    {
        private static string BASE_URL = "https://the-internet.herokuapp.com/";
        private ChromeDriver _driver;

        [SetUp]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
        }

        [TearDown]
        public void TearDown()
        {
            _driver.Dispose();
        }

        [Test]
        public void TestCheckBoxes()
        {
            _driver.Navigate().GoToUrl(BASE_URL + "checkboxes");

            IReadOnlyCollection<IWebElement> checkboxes = _driver.FindElements(By.TagName("input"));

            Assert.That(checkboxes.Count, Is.EqualTo(2));

            IWebElement checkbox0 = checkboxes.ElementAt(0);
            IWebElement checkbox1 = checkboxes.ElementAt(1);

            Assert.That(checkbox0.Selected, Is.False);
            Assert.That(checkbox1.Selected, Is.True);

            checkbox0.Click();
            checkbox1.Click();

            Assert.That(checkbox1.Selected, Is.False);
            Assert.That(checkbox0.Selected, Is.True);
        }

        [Test]
        public void TestAddRemoveElements()
        {
            _driver.Navigate().GoToUrl(BASE_URL + "add_remove_elements/");

            IWebElement exampleDiv = _driver.FindElement(By.ClassName("example"));

            IWebElement addElementButton = exampleDiv.FindElement(By.TagName("button"));
            IWebElement elementsContainer = exampleDiv.FindElement(By.Id("elements"));

            string elementClassName = "added-manually";

            // Test Add Element
            Assert.That(elementsContainer.FindElements(By.ClassName(elementClassName)).Count, Is.EqualTo(0));

            addElementButton.Click();

            Assert.That(elementsContainer.FindElements(By.ClassName(elementClassName)).Count, Is.EqualTo(1));

            addElementButton.Click();

            Assert.That(elementsContainer.FindElements(By.ClassName(elementClassName)).Count, Is.EqualTo(2));

            // Test Delete

            {
                IWebElement addedElement = elementsContainer.FindElements(By.ClassName(elementClassName)).First();
                addedElement.Click();

                Assert.That(elementsContainer.FindElements(By.ClassName(elementClassName)).Count, Is.EqualTo(1));
            }

            {
                IWebElement addedElement = elementsContainer.FindElements(By.ClassName(elementClassName)).First();
                addedElement.Click();

                Assert.That(elementsContainer.FindElements(By.ClassName(elementClassName)).Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void TestDropdown()
        {
            _driver.Navigate().GoToUrl(BASE_URL + "dropdown");

            IWebElement dropdown = _driver.FindElement(By.Id("dropdown"));
            IReadOnlyCollection<IWebElement> options = dropdown.FindElements(By.TagName("option"));

            Assert.That(options.Count, Is.EqualTo(3));

            IWebElement placeholderOption = options.ElementAt(0);
            IWebElement option1 = options.ElementAt(1);
            IWebElement option2 = options.ElementAt(2);

            Assert.That(placeholderOption.GetDomAttribute("disabled"), Is.EqualTo("true"));
            Assert.That(placeholderOption.Selected, Is.True);

            dropdown.Click();
            option1.Click();

            Assert.That(placeholderOption.Selected, Is.False);
            Assert.That(option1.Selected, Is.True);

            dropdown.Click();
            option2.Click();

            Assert.That(option1.Selected, Is.False);
            Assert.That(option2.Selected, Is.True);
        }

        [Test]
        public void TestInputs()
        {
            _driver.Navigate().GoToUrl(BASE_URL + "inputs");

            IWebElement numberInput = _driver.FindElement(By.TagName("input"));

            Assert.That(numberInput.GetAttribute("type"), Is.EqualTo("number"));

            numberInput.SendKeys("123");

            Assert.That(numberInput.GetAttribute("value"), Is.EqualTo("123"));

            numberInput.Clear();
            numberInput.SendKeys("444abc");

            Assert.That(numberInput.GetAttribute("value"), Is.EqualTo("444"));
        }

        private void TestStatusCodePageLink(string baseUrl, string statusCode, int linkIndex)
        {
            IWebElement anchor = _driver.FindElement(By.Id("content"))
                .FindElement(By.TagName("ul"))
                .FindElements(By.TagName("a"))
                .ElementAt(linkIndex);

            anchor.Click();

            Assert.That(_driver.Url, Is.EqualTo(baseUrl + "/" + statusCode));

            IWebElement backLink = _driver.FindElement(By.Id("content")).FindElement(By.LinkText("here"));
            backLink.Click();

            Assert.That(_driver.Url, Is.EqualTo(baseUrl));
        }

        [Test]
        public void TestStatusCodes()
        {
            string url = BASE_URL + "status_codes";

            _driver.Navigate().GoToUrl(url);

            TestStatusCodePageLink(url, "200", 0);
            TestStatusCodePageLink(url, "301", 1);
            TestStatusCodePageLink(url, "404", 2);
            TestStatusCodePageLink(url, "500", 3);
        }

        [Test]
        public void TestNestedFrames()
        {
            _driver.Navigate().GoToUrl(BASE_URL + "nested_frames");

            ReadOnlyCollection<IWebElement> frames = _driver.FindElements(By.TagName("frame"));

            Assert.That(frames.Count, Is.EqualTo(2));

            IWebElement frame0 = frames.ElementAt(0);
            IWebElement frame1 = frames.ElementAt(1);

            Assert.That(frame0.GetAttribute("src"), Is.EqualTo(BASE_URL + "frame_top"));
            Assert.That(frame1.GetAttribute("src"), Is.EqualTo(BASE_URL + "frame_bottom"));

            Assert.That(frame0.Displayed);
            Assert.That(frame1.Displayed);
        }

        private void FillAuthenticationForm(string username, string password)
        {
            IWebElement usernameField = _driver.FindElement(By.Id("username"));
            IWebElement passwordField = _driver.FindElement(By.Id("password"));
            IWebElement loginButton = _driver.FindElement(By.TagName("button"));

            usernameField.SendKeys(username);
            passwordField.SendKeys(password);

            loginButton.Click();
        }

        private (string username, string password) ExtractUsernameAndPasswordFromAuthenticationForm()
        {
            var usernameAndPassword = _driver.FindElement(By.ClassName("subheader")).FindElements(By.TagName("em"));
            Assert.That(usernameAndPassword.Count, Is.EqualTo(2));

            string username = usernameAndPassword.ElementAt(0).Text;
            string password = usernameAndPassword.ElementAt(1).Text;

            return (username, password);
        }

        [Test]
        public void TestFormAuthentication()
        {
            _driver.Navigate().GoToUrl(BASE_URL + "login");

            {
                (string username, string password) = ExtractUsernameAndPasswordFromAuthenticationForm();

                FillAuthenticationForm(username, password);

                Assert.That(_driver.Url, Is.EqualTo(BASE_URL + "secure"));

                IWebElement logoutButton = _driver.FindElement(By.ClassName("button"));
                logoutButton.Click();

                Assert.That(_driver.Url, Is.EqualTo(BASE_URL + "login"));
            }

            _driver.Navigate().Refresh();

            {
                (string username, string password) = ExtractUsernameAndPasswordFromAuthenticationForm();

                FillAuthenticationForm("sdf", "sdf");
                Assert.That(_driver.Url, Is.EqualTo(BASE_URL + "login"));

                FillAuthenticationForm(username, "sdf");
                Assert.That(_driver.Url, Is.EqualTo(BASE_URL + "login"));
            }
        }

        [Test]
        public void TestDynamicContent()
        {
            _driver.Navigate().GoToUrl(BASE_URL + "dynamic_content");

            IReadOnlyCollection<IWebElement> images = _driver.FindElement(By.Id("content")).FindElements(By.TagName("img"));

            Assert.That(images.Count, Is.EqualTo(3));

            string? image0Source = images.ElementAt(0).GetAttribute("src");
            string? image1Source = images.ElementAt(1).GetAttribute("src");
            string? image2Source = images.ElementAt(2).GetAttribute("src");

            Assert.That(image0Source, Is.Not.Null);
            Assert.That(image1Source, Is.Not.Null);
            Assert.That(image2Source, Is.Not.Null);

            Assert.That(image0Source.StartsWith(BASE_URL + "img/avatars/Original-Facebook-Geek-Profile-Avatar-"), Is.True);
            Assert.That(image1Source.StartsWith(BASE_URL + "img/avatars/Original-Facebook-Geek-Profile-Avatar-"), Is.True);
            Assert.That(image2Source.StartsWith(BASE_URL + "img/avatars/Original-Facebook-Geek-Profile-Avatar-"), Is.True);

            Assert.That(image0Source.EndsWith(".jpg"), Is.True);
            Assert.That(image1Source.EndsWith(".jpg"), Is.True);
            Assert.That(image2Source.EndsWith(".jpg"), Is.True);
        }

        [Test]
        public void TestHover()
        {
            _driver.Navigate().GoToUrl(BASE_URL + "hovers");

            IReadOnlyCollection<IWebElement> figures = _driver.FindElements(By.ClassName("figure"));

            Assert.That(figures.Count, Is.EqualTo(3));

            IWebElement figure0 = figures.ElementAt(0);
            Assert.That(figure0.FindElement(By.ClassName("figcaption")).GetCssValue("display"), Is.EqualTo("none"));

            Actions actions = new Actions(_driver);
            actions.MoveToElement(figure0).Perform();

            Assert.That(figure0.FindElement(By.ClassName("figcaption")).GetCssValue("display"), Is.EqualTo("block"));
        }
    }
}
