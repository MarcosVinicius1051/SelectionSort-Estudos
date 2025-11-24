using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectionSortEstudy
{
    //Tempo de execução
    internal class SelectionSort_6
    {
        public void SelectionSort(int[] arr)
        {
            for(int i=0; i < arr.Length; i++)
            {
                int iMin = i; 
                for(int j=i+1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[iMin])
                    {
                        iMin = j; 
                    }
                }
                if(iMin != i)
                {
                    int numSave = arr[i];
                    arr[i] = arr[iMin]; 
                    arr[iMin] = numSave; 
                }
            }

            ShowList.ShowArr(arr);          
        }
    }
}
