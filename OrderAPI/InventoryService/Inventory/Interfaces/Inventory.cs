using OrderAPI.Inventory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryService.Inventory.Interfaces
{
    internal class Inventory : IInventoryService
    {
        InventoryList list = new InventoryList();

        public async Task<bool> IsAvailable(string ProductName, int quantity)
        {
            int availableQuantity = list.ProductList[ProductName];
            return availableQuantity >= quantity;
        }

        public async Task ReleaseProduct(string ProductName, int quantity)
        {
            int availableQuantity = list.ProductList[ProductName];
            availableQuantity += quantity;
            list.ProductList[ProductName] = availableQuantity;
        }

        public async Task ReserveProduct(string ProductName, int quantity)
        {
            int availableQuantity = list.ProductList[ProductName];
            availableQuantity -= quantity;
            list.ProductList[ProductName] = availableQuantity;   
        }
    }
}
