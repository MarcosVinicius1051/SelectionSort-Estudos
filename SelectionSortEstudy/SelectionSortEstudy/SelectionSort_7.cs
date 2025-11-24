using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectionSortEstudy
{
    internal class SelectionSort_7
    {
        //Visualização passo a passo 
        public void SelectionSort(int[] arr)
        {
            for(int i=0; i < arr.Length;i++)
            {
                int iMin = i; 
                for(int j=i+1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[iMin])
                    {
                        iMin = j; 
                    }
                }
                if (i != iMin)
                {
                    int numSave = arr[i];
                    arr[i] = arr[iMin];
                    arr[iMin] = numSave;
                    Console.WriteLine($"{i+1}° troca => {string.Join(", ",arr)}");
                }
            }
            ShowList.ShowArr(arr);
        }
    }
}
