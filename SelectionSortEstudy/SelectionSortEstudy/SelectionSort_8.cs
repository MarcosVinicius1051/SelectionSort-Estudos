using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectionSortEstudy
{
    internal class SelectionSort_8
    {
        private int _comparisons = 0;
        private int _swaps = 0; 
        //Desafio final, juntar tudo aprendido em um unico selection Sort
        public void SelectionSort(int[] arr)
        {
            Console.WriteLine(" ");
            for(int i=0; i < arr.Length; i++)
            {
                int iMin = i; 
                for(int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[iMin])
                    {
                        _comparisons++; 
                        iMin = j; 
                    }
                }
                
                if(i != iMin)
                {
                    _swaps++; 
                    int numSave = arr[iMin];
                    arr[iMin] = arr[i];
                    arr[i] = numSave;
                    Console.WriteLine($"{i + 1}° troca => {string.Join(", ", arr)}");
                }

            }
            Console.WriteLine(" ");
            ShowList.ShowArr(arr);

            Console.WriteLine($"Total de comparações: {_comparisons}");
            Console.WriteLine($"Total de trocas: {_swaps}");
        }
    }
}
