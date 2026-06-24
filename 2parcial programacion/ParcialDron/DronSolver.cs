using System.Collections.Generic;
using System.Linq;

namespace ParcialDron;

public class DronSolver
{
    private readonly int[] dx = { 2, 2, -2, -2, 1, 1, -1, -1 };
    private readonly int[] dy = { 1, -1, 1, -1, 2, -2, 2, -2 };

    private int[,] matriz;
    private bool[,] alcanzables;
    private int n;
    private int totalAlcanzables;

    public List<Movimiento> Movimientos { get; private set; }

    public DronSolver(int tamanio)
    {
        n = tamanio;
        matriz = new int[n, n];
        alcanzables = new bool[n, n];
        Movimientos = new List<Movimiento>();

        InicializarMatriz();
    }

    private void InicializarMatriz()
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matriz[i, j] = -1;
            }
        }
    }

    public bool Resolver(int inicioX, int inicioY)
    {
        CalcularAlcanzables(inicioX, inicioY);

        matriz[inicioX, inicioY] = 0;
        Movimientos.Add(new Movimiento(0, inicioX, inicioY));

        return Backtracking(inicioX, inicioY, 1);
    }

    private void CalcularAlcanzables(int inicioX, int inicioY)
    {
        Queue<(int x, int y)> cola = new();

        alcanzables[inicioX, inicioY] = true;
        cola.Enqueue((inicioX, inicioY));

        totalAlcanzables = 1;

        while (cola.Count > 0)
        {
            var actual = cola.Dequeue();

            for (int i = 0; i < 8; i++)
            {
                int nuevoX = actual.x + dx[i];
                int nuevoY = actual.y + dy[i];

                if (EsValida(nuevoX, nuevoY)
                    && !alcanzables[nuevoX, nuevoY])
                {
                    alcanzables[nuevoX, nuevoY] = true;
                    cola.Enqueue((nuevoX, nuevoY));
                    totalAlcanzables++;
                }
            }
        }
    }

    private bool Backtracking(int x, int y, int paso)
    {
        if (paso == totalAlcanzables)
        {
            return true;
        }

        List<(int x, int y, int grado)> candidatos = ObtenerCandidatosOrdenados(x, y);

        foreach (var candidato in candidatos)
        {
            matriz[candidato.x, candidato.y] = paso;
            Movimientos.Add(new Movimiento(paso, candidato.x, candidato.y));

            if (Backtracking(candidato.x, candidato.y, paso + 1))
            {
                return true;
            }

            matriz[candidato.x, candidato.y] = -1;
            Movimientos.RemoveAt(Movimientos.Count - 1);
        }

        return false;
    }

    private List<(int x, int y, int grado)> ObtenerCandidatosOrdenados(int x, int y)
    {
        List<(int x, int y, int grado)> candidatos = new();

        for (int i = 0; i < 8; i++)
        {
            int nuevoX = x + dx[i];
            int nuevoY = y + dy[i];

            if (EsMovimientoPermitido(nuevoX, nuevoY))
            {
                int grado = CalcularGrado(nuevoX, nuevoY);
                candidatos.Add((nuevoX, nuevoY, grado));
            }
        }

        return candidatos.OrderBy(c => c.grado).ToList();
    }

    private int CalcularGrado(int x, int y)
    {
        int grado = 0;

        for (int i = 0; i < 8; i++)
        {
            int nuevoX = x + dx[i];
            int nuevoY = y + dy[i];

            if (EsMovimientoPermitido(nuevoX, nuevoY))
            {
                grado++;
            }
        }

        return grado;
    }

    private bool EsMovimientoPermitido(int x, int y)
    {
        return EsValida(x, y)
               && alcanzables[x, y]
               && matriz[x, y] == -1;
    }

    private bool EsValida(int x, int y)
    {
        return x >= 0 && x < n
               && y >= 0 && y < n;
    }

    public void MostrarMatriz()
    {
        Console.WriteLine();
        Console.WriteLine("Matriz del recorrido:");
        Console.WriteLine();

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (matriz[i, j] == -1)
                {
                    Console.Write("   .");
                }
                else
                {
                    Console.Write($"{matriz[i, j],4}");
                }
            }

            Console.WriteLine();
        }
    }

    public int ObtenerTotalAlcanzables()
    {
        return totalAlcanzables;
    }
}