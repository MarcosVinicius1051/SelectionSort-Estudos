using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectionSortEstudy
{
    internal class ListsCreator
    {
        //Fazer sistema que crie listas
        //Configurações: 
        //Definir tamanho da lista.
        //Definir o tamanho dos numeros, como por exemplo entre 1 e 10. 
        private Random _num = new Random();
        public int[] ArrayGeneration(int size, int maxValue)
        {
            int[] arr = new int[size];  
            for(int i=0; i<size; i++)
            {
                arr[i] = _num.Next(maxValue + 1); 
            }
            string arrToString = ""; 
            foreach(int val in arr)
            {
                arrToString = arrToString + " " + val.ToString(); 
            }
            Console.WriteLine($"Array gerado: {arrToString}");
            return arr; 
        }
        public List<int> ListGeneration(int size, int maxValue)
        {
            List<int> list = new List<int> { }; 
            for(int i = 0; i < size; i++)
            {
                list.Add(_num.Next(maxValue + 1)); 
            }
            string listToString = "";
            foreach (int val in list)
            {
                listToString = listToString + val.ToString();
            }
            Console.WriteLine($"Lista gerada: {listToString}");
            return list; 
        }
    }
}
