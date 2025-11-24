using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectionSortEstudy
{
    internal class SelectionSort_4
    {
        //Ordenação de strings. 
        public void SelectionSort(string[] arr)
        {
            for(int i=0; i<arr.Length; i++)
            {
                int iMin = i; 
                for(int j = i + 1; j < arr.Length; j++)
                {
                    int jValue = AlfabetoId.BuscarId(arr[j][0]);
                    int iMinValue = AlfabetoId.BuscarId(arr[iMin][0]);
                    
                    if (jValue < iMinValue)
                    {
                       
                        iMin = j; 
                    }
                }

                if(iMin != i)
                {
                    
                    string wordSave = arr[i];
                    arr[i] = arr[iMin];
                    arr[iMin] = wordSave; 
                }
            }

            ShowList.ShowArr(arr); 
        }
    }
}
