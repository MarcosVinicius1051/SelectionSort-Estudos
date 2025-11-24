using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectionSortEstudy
{
    internal class SelectionSort_3
    {
        //Contador de Operações 
        //Quantas comparações foram feitas. 
        //Quantas Trocas foram realizadas. 
        int _comparations, _exchanges = 0;
        
        public void SelectionSort(int[] arr)
        {
            for(int i=0; i < arr.Length; i++)
            {
                int iMin = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    _comparations++;

                    if (arr[j] < arr[iMin])
                    {
                        iMin = j;
                    }
                }
                if (iMin != i)
                {
                    _exchanges++;
                    int numSave = arr[i];
                    arr[i] = arr[iMin];
                    arr[iMin] = numSave;
                }

               
                //_comparations++; 
            }
            ShowList.ShowArr(arr); 
            Console.WriteLine($"Total de comparações: {_comparations}\nTotal de trocas: {_exchanges}");
        }
    }
}

