using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectionSortEstudy
{
    static internal class ShowList
    {
        static public void ShowArr<T>(T[] arr)
        {
            Console.WriteLine($"Array Ordenado > [{string.Join(",",arr)}]");
        }
        static public void ShowLista(List<int> list)
        {
            Console.WriteLine($"Lista Ordenada > [{string.Join(",",list)}]");
        }
    }
}
