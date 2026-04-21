using Practica2Moviles.Control;
using Practica2Moviles.Modelo;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;

namespace Practica2Moviles;

public partial class MainPage : ContentPage
{
    ServicioDB servicio;
    Libro? libro; // Made nullable to fix CS8618
    ServicioLibro ctrlLibro;
    ServicioCategoria ctrlCategoria;

    public MainPage()
    {
        InitializeComponent();
        servicio = new ServicioDB();
        servicio.crear();
        ctrlLibro = new ServicioLibro();
        ctrlCategoria = new ServicioCategoria();
        cargarCategorias();
    }

    private void GuardarBtn_Clicked(object sender, EventArgs e)
    {
        // Fix for CS8600: Check for null BEFORE calling ToString()
        if (CatLst.SelectedItem == null)
        {
            DisplayAlert("Error", "Por favor, seleccione una categoria.", "OK");
            return;
        }

        libro = new Libro();
        libro.titulo = TituloTxt.Text;
        libro.autor = AutorTxt.Text;
        libro.isbn = IsbnTxt.Text;
        libro.categoria = CatLst.SelectedItem.ToString();
        libro.editorial = EditTxt.Text;
        libro.numeroEdicion = int.Parse(EdicionTxt.Text);

        ctrlLibro.insertar(libro);
        limpiarCampos();
        Edicion.IsVisible = false;
    }

    private void Cancelar_Clicked(object sender, EventArgs e)
    {
        limpiarCampos();
        Edicion.IsVisible = false;
    }

    private void cargarCategorias()
    {
        List<Categoria> categorias = ctrlCategoria.listarCategorias();

        foreach (Categoria c in categorias)
        {
            CatLst.Items.Add(c.nombre);
        }
    }

    private void limpiarCampos()
    {
        IdTxt.Text = "";
        IsbnTxt.Text = "";
        CatLst.SelectedItem = null;
        AutorTxt.Text = "";
        TituloTxt.Text = "";
        EditTxt.Text = "";
        EdicionTxt.Text = "";
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        Edicion.IsVisible = true;
    }
}