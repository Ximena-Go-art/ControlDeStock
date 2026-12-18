using ControlDeStock.Models;
using ControlDeStock.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlDeStock.Views
{
    public partial class ListProductosView : Form
    {
        //--*-- Instanciamos los campos para su uso general --*--//
        HttpClient clientHttp = new();
        string url = "https://basededatosprueba-43f2.restdb.io/rest/producto?apikey=0eb02941b4157bb3f6f863477b58795b87db6";
        ProductoService productoService = new();
        List<Producto> productos;
        Producto productoModificado;
        bool _guardando;

        public ListProductosView()
        {
            InitializeComponent();
            _ = ObtenemosLosProductos();
        }

        

        //--*-- Método para obtener los productos y mostrarlos en la grilla --*--//
        private void ConfigurarGrillaProductos()
        {
            if (GridProductosList.Columns.Contains("_id"))
                GridProductosList.Columns["_id"].Visible = false;
        }

        private async Task ObtenemosLosProductos()
        {
            try
            {
                productos = await productoService.GetAllAsync() ?? new List<Producto>();
                GridProductosList.DataSource = null;
                GridProductosList.DataSource = productos;
                ConfigurarGrillaProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //--*-- Método para eliminar un producto seleccionado en la grilla --*--//
        private async void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (GridProductosList.RowCount > 0 && GridProductosList.SelectedRows.Count > 0)
                {
                    Producto productoSeleccionado = (Producto)GridProductosList.SelectedRows[0].DataBoundItem;

                    if (productoSeleccionado._id is null)
                    {
                        MessageBox.Show("El producto seleccionado no tiene un identificador válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar {productoSeleccionado.nombre}", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {
                        if (await productoService.DeleteAsync(productoSeleccionado._id))
                        {
                            MessageBox.Show("Producto eliminado correctamente.", "Eliminación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await ObtenemosLosProductos();
                        }
                        else
                        {
                            MessageBox.Show("Error al eliminar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, seleccione un producto para eliminar.", "No se ha seleccionado ningún producto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //*--*-- Método para navegar a la pestaña de agregar/modificar producto --*--*/    
        private void BtnAgregar_Click(object sender, EventArgs e)
        {

            TabGeneral.SelectTab("TabAgregarModificar");
            productoModificado = null; // Reiniciamos la variable para indicar que no estamos modificando ningún producto.
        }

        private void LimpiarCampos()
        {
            TxtNombre.Clear();
            TxtCategoria.Clear();
            NumPrecio.Value = 0;
            NumStockActual.Value = 0;

        }

        private async void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (_guardando) return;
            _guardando = true;
            BtnGuardar.Enabled = false;
            try
            {
                Producto productoAGuardar = new()
                {
                    _id = productoModificado?._id ?? null,
                    nombre = TxtNombre.Text,
                    categoria = TxtCategoria.Text,
                    precio = (int)NumPrecio.Value,
                    stock_actual = (int)NumStockActual.Value
                };

                bool response;

                if (productoModificado != null)
                {
                    response = await productoService.UpdateAsync(productoAGuardar);
                }
                else
                {
                    response = await productoService.AddAsync(productoAGuardar);
                }

                if (response)
                {
                    MessageBox.Show("Producto guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await ObtenemosLosProductos();
                    LimpiarCampos();
                    TabGeneral.SelectTab("TabListaProductos");
                }
                else
                {
                    MessageBox.Show("Error al guardar el producto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _guardando = false;
                BtnGuardar.Enabled = true;
            }
        }

        private void BtnCancelar_Click_1(object sender, EventArgs e)
        {
            TabGeneral.SelectTab("TabListaProductos");
            LimpiarCampos();
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (GridProductosList.RowCount > 0 && GridProductosList.SelectedRows.Count > 0)
            {
                //*--*-- Obtenemos el producto seleccionado de la grilla para modificarlo. --*--*/
                productoModificado = (Producto)GridProductosList.SelectedRows[0].DataBoundItem;//
                TxtNombre.Text = productoModificado.nombre;
                TxtCategoria.Text = productoModificado.categoria;
                NumPrecio.Value = productoModificado.precio;
                NumStockActual.Value = productoModificado.stock_actual;
                TabGeneral.SelectTab("TabAgregarModificar");

            }
            else
            {
                //*--*-- Si no se ha seleccionado ningún producto, mostramos un mensaje de error. --*--*/
                MessageBox.Show("Por favor, seleccione un producto para modificar.", "No se ha seleccionado ningún producto", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (productos == null) return;

            string filtro = TxtBuscar.Text.ToLowerInvariant();
            var productosFiltrados = productos
                .Where(p => (p.nombre ?? "").ToLowerInvariant().Contains(filtro) ||
                            (p.categoria ?? "").ToLowerInvariant().Contains(filtro))
                .ToList();
            GridProductosList.DataSource = null;
            GridProductosList.DataSource = productosFiltrados;
            ConfigurarGrillaProductos();
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            BtnBuscar.PerformClick(); // Simulamos un clic en el botón de búsqueda cada vez que el texto del campo de búsqueda cambie, para actualizar la grilla en tiempo real.
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close(); // Cerramos la ventana actual para salir de la aplicación.   
        }

        //---- Método para cargar los tipos en el ComboBox ----//
 }
}



    

























