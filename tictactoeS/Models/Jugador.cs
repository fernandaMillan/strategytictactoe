using TicTacToe.Strategies;

namespace TicTacToe.Models;

// Representa a un participante del juego (humano o CPU)
public class Jugador
{
    // Nombre visible del jugador (ej. "Jugador 1" o "CPU")
    public string Nombre { get; set; }

    // Símbolo que usa en el tablero ("X" u "O")
    public string Simbolo { get; set; }

    // Estrategia que determina cómo este jugador elige su movimiento
    public IEstrategiaMovimiento EstrategiaMovimiento { get; set; }

    // Constructor: asigna nombre, símbolo y estrategia inicial
    public Jugador(string nombre, string simbolo, IEstrategiaMovimiento estrategiaMovimiento)
    {
        Nombre = nombre;
        Simbolo = simbolo;
        EstrategiaMovimiento = estrategiaMovimiento;
    }

    // Delega la decisión del movimiento a la estrategia configurada
    public int ObtenerMovimiento(Tablero tablero)
    {
        return EstrategiaMovimiento.ObtenerMovimiento(tablero, Simbolo);
    }

    // Permite cambiar la estrategia en tiempo de ejecución (patrón Strategy)
    public void CambiarEstrategia(IEstrategiaMovimiento nuevaEstrategia)
    {
        EstrategiaMovimiento = nuevaEstrategia;
    }
}