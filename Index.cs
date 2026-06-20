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
    internal class Index
    {
        int itemNo;
        int position;
        public Index(int itemNo, int position)
        {
            this.itemNo = itemNo;
            this.position = position;
        }
        public int getItemNo()
        {
            return itemNo;
        }
        public int getPosition()
        {
            return position;
        }
        public void DisplayIndex()
        {
            WriteLine("Item number: {0} ,Position: {1}",itemNo,position);
        }
    }
}
