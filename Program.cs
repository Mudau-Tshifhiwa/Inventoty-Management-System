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
    internal class Program
    {
        static void Main(string[] args)
        {
            InventoryManager inventory =  new InventoryManager();
            IndexList nrIndexList = new IndexList();

            inventory.BuildIndex(nrIndexList);

            DisplayOptions();
            int choice = int.Parse(ReadLine());
            ProcessOptions(inventory,nrIndexList, choice);

            while (choice != 9)
            {
                DisplayOptions();
                choice = int.Parse(ReadLine());
                ProcessOptions(inventory, nrIndexList, choice);
            }
            ReadLine();
        }
        static void DisplayOptions()
        {
            WriteLine("Choose one of the following options: ");
            WriteLine("1. Add a new inventory item");
            WriteLine("2. Delete an inventory item");
            WriteLine("3. Update inventory item quantity");
            WriteLine("4. Calculate inventory value");
            WriteLine("5. Display all inventory items");
            WriteLine("6. Display All index objects");
            WriteLine("7. Display specific item details.");
            WriteLine("8. Display Item with highest unit price.");
            WriteLine("9. Quit");
            Write("Choice: ");
        }
        static void ProcessOptions(InventoryManager inventory , IndexList nrIndexList,int choice)
        {
            switch (choice)
            {
                case 1:
                    WriteLine();
                    Add(inventory, nrIndexList);
                    WriteLine();
                    break;
                case 2:
                    WriteLine();
                    Delete(inventory, nrIndexList);
                    WriteLine();
                    break;
                case 3:
                    WriteLine();
                    UpdateQty(inventory, nrIndexList);
                    WriteLine();
                    break;
                case 4:
                    WriteLine();
                    CalculateInventory(inventory, nrIndexList);
                    WriteLine();
                    break;
                case 5:
                    WriteLine();
                    DisplayAll(inventory);
                    WriteLine();
                    break;
                case 6:
                    WriteLine();
                    DisplayIndex(inventory, nrIndexList);
                    
                    WriteLine();
                    break;
                case 7:
                    WriteLine();
                    DisplaySpecificItem(inventory, nrIndexList);
                    WriteLine();
                    break;
                case 8:
                    WriteLine();
                    HighestUnitPrice(inventory);
                    WriteLine();
                    break;
                case 9:
                    WriteLine();
                    WriteLine("Goodbye...,");
                    WriteLine();
                    ReadLine();
                    break;
                default:
                    WriteLine();
                    WriteLine("Error....");
                    WriteLine();
                    break;

            }
        }
        static void HighestUnitPrice(InventoryManager inventory)
        {
            inventory.DisplayItemWithHighestPrice();
        }
        static void Add(InventoryManager inventory, IndexList nrIndexList)
        {
            Write("Enter the item number:");
            int itemNo = int.Parse(ReadLine());
            Write("Enter the name of the item:");
            string name = ReadLine();
            Write("Enter the quantity in stock of the item:");
            int qty = int.Parse(ReadLine());
            Write("Enter the unit price of the item:");
            double unitPrice = double.Parse(ReadLine());
            InventoryItem NewOne = new InventoryItem(itemNo, name, qty, unitPrice);
            inventory.AddOne(NewOne, nrIndexList);
            WriteLine("The item has been added in the list.");
            WriteLine();

        }
        static void Delete(InventoryManager inventory,IndexList nrIndexList)
        {
            Write("Enter the item number you want to delete:");
            int itemNo = int.Parse(ReadLine());
            int indexPos = nrIndexList.FindIndex(itemNo);

            if(indexPos == -1)
            {
                WriteLine("The item number was not found, try to search for another item.");
            }
            else
            {
                Index Current = nrIndexList.GetIndex(indexPos);
                int itemPos = Current.getPosition();
                WriteLine("Index position is on number {0}  ", itemPos);

                nrIndexList.delete(indexPos-1);
                inventory.Delete(itemPos);
               
                 
                WriteLine();
                WriteLine("The item was deleted.");
            }
        }
        static void DisplaySpecificItem(InventoryManager inventory,IndexList nrIndexList)
        {
            Write("Enter the item number you want to seee its details:");
            int itemNo = int.Parse(ReadLine());
            int indexPos = nrIndexList.FindIndex(itemNo);

            if (indexPos == 0)
            {
                WriteLine("The item number was not found, try to search for another one");
                itemNo = int.Parse(ReadLine());
                
            }
            else
            {
                Index Current = nrIndexList.GetIndex(indexPos);
                int itemPos = Current.getPosition();
                InventoryItem CurrentOne = inventory.GetInventory(itemPos + 1);

                WriteLine("Details:");
                CurrentOne.Display();
            }
        }
        static void UpdateQty(InventoryManager inventory, IndexList nrIndexList)
        {
            Write("Enter the item number you want to update its quantity:");
            int itemNo = int.Parse(ReadLine());
            int indexPos = nrIndexList.FindIndex(itemNo);

            if (indexPos == 0)
            {
                WriteLine("The item number was not found");
            }
            else
            {
                Write("Enter the new number of quantity:");
                int qty = int.Parse(ReadLine());

                Index Current = nrIndexList.GetIndex(indexPos);
                int itemPos = Current.getPosition();

                InventoryItem CurrentOne = inventory.GetInventory(itemPos+1);
                CurrentOne.setQty(qty);
                WriteLine();

                WriteLine("New quantity was updated");

            }
                     
        }
        static void CalculateInventory(InventoryManager inventory, IndexList nrIndexList)
        {
            Write("Enter the item number you want to calculate its inventory:");
            int itemNo = int.Parse(ReadLine());
            int indexPos = nrIndexList.FindIndex(itemNo);

            try
            {

                if (indexPos == 0)
                {
                    WriteLine("The itemnumber was not found.");
                }
                else
                {
                    Index Current = nrIndexList.GetIndex(indexPos);
                    int itemPos = Current.getPosition();

                    InventoryItem CurrentOne = inventory.GetInventory(itemPos + 1);

                    double UnitPrice = CurrentOne.getUnitPrice() * CurrentOne.getQTY();

                    WriteLine("The unit price for this item is: {0:C}", UnitPrice);
                }
            }
            catch (System.FormatException)   
            {
                WriteLine("Invalid option!!!");
            }

        }
        static void DisplayAll(InventoryManager inventory)
        {
            inventory.DisplayAll();
        }
        static void DisplayIndex(InventoryManager inventory,IndexList nrIndexList)
        {
            nrIndexList.DisplayIndex();
        }
        
    }
}
