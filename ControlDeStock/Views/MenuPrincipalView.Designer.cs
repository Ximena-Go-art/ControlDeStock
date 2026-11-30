namespace ControlDeStock
{
    partial class MenuPrincipalView
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            gestionToolStripMenuItem = new ToolStripMenuItem();
            SubManuProductos = new ToolStripMenuItem();
            SubMenuMovimientos = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            SubMenuSalir = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.DeepSkyBlue;
            menuStrip1.Items.AddRange(new ToolStripItem[] { gestionToolStripMenuItem, salirToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(560, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // gestionToolStripMenuItem
            // 
            gestionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { SubManuProductos, SubMenuMovimientos });
            gestionToolStripMenuItem.Name = "gestionToolStripMenuItem";
            gestionToolStripMenuItem.Size = new Size(59, 20);
            gestionToolStripMenuItem.Text = "Gestion";
            // 
            // SubManuProductos
            // 
            SubManuProductos.Name = "SubManuProductos";
            SubManuProductos.Size = new Size(144, 22);
            SubManuProductos.Text = "Productos";
            SubManuProductos.Click += SubManuProductos_Click;
            // 
            // SubMenuMovimientos
            // 
            SubMenuMovimientos.Name = "SubMenuMovimientos";
            SubMenuMovimientos.Size = new Size(144, 22);
            SubMenuMovimientos.Text = "Movimientos";
            SubMenuMovimientos.Click += SubMenuMovimientos_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { SubMenuSalir });
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(41, 20);
            salirToolStripMenuItem.Text = "Salir";
            // 
            // SubMenuSalir
            // 
            SubMenuSalir.Name = "SubMenuSalir";
            SubMenuSalir.Size = new Size(96, 22);
            SubMenuSalir.Text = "Salir";
            SubMenuSalir.Click += SubMenuSalir_Click;
            // 
            // MenuPrincipalView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.HotPink;
            ClientSize = new Size(560, 270);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2);
            Name = "MenuPrincipalView";
            Text = "Menu Principal";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem gestionToolStripMenuItem;
        private ToolStripMenuItem SubManuProductos;
        private ToolStripMenuItem SubMenuMovimientos;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem SubMenuSalir;
    }
}
