using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectionSortEstudy
{
    internal class SelectionSort_1
    {
        public void SelectionSort(int[] arr)
        {

            int i = 0;
            int j = 0;
            while (i < arr.Length)
            {
                int iMin = i;
                j = i + 1;
                while (j < arr.Length)
                {
                    if (arr[j] < arr[iMin])
                    {
                        iMin = j; 
                    }
                    j++;
                }
                if (iMin != i)
                {
                    int numSave = arr[i];
                    arr[i] = arr[iMin];
                    arr[iMin] = numSave;
                }

                i++; 
            }
            ShowList.ShowArr(arr); 
        }
    }
}
