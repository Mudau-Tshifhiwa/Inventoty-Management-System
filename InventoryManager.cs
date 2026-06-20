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

    internal class InventoryManager
    {
        ArrayList List;
        public InventoryManager()
        {
            List = new ArrayList();
            ReadData();
        }
        public void AddOne(InventoryItem NewOne,IndexList list)
        {
            List.Add(NewOne);
            int itemNo = NewOne.getItemNo();
            Index NewIndex = new Index(itemNo, List.Count - 1);
            list.AddIndex(NewIndex);
        }
        public void BuildIndex(IndexList list)
        {
            for (int x = 0; x < List.Count; x++)
            {
                InventoryItem Current = (InventoryItem)List[x];
                int itemNo = Current.getItemNo();
                Index CurrentIndex = new Index(itemNo, x);
                list.AddIndex(CurrentIndex);
            }
            list.SortIndex();
        }
        public void Delete(int pos)
        {
            List.RemoveAt(pos);
        }
        public InventoryItem GetInventory(int pos)
        {
            pos--;
            if ((pos >= 0) && (pos < List.Count))
            {
                return (InventoryItem)List[pos];
            }
            return null;
        }
        public void DisplayAll()
        {
            for(int x = 0; x < List.Count; x++)
            {
                InventoryItem Current = (InventoryItem)List[x];
                Current.Display();
            }
        }
        private void ReadData()
        {
            string input;
            string[] Field;
            const char delim = ',';

            StreamReader sr = new StreamReader("InventoryData.txt");

            input = sr.ReadLine();

            while(input != null)
            {
                Field = input.Split(delim);

                int itemNo = int.Parse(Field[0]);
                string name = Field[1];
                int qty = int.Parse(Field[2]);
                double unitPrice = double.Parse(Field[3]);

                InventoryItem Current = new InventoryItem(itemNo, name, qty, unitPrice);
                List.Add(Current);
                input = sr.ReadLine();
            }
            sr.ReadLine();
        }

        public void DisplayItemWithHighestPrice()
        {
            double MaxPrice = 0;
            int Pos = 0;

            for(int x = 0; x < List.Count; x++)
            {
                InventoryItem Current = (InventoryItem)List[x];

                if(Current.getUnitPrice() >= MaxPrice)
                {
                  MaxPrice = Current.getUnitPrice();
                  Pos = x;
                                       
                }
            }
            InventoryItem Max = (InventoryItem)List[Pos];
            Max.Display();
        }
    }
}
