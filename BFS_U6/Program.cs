using System;
using System.Collections.Generic;

class BFS
{
    static void Main()
    {
        Dictionary<int, List<int>> grafo = new Dictionary<int, List<int>>()
        {
            {1, new List<int>{2,3}},
            {2, new List<int>{4,5}},
            {3, new List<int>{6}},
            {4, new List<int>()},
            {5, new List<int>()},
            {6, new List<int>()}
        };

        int inicio = 1;
        int buscar = 6;

        Queue<int> cola = new Queue<int>();
        HashSet<int> visitados = new HashSet<int>();

        cola.Enqueue(inicio);
        visitados.Add(inicio);

        bool encontrado = false;

        while (cola.Count > 0)
        {
            int actual = cola.Dequeue();

            if (actual == buscar)
            {
                encontrado = true;
                break;
            }

            foreach (int vecino in grafo[actual])
            {
                if (!visitados.Contains(vecino))
                {
                    cola.Enqueue(vecino);
                    visitados.Add(vecino);
                }
            }
        }

        Console.WriteLine(encontrado
            ? "Nodo encontrado"
            : "Nodo no encontrado");
    }
}
