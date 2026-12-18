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
    public partial class ListaMovimientosView : Form
    {
        //--*-- Instanciamos los campos para su uso general --*--//
        HttpClient clientHttp = new();
        string url = "https://basededatosprueba-43f2.restdb.io/rest/movimiento?apikey=0eb02941b4157bb3f6f863477b58795b87db6";

        MovimientoService movimientoService = new();
        List<Movimiento> movimiento = new();
        Movimiento? movimientoModificado;

        ProductoService productoService = new();
        List<Producto> productos = new();
        bool _guardando;


        public ListaMovimientosView()
        {
            InitializeComponent();
            InicializarCombos();
            _ = CargarDatosIniciales();
        }

        private void InicializarCombos()
        {
            CbMovimientos.Items.Clear();
            CbMovimientos.Items.Add("Entrada");
            CbMovimientos.Items.Add("Salida");
            CbMovimientos.SelectedIndex = -1;
        }

        private async Task CargarDatosIniciales()
        {
            await CargarLosProductos();
            await ObtenemosLosMovimientos();
        }

        private async Task CargarLosProductos()
        {
            productos = await productoService.GetAllAsync() ?? new List<Producto>();

            CbProductos.DataSource = productos;
            CbProductos.DisplayMember = "nombre"; 
            CbProductos.ValueMember = "_id";
            CbProductos.SelectedIndex = -1;
        }

        private void ConfigurarGrillaMovimientos()
        {
            if (GridMovimientosLista.Columns.Contains("_id"))
                GridMovimientosLista.Columns["_id"].Visible = false;
            if (GridMovimientosLista.Columns.Contains("producto"))
                GridMovimientosLista.Columns["producto"].Visible = false;
            if (GridMovimientosLista.Columns.Contains("NombreProducto"))
                GridMovimientosLista.Columns["NombreProducto"].HeaderText = "Producto";
        }

        //--*-- Método para obtener los productos y mostrarlos en la grilla --*--//
        private async Task ObtenemosLosMovimientos()
        {
            try
            {
                movimiento = await movimientoService.GetAllAsync()
                      ?? new List<Movimiento>();

                if (productos.Count == 0)
                {
                    productos = await productoService.GetAllAsync()
                                ?? new List<Producto>();
                }

                foreach (var mov in movimiento)
                {
                    var prod = productos.FirstOrDefault(p => p._id == mov.producto);
                    mov.NombreProducto = prod != null ? prod.nombre : "Producto no encontrado";
                }

                GridMovimientosLista.DataSource = null;
                GridMovimientosLista.DataSource = movimiento;
                ConfigurarGrillaMovimientos();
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
                if (GridMovimientosLista.RowCount > 0 && GridMovimientosLista.SelectedRows.Count > 0)
                {
                    Movimiento movimientoSeleccionado = (Movimiento)GridMovimientosLista.SelectedRows[0].DataBoundItem;

                    if (movimientoSeleccionado._id is null)
                    {
                        MessageBox.Show("El movimiento no tiene un ID válido");
                        return;
                    }

                    var respuesta = MessageBox.Show("¿Desea eliminar este movimiento?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (respuesta == DialogResult.Yes)
                    {
                        Producto? productoAfectado = productos.FirstOrDefault(p => p._id == movimientoSeleccionado.producto);
                        int deltaOriginal = ObtenerDeltaStock(movimientoSeleccionado.tipo_movimiento, movimientoSeleccionado.cantidad);
                        int deltaReversion = -deltaOriginal;

                        if (productoAfectado != null && deltaReversion != 0)
                        {
                            if (!AplicarDeltaAStock(productoAfectado, deltaReversion))
                            {
                                MessageBox.Show("No se puede eliminar: el stock quedaría negativo.");
                                return;
                            }
                            await productoService.UpdateAsync(productoAfectado);
                        }

                        if (await movimientoService.DeleteAsync(movimientoSeleccionado._id))
                        {
                            MessageBox.Show("Movimiento eliminado correctamente");
                            await ObtenemosLosMovimientos();
                        }
                    }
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
            movimientoModificado = null;
        }

        private void LimpiarCampos()
        {
            CbProductos.SelectedIndex = -1;
            CbMovimientos.SelectedIndex = -1;
            NumCantidad.Value = 0;
            FechaMovimiento.Value = DateTime.Now;

        }

        private static int ObtenerDeltaStock(string? tipoMovimiento, int cantidad)
        {
            if (string.Equals(tipoMovimiento, "Entrada", StringComparison.OrdinalIgnoreCase))
                return cantidad;
            if (string.Equals(tipoMovimiento, "Salida", StringComparison.OrdinalIgnoreCase))
                return -cantidad;
            return 0;
        }

        private static bool AplicarDeltaAStock(Producto producto, int delta)
        {
            if (producto.stock_actual + delta < 0)
                return false;
            producto.stock_actual += delta;
            return true;
        }

        private async void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (_guardando) return;
            _guardando = true;
            BtnGuardar.Enabled = false;
            try
            {
                if (CbProductos.SelectedValue == null || string.IsNullOrWhiteSpace(CbProductos.SelectedValue.ToString()))
                {
                    MessageBox.Show("Seleccione un producto");
                    return;
                }
                if (string.IsNullOrWhiteSpace(CbMovimientos.Text))
                {
                    MessageBox.Show("Seleccione el tipo de movimiento");
                    return;
                }

                Movimiento movimientoAGuardar = new()
                {
                    _id = movimientoModificado?._id,
                    producto = CbProductos.SelectedValue?.ToString(),
                    tipo_movimiento = CbMovimientos.Text,
                    cantidad = (int)NumCantidad.Value,
                    fecha = FechaMovimiento.Value
                };

                if (movimientoAGuardar.cantidad <= 0)
                {
                    MessageBox.Show("La cantidad debe ser mayor a 0");
                    return;
                }

                Producto? productoNuevo = productos.FirstOrDefault(p => p._id == movimientoAGuardar.producto);
                if (productoNuevo == null)
                {
                    MessageBox.Show("Producto no encontrado");
                    return;
                }

                int deltaNuevo = ObtenerDeltaStock(movimientoAGuardar.tipo_movimiento, movimientoAGuardar.cantidad);
                if (deltaNuevo == 0)
                {
                    MessageBox.Show("Tipo de movimiento inválido");
                    return;
                }

                bool response;
                if (movimientoModificado != null)
                {
                    Producto? productoAnterior = productos.FirstOrDefault(p => p._id == movimientoModificado.producto);
                    int deltaAnterior = ObtenerDeltaStock(movimientoModificado.tipo_movimiento, movimientoModificado.cantidad);

                    if (productoAnterior != null && productoAnterior._id == productoNuevo._id)
                    {
                        int stockSimulado = productoAnterior.stock_actual - deltaAnterior + deltaNuevo;
                        if (stockSimulado < 0)
                        {
                            MessageBox.Show("Stock insuficiente");
                            return;
                        }
                        productoAnterior.stock_actual = stockSimulado;
                        await productoService.UpdateAsync(productoAnterior);
                    }
                    else
                    {
                        if (productoAnterior != null && deltaAnterior != 0)
                        {
                            if (!AplicarDeltaAStock(productoAnterior, -deltaAnterior))
                            {
                                MessageBox.Show("No se puede modificar: el stock anterior quedaría negativo.");
                                return;
                            }
                            await productoService.UpdateAsync(productoAnterior);
                        }
                        if (!AplicarDeltaAStock(productoNuevo, deltaNuevo))
                        {
                            MessageBox.Show("Stock insuficiente");
                            if (productoAnterior != null && deltaAnterior != 0)
                            {
                                AplicarDeltaAStock(productoAnterior, deltaAnterior);
                                await productoService.UpdateAsync(productoAnterior);
                            }
                            return;
                        }
                        await productoService.UpdateAsync(productoNuevo);
                    }

                    response = await movimientoService.UpdateAsync(movimientoAGuardar);
                }
                else
                {
                    if (!AplicarDeltaAStock(productoNuevo, deltaNuevo))
                    {
                        MessageBox.Show("Stock insuficiente");
                        return;
                    }
                    await productoService.UpdateAsync(productoNuevo);
                    response = await movimientoService.AddAsync(movimientoAGuardar);
                }

                if (response)
                {
                    MessageBox.Show("Movimiento guardado correctamente");
                    movimientoModificado = null;
                    await ObtenemosLosMovimientos();
                    LimpiarCampos();
                    TabGeneral.SelectTab("TabListaMovimientos");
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
            TabGeneral.SelectTab("TabListaMovimientos");
            LimpiarCampos();
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (GridMovimientosLista.RowCount > 0 && GridMovimientosLista.SelectedRows.Count > 0)
            {
                movimientoModificado =
                    (Movimiento)GridMovimientosLista.SelectedRows[0].DataBoundItem;

                CbProductos.SelectedValue =
                    movimientoModificado.producto;

                CbMovimientos.Text =
                    movimientoModificado.tipo_movimiento;

                NumCantidad.Value =
                    movimientoModificado.cantidad;

                FechaMovimiento.Value =
                    movimientoModificado.fecha;

                TabGeneral.SelectTab("TabAgregarModificar");
            }
            else
            {
                MessageBox.Show(
                    "Seleccione un movimiento para modificar.");
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (movimiento == null) return;

            string filtro = TxtBuscar.Text.ToLowerInvariant();

            var movimientosFiltrados = movimiento
                .Where(m =>
                    (m.tipo_movimiento ?? "").ToLowerInvariant().Contains(filtro) ||
                    (m.NombreProducto ?? "").ToLowerInvariant().Contains(filtro))
                .ToList();

            GridMovimientosLista.DataSource = null;
            GridMovimientosLista.DataSource = movimientosFiltrados;
            ConfigurarGrillaMovimientos();
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            BtnBuscar.PerformClick(); // Simulamos un clic en el botón de búsqueda cada vez que el texto del campo de búsqueda cambie, para actualizar la grilla en tiempo real.
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close(); // Cerramos la ventana actual para salir de la aplicación.   
        }

    }

}