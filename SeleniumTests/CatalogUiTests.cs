using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace SeleniumTests
{
    public class CatalogUiTests : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        // Adaptez le port selon celui de votre API lors de son lancement
        private const string AppBaseUrl = "https://localhost:44324";

        public CatalogUiTests()
        {
            var options = new ChromeOptions();
            // Ignorer les avertissements de certificats SSL auto-signés
            options.AddArgument("--ignore-certificate-errors");
            options.AddArgument("--lang=en-US");

            _driver = new ChromeDriver(options);
            _driver.Manage().Window.Maximize();

            // Timeout maximal de 10 secondes pour les attentes explicites
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        [Fact]
        public void Title_ShouldBe_DisplayedCorrectly()
        {
            // Act : Navigation vers la racine de l'application
            _driver.Navigate().GoToUrl(AppBaseUrl);

            // Assert : Attente explicite que le titre soit chargé et visible
            var titleElement = _wait.Until(d =>
            {
                var el = d.FindElement(By.Id("page-title"));
                return el.Displayed ? el : null;
            });

            Assert.NotNull(titleElement);
            Assert.Equal("Catalogue des Produits", titleElement.Text);
        }

        [Fact]
        public void AddProduct_ValidInputs_DisplaysProductInTableAndShowsAlert()
        {
            // Arrange
            _driver.Navigate().GoToUrl(AppBaseUrl);
            string uniqueProductName = "Casque Audio " + Guid.NewGuid().ToString().Substring(0, 5);

            // Act : Localisation des champs du formulaire et saisie
            var nameInput = _wait.Until(d =>
            {
                var el = d.FindElement(By.Id("productName"));
                return el.Displayed ? el : null;
            });
            var priceInput = _driver.FindElement(By.Id("productPrice"));
            var submitBtn = _driver.FindElement(By.Id("btn-submit"));

            nameInput.Clear();
            nameInput.SendKeys(uniqueProductName);

            priceInput.Clear();
            priceInput.SendKeys("159.900");

            submitBtn.Click();

            // Assert 1 : Attente que la boîte d'alerte devienne visible
            var alertBox = _wait.Until(d =>
            {
                var el = d.FindElement(By.Id("message-alert"));
                return el.Displayed ? el : null;
            });

            Assert.NotNull(alertBox);
            Assert.Contains("Produit ajouté avec succès", alertBox.Text);

            // Assert 2 : Attente et vérification que le produit apparaît bien
            // dans le tableau HTML
            var createdRow = _wait.Until(d =>
            {
                var el = d.FindElement(By.XPath($"//tbody[@id='products-body']//td[normalize-space(.)='{uniqueProductName}']"));
                return el.Displayed ? el : null;
            });

            Assert.NotNull(createdRow);
        }

        public void Dispose()
        {
            // Ferme toutes les fenêtres de Chrome et arrête le processus
            // ChromeDriver
            _driver.Quit();
        }
    }
}