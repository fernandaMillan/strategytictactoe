using TicTacToe.Strategies;

namespace TicTacToe.Models;

// Clase principal que coordina la lógica de la partida
// Gestiona el tablero, los jugadores y el flujo de turnos
public class Juego
{
    // El tablero sobre el que se juega la partida
    public Tablero Tablero { get; private set; }

    // Jugador humano (siempre usa símbolo "X")
    public Jugador Jugador1 { get; private set; }

    // Jugador CPU (siempre usa símbolo "O")
    public Jugador Jugador2 { get; private set; }

    // Referencia al jugador cuyo turno es el actual
    public Jugador JugadorActual { get; private set; }

    // Indica si la partida ya terminó (por victoria o empate)
    public bool JuegoTerminado { get; private set; }

    // Inicializa una nueva partida con la estrategia elegida para la CPU
    public Juego(IEstrategiaMovimiento estrategiaJugador2)
    {
        Tablero = new Tablero();

        Jugador1 = new Jugador("Jugador 1", "X", new MovimientoHumano());
        Jugador2 = new Jugador("CPU", "O", estrategiaJugador2);

        // Jugador 1 siempre empieza primero
        JugadorActual = Jugador1;
        JuegoTerminado = false;
    }

    // Ejecuta el turno del jugador actual
    // posicionHumano: casilla seleccionada por el humano (-1 si es turno de la CPU)
    // Devuelve false si el movimiento no fue válido o el juego ya terminó
    public bool JugarTurno(int posicionHumano = -1)
    {
        if (JuegoTerminado)
            return false;

        // Si el jugador actual es humano, le pasamos la posición elegida en la UI
        if (JugadorActual.EstrategiaMovimiento is MovimientoHumano humano)
        {
            humano.PosicionSeleccionada = posicionHumano;
        }

        // La estrategia decide qué posición ocupar
        int posicion = JugadorActual.ObtenerMovimiento(Tablero);

        // Posición inválida (ej. tablero lleno)
        if (posicion < 0)
            return false;

        // Intenta colocar el símbolo; falla si la casilla ya estaba ocupada
        bool movimientoValido = Tablero.ColocarSimbolo(posicion, JugadorActual.Simbolo);

        if (!movimientoValido)
            return false;

        // Verifica si el movimiento actual ganó la partida
        if (Tablero.VerificarGanador(JugadorActual.Simbolo))
        {
            JuegoTerminado = true;
            return true;
        }

        // Verifica si el tablero está completamente lleno (empate)
        if (Tablero.EstaLleno())
        {
            JuegoTerminado = true;
            return true;
        }

        // Nadie ganó aún: pasa el turno al otro jugador
        CambiarTurno();
        return true;
    }

    // Alterna el turno entre Jugador1 y Jugador2
    public void CambiarTurno()
    {
        if (JugadorActual == Jugador1)
            JugadorActual = Jugador2;
        else
            JugadorActual = Jugador1;
    }

    // Cambia la estrategia de la CPU sin reiniciar la partida
    public void CambiarEstrategiaCPU(IEstrategiaMovimiento nuevaEstrategia)
    {
        Jugador2.CambiarEstrategia(nuevaEstrategia);
    }

    // Reinicia la partida desde cero con la estrategia indicada para la CPU
    public void Reiniciar(IEstrategiaMovimiento estrategiaJugador2)
    {
        Tablero.Reiniciar();

        Jugador1 = new Jugador("Jugador 1", "X", new MovimientoHumano());
        Jugador2 = new Jugador("CPU", "O", estrategiaJugador2);

        JugadorActual = Jugador1;
        JuegoTerminado = false;
    }
}