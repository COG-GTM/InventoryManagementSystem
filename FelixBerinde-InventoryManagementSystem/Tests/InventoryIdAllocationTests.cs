using System.Linq;
using FelixBerinde_InventoryManagementSystem;
using FelixBerinde_InventoryManagementSystem.model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace InventoryManagementSystem.Tests
{
    [TestClass]
    public class InventoryIdAllocationTests
    {
        [ClassInitialize]
        public static void SeedInventory(TestContext context)
        {
            Inventory.fakeData();
        }

        [TestMethod]
        public void PartIdsKeepIncreasingAfterDeletingMiddleAndHighestIds()
        {
            int seedMax = Inventory.AllParts.Max(part => part.PartID);
            Inventory.deletePart(Inventory.lookupPart(seedMax));

            var first = new Inhouse();
            Inventory.addPart(first);
            Assert.AreEqual(seedMax + 1, first.PartID);

            Inventory.deletePart(Inventory.lookupPart(seedMax - 1));
            var second = new Outsourced();
            Inventory.addPart(second);
            Assert.AreEqual(first.PartID + 1, second.PartID);
            Assert.AreEqual(1, Inventory.AllParts.Count(part => part.PartID == second.PartID));

            Inventory.deletePart(second);
            var next = new Outsourced();
            Inventory.addPart(next);
            Assert.AreEqual(second.PartID + 1, next.PartID);
        }

        [TestMethod]
        public void ProductIdsKeepIncreasingAfterDeletingMiddleAndHighestIds()
        {
            int seedMax = Inventory.Products.Max(product => product.ProductID);
            Inventory.Products.Remove(Inventory.lookupProduct(seedMax));

            var first = new Product();
            Inventory.addProduct(first);
            Assert.AreEqual(seedMax + 1, first.ProductID);

            Inventory.Products.Remove(Inventory.lookupProduct(seedMax - 1));
            var second = new Product();
            Inventory.addProduct(second);
            Assert.AreEqual(first.ProductID + 1, second.ProductID);
            Assert.AreEqual(1, Inventory.Products.Count(product => product.ProductID == second.ProductID));

            Inventory.Products.Remove(second);
            var next = new Product();
            Inventory.addProduct(next);
            Assert.AreEqual(second.ProductID + 1, next.ProductID);
        }
    }
}
