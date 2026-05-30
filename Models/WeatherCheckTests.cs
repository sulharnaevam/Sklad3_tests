using NUnit.Framework;
using Sklad1.Models; 
using System;

namespace Sklad1.Tests.Models
{
    [TestFixture]
    public class WeatherCheckTests
    {
        [Test]
        public void Test_WeatherCheck_Model_Saves_Values()
        {
            // Arrange
            var check = new WeatherCheck();
            DateTime now = DateTime.Now;

            // Act
            check.Id = Guid.NewGuid();
            check.City = "Москва";
            check.DeliveryDate = now.AddDays(2);
            check.Temperature = -15.5; 
            check.Precipitation = 0.0;
            check.WindSpeed = 4.2;
            check.RiskLevel = "Warning";
            check.Recommendation = "Использовать надежную упаковку";
            check.CheckedAt = now;

            // Assert
            Assert.AreEqual("Москва", check.City);
            Assert.AreEqual(-15.5, check.Temperature);
            Assert.AreEqual(0.0, check.Precipitation);
            Assert.AreEqual(4.2, check.WindSpeed);
            Assert.AreEqual("Warning", check.RiskLevel);
            Assert.AreEqual("Использовать надежную упаковку", check.Recommendation);
            Assert.AreEqual(now, check.CheckedAt);
        }
    }
}