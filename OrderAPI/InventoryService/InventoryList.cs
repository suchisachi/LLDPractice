using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryService
{
    public class InventoryList
    {
        public InventoryList()
        {
            ProductList = new Dictionary<string, int> ();
            ProductList.Add("Bag", 10);
            ProductList.Add("Car", 20);
            ProductList.Add("Watch", 15);
            ProductList.Add("Laptop", 40);

            PriceList = new Dictionary<string, int> ();
            PriceList.Add("Bag", 1000);
            PriceList.Add("Car", 200000);
            PriceList.Add("Watch", 1500);
            PriceList.Add("Laptop", 40000);
        }
        public Dictionary<string,int> ProductList { get; set; }
        public Dictionary<string, int> PriceList { get; set; }
    }
}
