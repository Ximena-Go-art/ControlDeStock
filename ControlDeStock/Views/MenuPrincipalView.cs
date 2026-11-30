using ControlDeStock.Views;

namespace ControlDeStock
{
    public partial class MenuPrincipalView : Form
    {
        public MenuPrincipalView()
        {
            InitializeComponent();
        }

        private void SubMenuSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SubManuProductos_Click(object sender, EventArgs e)
        {
            var listProductosView = new ListProductosView();
            listProductosView.ShowDialog(this);

        }

        private void SubMenuMovimientos_Click(object sender, EventArgs e)
        {
            var listaMovimientosView = new ListaMovimientosView();
            listaMovimientosView.ShowDialog(this);
        }
    }
}
