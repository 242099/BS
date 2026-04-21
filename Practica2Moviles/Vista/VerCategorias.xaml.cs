using Practica2Moviles.Modelo;
using Practica2Moviles.Control;
using Microsoft.Maui.Controls;
namespace Practica2Moviles.Vista;

public partial class VerCategorias : ContentPage
{
    ServicioCategoria servicio;
    private List<Categoria> lista;

    public VerCategorias()
    {
        InitializeComponent();
        servicio = new ServicioCategoria();
    }

    public void ListarLibros()
    {
        lista = servicio.listarCategorias();
        ListaCategoria.ItemsSource = lista;
    }

    private void Actualiza_Clicked(object sender, EventArgs e)
    {
        ListarLibros();
    }
}