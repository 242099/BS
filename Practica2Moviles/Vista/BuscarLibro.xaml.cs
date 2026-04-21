using Microsoft.Maui;
using Practica2Moviles.Control;
using Practica2Moviles.Modelo;
namespace Practica2Moviles.Vista;


public partial class BuscarLibro : ContentPage
{
    Libro libro;
    ServicioLibro ctrlLibro;
    public BuscarLibro()
    {
        InitializeComponent();
        libro = null;
        ctrlLibro = new ServicioLibro();
    }

    private void BuscarButton_Clicked(object sender, EventArgs e)
    {
        String isbn = BuscaTxt.Text;
        libro = ctrlLibro.buscar(isbn);
        if (libro != null)
        {
            CatTxt.Text = libro.categoria;
            AutorTxt.Text = libro.autor;
            TituloTxt.Text = libro.titulo;
            EdicionTxt.Text = libro.numeroEdicion.ToString();
            EditTxt.Text = libro.editorial;
            Edicion.IsVisible = true;

        }
        else
        {
            DisplayAlert("Resultado", "El ISBN " + isbn + " no se encuentra", "OK"); 
            limpiarCampos();
            BuscaTxt.Focus();
        }
    }

    private void Modificar_Clicked(object sender, EventArgs e)
    {
        libro.titulo = TituloTxt.Text;
        libro.autor = AutorTxt.Text;
        libro.editorial = EditTxt.Text;
        libro.numeroEdicion = Int16.Parse(EdicionTxt.Text);
        libro.categoria = CatTxt.Text;
        ctrlLibro.modificar(libro);
        limpiarCampos();

    }

    private async void Eliminar_Clicked(object sender, EventArgs e)
    {
        if (libro != null)
        {
            bool resp = await DisplayAlert("Mensaje", "¿Desea eliminar el libro ? ", "Si", "No"); 
            if (resp)
            {
                ctrlLibro.eliminar(libro);
                limpiarCampos();
            }
        }
    }
    private void limpiarCampos()
    {
        libro = null;
        BuscaTxt.Text = "";
        IdTxt.Text = "";
        IsbnTxt.Text = "";
        IdTxt.Text = "";
        CatTxt.Text = "";
        AutorTxt.Text = "";
        TituloTxt.Text = "";
        EditTxt.Text = "";
        EdicionTxt.Text = "";
        Edicion.IsVisible = false;
    }
}