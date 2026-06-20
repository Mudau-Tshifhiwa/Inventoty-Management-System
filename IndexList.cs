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
    internal class IndexList
    {
        ArrayList List;
        int sortedState;
        public IndexList()
        {
            List = new ArrayList();
            sortedState = 0;
        }
        public void AddIndex(Index NewOne)
        {
            if (sortedState == 1)
            {
                int Last = List.Count - 1;
                InsertSorted(NewOne, Last);
            }
            else
            {
                List.Add(NewOne);
                sortedState = 0;
            }
        }
        private void InsertSorted(Index NewOne , int Last)
        {
            int CurPos = Last;
            Index Current = (Index)List[CurPos];

            while (CurPos != -1 && NewOne.getItemNo().CompareTo(Current.getItemNo()) < 0)
            {
                CurPos--;
                if (CurPos != -1)
                {
                    Current = (Index)List[CurPos];
                }
                
            }
            List.Insert(CurPos + 1, NewOne);
        }
        public void delete(int pos)
        {
            List.RemoveAt(pos);
        }
        public int FindIndex(int itemNo)
        {
            int pos;
            if(sortedState == 0)
            {
                WriteLine("Using Linear Search...");
                pos = LinearSearch(itemNo);
            }
            else
            {
                WriteLine("Using Binary Search...");
                pos = BinarySearch(itemNo);
            }
            return pos;
           
        }
        public Index GetIndex(int pos)
        {
            pos--;
            if((pos>=0)&& (pos < List.Count))
            {
                return (Index)List[pos];
            }
            return null;
        }
        private int LinearSearch(int itemNO)
        {
            int pos = -1;
            for(int x =0;x<List.Count;x++)
            {
                Index Current = (Index)List[x];
                if(Current.getItemNo() == itemNO)
                {
                    pos = x;
                }
            }
            return pos;
        }
        private int BinarySearch(int itemNo)
        {
            int first = 0;
            int last = List.Count - 1;

            while (first <= last)
            {
                int mid = (first + last) / 2;

                Index Current = (Index)List[mid];

                if(Current.getItemNo() == itemNo)
                {
                    return mid;
                }
                else if (itemNo.CompareTo(Current.getItemNo()) < 0)
                {
                    last = mid - 1;
                }
                else
                {
                    first = mid + 1;
                }
            }
            return -1;

        }
        private void SelectionSort()
        {
            for(int x =0;x<List.Count;x++)
            {

            }
        }
        private void InsertionSort()
        {
            int CurPos;

            for(int pass = 1; pass < List.Count; pass++)
            {
                CurPos = pass - 1;

                Index Current = (Index)List[CurPos];
                Index NewOne = (Index)List[pass];

                while(CurPos!=-1 && NewOne.getItemNo().CompareTo(Current.getItemNo()) < 0)
                {
                    CurPos--;
                    if (CurPos != -1)
                    {
                        Current = (Index)(List[CurPos]);
                    }
                }
                List.RemoveAt(pass);
                List.Insert(CurPos+1, NewOne);
            }
        }
        private void InsertionSort2()
        {
            int CurPos;
            for(int pass = 1; pass < List.Count; pass++)
            {
                CurPos = pass - 1;
                InventoryItem CurrentOne = (InventoryItem)List[CurPos];
                InventoryItem NewOne = (InventoryItem)List[pass];

                while(CurPos!=-1 && NewOne.getItemNo().CompareTo(CurrentOne.getItemNo()) < 0)
                {
                    CurPos--;
                    if(CurPos != -1)
                    {
                        CurrentOne = (InventoryItem)List[CurPos];
                    }
                }
                List.RemoveAt(pass);
                List.Insert(CurPos + 1, NewOne);
            }
        }
        public void SortIndex()
        {
            InsertionSort();
            
           sortedState = 1;
        }
        public void DisplayIndex()
        {
            for(int x = 0; x < List.Count; x++)
            {
                Index Current = (Index)List[x];
                Current.DisplayIndex();
            }
        }
    }
}
