using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
using System.IO;
using System.Collections;

namespace Question_2_2023
{
    internal class InventoryItem
    {
        int itemNo;
        string name;
        int qty;
        double unitPrice;

        public InventoryItem(int itemNo, string name, int qty, double unitPrice)
        {
            this.itemNo = itemNo;
            this.name = name;
            this.qty = qty;
            this.unitPrice = unitPrice;
        }
        public int getItemNo()
        {
            return itemNo;
        }
        public string getName()
        {
            return name;
        }
        public int getQTY()
        {
            return qty;
        }
        public double getUnitPrice()
        {
            return unitPrice;
        }

        public void setQty(int qty)
        {
            this.qty = qty;
        }
        public void Display()
        {
            WriteLine("Item number: {0}, name of Item: {1} , Quantity:{2} , unit price:{3:C} ", itemNo, name, qty, unitPrice);
        }
    }
}
