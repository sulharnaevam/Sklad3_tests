using NUnit.Framework;
using Sklad1.Models;
using System;

namespace Sklad1.Tests.Models
{
    [TestFixture]
    public class SupplyAndItemsTests
    {
        [Test]
        public void Test_Supply_Properties_Are_Correct()
        {
            // Arrange
            var supplyId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var testDate = DateTime.UtcNow;

            // Act
            var supply = new Supply
            {
                Id = supplyId,
                UserId = userId,
                Supplier = "ИП Иванов Запчасти", // Согласно структуре базы данных
                Date = testDate,                 // Поле даты называется Date
                Source = "manual"
            };

            // Assert
            Assert.AreEqual(supplyId, supply.Id);
            Assert.AreEqual(userId, supply.UserId);
            Assert.AreEqual("ИП Иванов Запчасти", supply.Supplier);
            Assert.AreEqual(testDate, supply.Date);
            Assert.AreEqual("manual", supply.Source);
        }
    }
}