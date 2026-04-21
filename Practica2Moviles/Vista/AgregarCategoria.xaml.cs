using Practica2Moviles.Control;
using Practica2Moviles.Modelo;
namespace Practica2Moviles.Vista;

public partial class AgregarCategoria : ContentPage
{
	ServicioCategoria ctrlCategoria;
	public AgregarCategoria()
	{
		InitializeComponent();
		ctrlCategoria = new ServicioCategoria();
	}

	private void GuardarBtn_Clicked(object sender, EventArgs e)
	{
		Categoria cat = new Categoria();
		cat.nombre = CategoriaTxt.Text;
		ctrlCategoria.insertar(cat);
		CategoriaTxt.Text = "";
	}

	private void Cancelar_Clicked(object sender, EventArgs e) 
	
	{
		CategoriaTxt.Text = "";
	}
}