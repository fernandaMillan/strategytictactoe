namespace TicTacToe.Models;

// Representa el tablero de juego con 9 casillas (índices 0 al 8)
// Disposición visual:
//  0 | 1 | 2
//  3 | 4 | 5
//  6 | 7 | 8
public class Tablero
{
    // Array que almacena el símbolo de cada casilla; vacío ("") si está libre
    public string[] Casillas { get; private set; }

    // Inicializa el tablero con todas las casillas vacías
    public Tablero()
    {
        Casillas = new string[9];

        for (int i = 0; i < Casillas.Length; i++)
        {
            Casillas[i] = "";
        }
    }

    // Indica si la casilla en la posición dada está libre
    public bool EstaDisponible(int posicion)
    {
        return Casillas[posicion] == "";
    }

    // Coloca el símbolo en la posición indicada; devuelve false si ya estaba ocupada
    public bool ColocarSimbolo(int posicion, string simbolo)
    {
        if (!EstaDisponible(posicion))
            return false;

        Casillas[posicion] = simbolo;
        return true;
    }

    // Retorna una lista con los índices de todas las casillas libres
    public List<int> ObtenerCasillasDisponibles()
    {
        List<int> disponibles = new List<int>();

        for (int i = 0; i < Casillas.Length; i++)
        {
            if (Casillas[i] == "")
                disponibles.Add(i);
        }

        return disponibles;
    }

    // Verifica si el símbolo dado completa alguna de las 8 combinaciones ganadoras
    public bool VerificarGanador(string simbolo)
    {
        // Todas las líneas ganadoras posibles (filas, columnas y diagonales)
        int[,] combinaciones =
        {
            {0,1,2}, // fila superior
            {3,4,5}, // fila del medio
            {6,7,8}, // fila inferior
            {0,3,6}, // columna izquierda
            {1,4,7}, // columna central
            {2,5,8}, // columna derecha
            {0,4,8}, // diagonal principal
            {2,4,6}  // diagonal secundaria
        };

        for (int i = 0; i < combinaciones.GetLength(0); i++)
        {
            if (
                Casillas[combinaciones[i, 0]] == simbolo &&
                Casillas[combinaciones[i, 1]] == simbolo &&
                Casillas[combinaciones[i, 2]] == simbolo
            )
            {
                return true;
            }
        }

        return false;
    }

    // Devuelve true si no quedan casillas vacías en el tablero
    public bool EstaLleno()
    {
        return ObtenerCasillasDisponibles().Count == 0;
    }

    // Limpia todas las casillas para iniciar una nueva partida
    public void Reiniciar()
    {
        for (int i = 0; i < Casillas.Length; i++)
        {
            Casillas[i] = "";
        }
    }
}