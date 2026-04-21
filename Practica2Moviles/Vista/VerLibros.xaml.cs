using Practica2Moviles.Modelo;
using Practica2Moviles.Control;
namespace Practica2Moviles.Vista;

public partial class VerLibros : ContentPage
{
	ServicioLibro servicio;
    private List<Libro> lista;
    public VerLibros()
	{
		InitializeComponent();
		servicio = new ServicioLibro();
	}

	public void ListarLibros()
	{
		lista = servicio.listarLibros();
        ListaLibro.ItemsSource = lista;
    }

	public void Actualiza_Clicked(object sender, EventArgs e)
	{
		ListarLibros();	
	}
}