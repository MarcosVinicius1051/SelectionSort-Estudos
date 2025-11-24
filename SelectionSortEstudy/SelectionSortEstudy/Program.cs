using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace SelectionSortEstudy
{
    internal class Program
    {
        static private Stopwatch _timer = new Stopwatch();

        static void Main(string[] args)
        {
            var geradorDeListas = new ListsCreator();

            int[] arr1 = geradorDeListas.ArrayGeneration(10, 50);
            new SelectionSort_1().SelectionSort(arr1);
            Console.WriteLine(" ");
            Console.WriteLine("-----------//---------");
            Console.WriteLine(" ");

            int[] arr2 = geradorDeListas.ArrayGeneration(15, 20);
            new SelectionSort_2().SelectionSort(arr2);
            SeparadorDeChamadas.Separador();

            int[] arr3 = geradorDeListas.ArrayGeneration(20, 60);
            new SelectionSort_3().SelectionSort(arr3);
            SeparadorDeChamadas.Separador(); 

            string[] arr4 = new string[] { "banana", "maçã", "uva", "laranja" };
            string[] arr4_1 = new string[] { "Carlos", "Ana", "Pedro", "Juliana", "Marcos", "Fernanda", "Lucas", "Beatriz", "Rafael", "Sofia" };
            new SelectionSort_4().SelectionSort(arr4);
            new SelectionSort_4().SelectionSort(arr4_1);
            SeparadorDeChamadas.Separador();

            int[] arr5 = geradorDeListas.ArrayGeneration(12, 50);
            new SelectionSort_5().SelectionSort(arr5,6);
            SeparadorDeChamadas.Separador();

            _timer.Start();
            int[] arr6 = geradorDeListas.ArrayGeneration(1000, 150);
            new SelectionSort_6().SelectionSort(arr6);
            _timer.Stop();
            //long tempoExecMil = _timer.ElapsedMilliseconds; 
            TimeSpan tempoDeExecTotal = _timer.Elapsed;
            Console.WriteLine("Tempo total de execução: "+tempoDeExecTotal);
            SeparadorDeChamadas.Separador();

            int[] arr7 = geradorDeListas.ArrayGeneration(10, 24);
            new SelectionSort_7().SelectionSort(arr7);
            SeparadorDeChamadas.Separador();

            _timer.Start();
            int[] arr8 = geradorDeListas.ArrayGeneration(15,98);
            new SelectionSort_8().SelectionSort(arr8);
            _timer.Stop();
            TimeSpan tempoDeExecTotal2 = _timer.Elapsed;
            Console.WriteLine("Tempo total de execução: " + tempoDeExecTotal2);
            SeparadorDeChamadas.Separador();
            Console.ReadLine();
        }
    }
}
