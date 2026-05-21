using System.Windows;
using System.Windows.Controls;
using TicTacToe.Models;
using TicTacToe.Strategies;

namespace TicTacToe;

// Ventana principal de la aplicación; maneja la interacción entre la UI y la lógica del juego
public partial class MainWindow : Window
{
    // Instancia del juego que contiene toda la lógica de la partida
    private Juego juego;

    // Constructor: inicializa la ventana y arranca una partida con IA aleatoria por defecto
    public MainWindow()
    {
        InitializeComponent();

        // Selecciona "IA Aleatoria" como oponente predeterminado en el ComboBox
        cmbOponente.SelectedIndex = 0;
        juego = new Juego(new MovimientoAleatorio());

        ActualizarTablero();
    }

    // Se ejecuta cuando el jugador hace clic en cualquier botón del tablero
    private void Button_Click(object sender, RoutedEventArgs e)
    {
        // Ignora clics si el juego ya terminó
        if (juego.JuegoTerminado)
            return;

        // Obtiene el número de casilla a partir del nombre del botón (ej. "B3" → 3)
        Button boton = (Button)sender;
        int posicion = int.Parse(boton.Name.Replace("B", ""));

        // Procesa el turno del jugador humano
        juego.JugarTurno(posicion);
        ActualizarTablero();

        // Si el humano ganó o empató, no continúa con el turno de la CPU
        if (RevisarFinJuego())
            return;

        // Turno de la CPU: se ejecuta automáticamente tras el movimiento del humano
        if (juego.JugadorActual == juego.Jugador2)
        {
            juego.JugarTurno();
            ActualizarTablero();

            RevisarFinJuego();
        }
    }

    // Se dispara al cambiar la selección del ComboBox de tipo de oponente
    private void cmbOponente_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Evita errores durante la inicialización del control (antes de crear el juego)
        if (juego == null)
            return;

        juego.CambiarEstrategiaCPU(ObtenerEstrategiaSeleccionada());
        txtEstado.Text = "Estrategia cambiada. Reinicia para una nueva partida.";
    }

    // Lee el ComboBox y devuelve la estrategia correspondiente a la opción elegida
    private IEstrategiaMovimiento ObtenerEstrategiaSeleccionada()
    {
        ComboBoxItem item = (ComboBoxItem)cmbOponente.SelectedItem;
        string opcion = item.Content.ToString();

        if (opcion == "IA Centro Primero")
            return new MovimientoCentroPrimero();

        // Por defecto devuelve movimiento aleatorio
        return new MovimientoAleatorio();
    }

    // Reinicia la partida con la estrategia actualmente seleccionada
    private void BtnReiniciar_Click(object sender, RoutedEventArgs e)
    {
        juego.Reiniciar(ObtenerEstrategiaSeleccionada());
        LimpiarBotones();
        ActualizarTablero();
        txtEstado.Text = "Turno: Jugador 1";
    }

    // Sincroniza el contenido de los botones con el estado actual del tablero
    private void ActualizarTablero()
    {
        B0.Content = juego.Tablero.Casillas[0];
        B1.Content = juego.Tablero.Casillas[1];
        B2.Content = juego.Tablero.Casillas[2];

        B3.Content = juego.Tablero.Casillas[3];
        B4.Content = juego.Tablero.Casillas[4];
        B5.Content = juego.Tablero.Casillas[5];

        B6.Content = juego.Tablero.Casillas[6];
        B7.Content = juego.Tablero.Casillas[7];
        B8.Content = juego.Tablero.Casillas[8];

        // Muestra de quién es el turno en el label de estado
        txtEstado.Text = $"Turno: {juego.JugadorActual.Nombre}";
    }

    // Comprueba si la partida terminó y muestra el resultado correspondiente
    // Devuelve true si el juego finalizó (para que el llamador pueda cortar el flujo)
    private bool RevisarFinJuego()
    {
        if (juego.Tablero.VerificarGanador(juego.Jugador1.Simbolo))
        {
            txtEstado.Text = "Ganó Jugador 1";
            MessageBox.Show("Ganó Jugador 1");
            DesactivarBotones();
            return true;
        }

        if (juego.Tablero.VerificarGanador(juego.Jugador2.Simbolo))
        {
            txtEstado.Text = "Ganó CPU";
            MessageBox.Show("Ganó CPU");
            DesactivarBotones();
            return true;
        }

        if (juego.Tablero.EstaLleno())
        {
            txtEstado.Text = "Empate";
            MessageBox.Show("Empate");
            DesactivarBotones();
            return true;
        }

        return false;
    }

    // Borra el contenido de todos los botones y los vuelve a habilitar para una nueva partida
    private void LimpiarBotones()
    {
        B0.Content = "";
        B1.Content = "";
        B2.Content = "";

        B3.Content = "";
        B4.Content = "";
        B5.Content = "";

        B6.Content = "";
        B7.Content = "";
        B8.Content = "";

        B0.IsEnabled = true;
        B1.IsEnabled = true;
        B2.IsEnabled = true;

        B3.IsEnabled = true;
        B4.IsEnabled = true;
        B5.IsEnabled = true;

        B6.IsEnabled = true;
        B7.IsEnabled = true;
        B8.IsEnabled = true;
    }

    // Deshabilita todos los botones al terminar la partida para evitar más clics
    private void DesactivarBotones()
    {
        B0.IsEnabled = false;
        B1.IsEnabled = false;
        B2.IsEnabled = false;

        B3.IsEnabled = false;
        B4.IsEnabled = false;
        B5.IsEnabled = false;

        B6.IsEnabled = false;
        B7.IsEnabled = false;
        B8.IsEnabled = false;
    }
}