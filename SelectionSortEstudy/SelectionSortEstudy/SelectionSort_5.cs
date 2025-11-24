using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectionSortEstudy
{
    internal class SelectionSort_5
    {
        //Ordenação Parcial 
        //Ordena apenas os primeiros k elementos da lista
        public void SelectionSort(int[] arr, int limit)
        {
            for(int i=0; i < limit; i++)
            {
                int iMin = i; 
                for(int j = 1 + i; j < limit; j++)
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
