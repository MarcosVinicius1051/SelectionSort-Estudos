using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectionSortEstudy
{
    internal class SelectionSort_2
    {
        //Ordenação Decrescente. 
        public void SelectionSort(int[] arr)
        {
           
            for(int i=0; i<arr.Length; i++)
            {
                int maiorIndicie = i; 
                for(int j=i+1; j<arr.Length; j++)
                {
                   
                    if (arr[j] > arr[maiorIndicie])
                    {
                        maiorIndicie = j; 
                        
                    }
                }
                if(maiorIndicie != i)
                {
                    int iSave = arr[maiorIndicie];
                    arr[i] = arr[maiorIndicie];
                    arr[maiorIndicie] = iSave;
                }
            }
            ShowList.ShowArr(arr);
        }
    }
}
