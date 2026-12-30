namespace BxnnyLocke
{
    partial class VistaTienda
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            content = new Panel();
            tablaTienda = new TableLayoutPanel();
            header = new Panel();
            labelHome = new Label();
            content.SuspendLayout();
            header.SuspendLayout();
            SuspendLayout();
            // 
            // content
            // 
            content.AutoScroll = true;
            content.Controls.Add(tablaTienda);
            content.Dock = DockStyle.Fill;
            content.Location = new Point(0, 69);
            content.Name = "content";
            content.Padding = new Padding(0, 3, 3, 3);
            content.Size = new Size(590, 531);
            content.TabIndex = 1;
            content.Paint += content_Paint;
            // 
            // tablaTienda
            // 
            tablaTienda.AutoSize = true;
            tablaTienda.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tablaTienda.ColumnCount = 6;
            tablaTienda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tablaTienda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tablaTienda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tablaTienda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tablaTienda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tablaTienda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tablaTienda.Dock = DockStyle.Top;
            tablaTienda.Location = new Point(0, 3);
            tablaTienda.Name = "tablaTienda";
            tablaTienda.RowCount = 1;
            tablaTienda.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            tablaTienda.Size = new Size(587, 152);
            tablaTienda.TabIndex = 0;
            // 
            // header
            // 
            header.BackColor = Color.Transparent;
            header.Controls.Add(labelHome);
            header.Dock = DockStyle.Top;
            header.Location = new Point(0, 0);
            header.Name = "header";
            header.Padding = new Padding(20, 20, 20, 30);
            header.Size = new Size(590, 69);
            header.TabIndex = 5;
            // 
            // labelHome
            // 
            labelHome.Anchor = AnchorStyles.Left;
            labelHome.AutoSize = true;
            labelHome.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold | FontStyle.Italic);
            labelHome.ForeColor = SystemColors.ControlLightLight;
            labelHome.Location = new Point(23, 8);
            labelHome.Name = "labelHome";
            labelHome.Size = new Size(165, 54);
            labelHome.TabIndex = 5;
            labelHome.Text = "TIENDA";
            // 
            // VistaTienda
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(content);
            Controls.Add(header);
            Name = "VistaTienda";
            Size = new Size(590, 600);
            content.ResumeLayout(false);
            content.PerformLayout();
            header.ResumeLayout(false);
            header.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel content;
        private TableLayoutPanel tablaTienda;
        private Panel header;
        private Label labelHome;
    }
}
