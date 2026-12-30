namespace BxnnyLocke
{
    partial class VistaRuleta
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
            divisorRuleta = new TableLayoutPanel();
            tablaResultados = new TableLayoutPanel();
            botonGirar = new Button();
            labelTiradas = new Label();
            labelResultadosTitulo = new Label();
            panelRuleta = new Panel();
            header = new Panel();
            labelHome = new Label();
            panelResultados = new Panel();
            content.SuspendLayout();
            divisorRuleta.SuspendLayout();
            tablaResultados.SuspendLayout();
            header.SuspendLayout();
            SuspendLayout();
            // 
            // content
            // 
            content.Controls.Add(divisorRuleta);
            content.Dock = DockStyle.Fill;
            content.Location = new Point(0, 69);
            content.Name = "content";
            content.Size = new Size(590, 531);
            content.TabIndex = 1;
            // 
            // divisorRuleta
            // 
            divisorRuleta.ColumnCount = 1;
            divisorRuleta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            divisorRuleta.Controls.Add(tablaResultados, 0, 1);
            divisorRuleta.Controls.Add(panelRuleta, 0, 0);
            divisorRuleta.Dock = DockStyle.Fill;
            divisorRuleta.Location = new Point(0, 0);
            divisorRuleta.Name = "divisorRuleta";
            divisorRuleta.RowCount = 2;
            divisorRuleta.RowStyles.Add(new RowStyle(SizeType.Percent, 64.21845F));
            divisorRuleta.RowStyles.Add(new RowStyle(SizeType.Percent, 35.7815437F));
            divisorRuleta.Size = new Size(590, 531);
            divisorRuleta.TabIndex = 1;
            // 
            // tablaResultados
            // 
            tablaResultados.ColumnCount = 2;
            tablaResultados.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tablaResultados.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 433F));
            tablaResultados.Controls.Add(botonGirar, 0, 0);
            tablaResultados.Controls.Add(labelTiradas, 0, 1);
            tablaResultados.Controls.Add(labelResultadosTitulo, 1, 0);
            tablaResultados.Controls.Add(panelResultados, 1, 1);
            tablaResultados.Dock = DockStyle.Fill;
            tablaResultados.Location = new Point(3, 344);
            tablaResultados.Name = "tablaResultados";
            tablaResultados.RowCount = 2;
            tablaResultados.RowStyles.Add(new RowStyle(SizeType.Percent, 36.95652F));
            tablaResultados.RowStyles.Add(new RowStyle(SizeType.Percent, 63.04348F));
            tablaResultados.Size = new Size(584, 184);
            tablaResultados.TabIndex = 1;
            // 
            // botonGirar
            // 
            botonGirar.Location = new Point(3, 3);
            botonGirar.Name = "botonGirar";
            botonGirar.Size = new Size(144, 61);
            botonGirar.TabIndex = 0;
            botonGirar.Text = "GIRAR RULETA";
            botonGirar.UseVisualStyleBackColor = true;
            botonGirar.Click += botonGirar_Click;
            // 
            // labelTiradas
            // 
            labelTiradas.AutoSize = true;
            labelTiradas.Dock = DockStyle.Fill;
            labelTiradas.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTiradas.ForeColor = Color.White;
            labelTiradas.Location = new Point(3, 67);
            labelTiradas.Name = "labelTiradas";
            labelTiradas.Size = new Size(145, 117);
            labelTiradas.TabIndex = 1;
            labelTiradas.Text = "Tiradas: ";
            // 
            // labelResultadosTitulo
            // 
            labelResultadosTitulo.AutoSize = true;
            labelResultadosTitulo.Dock = DockStyle.Fill;
            labelResultadosTitulo.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelResultadosTitulo.ForeColor = Color.White;
            labelResultadosTitulo.Location = new Point(154, 0);
            labelResultadosTitulo.Name = "labelResultadosTitulo";
            labelResultadosTitulo.Size = new Size(427, 67);
            labelResultadosTitulo.TabIndex = 0;
            labelResultadosTitulo.Text = "RESULTADOS:";
            // 
            // panelRuleta
            // 
            panelRuleta.Dock = DockStyle.Fill;
            panelRuleta.Location = new Point(3, 3);
            panelRuleta.Name = "panelRuleta";
            panelRuleta.Size = new Size(584, 335);
            panelRuleta.TabIndex = 0;
            // 
            // header
            // 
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
            labelHome.Size = new Size(164, 54);
            labelHome.TabIndex = 5;
            labelHome.Text = "RULETA";
            // 
            // panelResultados
            // 
            panelResultados.Dock = DockStyle.Fill;
            panelResultados.Location = new Point(154, 70);
            panelResultados.Name = "panelResultados";
            panelResultados.Size = new Size(427, 111);
            panelResultados.TabIndex = 2;
            // 
            // VistaRuleta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(content);
            Controls.Add(header);
            Name = "VistaRuleta";
            Size = new Size(590, 600);
            content.ResumeLayout(false);
            divisorRuleta.ResumeLayout(false);
            tablaResultados.ResumeLayout(false);
            tablaResultados.PerformLayout();
            header.ResumeLayout(false);
            header.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel content;
        private Panel header;
        private Label labelHome;
        private TableLayoutPanel divisorRuleta;
        private Panel panelRuleta;
        private TableLayoutPanel tablaResultados;
        private Button botonGirar;
        private Label labelTiradas;
        private Label labelResultadosTitulo;
        private Panel panelResultados;
    }
}
