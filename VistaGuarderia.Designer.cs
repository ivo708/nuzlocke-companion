namespace BxnnyLocke
{
    partial class VistaGuarderia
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
            divisorGuarderia = new TableLayoutPanel();
            labelResultados = new TableLayoutPanel();
            botonGirar = new Button();
            labelTiradas = new Label();
            tablaResultados = new TableLayoutPanel();
            labelCantidad = new Label();
            pictureBoxHuevo = new PictureBox();
            labelResultadosTitulo = new Label();
            panelGuarderia = new Panel();
            comentario = new PictureBox();
            dittoSprite = new PictureBox();
            fondoGuarderia_front = new PictureBox();
            fondoGuarderia = new PictureBox();
            header = new Panel();
            labelHome = new Label();
            content.SuspendLayout();
            divisorGuarderia.SuspendLayout();
            labelResultados.SuspendLayout();
            tablaResultados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHuevo).BeginInit();
            panelGuarderia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)comentario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dittoSprite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fondoGuarderia_front).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fondoGuarderia).BeginInit();
            header.SuspendLayout();
            SuspendLayout();
            // 
            // content
            // 
            content.Controls.Add(divisorGuarderia);
            content.Dock = DockStyle.Fill;
            content.Location = new Point(0, 69);
            content.Name = "content";
            content.Size = new Size(590, 531);
            content.TabIndex = 1;
            // 
            // divisorGuarderia
            // 
            divisorGuarderia.ColumnCount = 1;
            divisorGuarderia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            divisorGuarderia.Controls.Add(labelResultados, 0, 1);
            divisorGuarderia.Controls.Add(panelGuarderia, 0, 0);
            divisorGuarderia.Dock = DockStyle.Fill;
            divisorGuarderia.Location = new Point(0, 0);
            divisorGuarderia.Name = "divisorGuarderia";
            divisorGuarderia.RowCount = 2;
            divisorGuarderia.RowStyles.Add(new RowStyle(SizeType.Percent, 64.21845F));
            divisorGuarderia.RowStyles.Add(new RowStyle(SizeType.Percent, 35.7815437F));
            divisorGuarderia.Size = new Size(590, 531);
            divisorGuarderia.TabIndex = 1;
            // 
            // labelResultados
            // 
            labelResultados.ColumnCount = 2;
            labelResultados.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            labelResultados.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 433F));
            labelResultados.Controls.Add(botonGirar, 0, 0);
            labelResultados.Controls.Add(labelTiradas, 0, 1);
            labelResultados.Controls.Add(tablaResultados, 1, 1);
            labelResultados.Controls.Add(labelResultadosTitulo, 1, 0);
            labelResultados.Dock = DockStyle.Fill;
            labelResultados.Location = new Point(3, 344);
            labelResultados.Name = "labelResultados";
            labelResultados.RowCount = 2;
            labelResultados.RowStyles.Add(new RowStyle(SizeType.Percent, 36.95652F));
            labelResultados.RowStyles.Add(new RowStyle(SizeType.Percent, 63.04348F));
            labelResultados.Size = new Size(584, 184);
            labelResultados.TabIndex = 0;
            // 
            // botonGirar
            // 
            botonGirar.Location = new Point(3, 3);
            botonGirar.Name = "botonGirar";
            botonGirar.Size = new Size(144, 61);
            botonGirar.TabIndex = 0;
            botonGirar.Text = "OBTENER HUEVOS";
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
            // tablaResultados
            // 
            tablaResultados.ColumnCount = 3;
            tablaResultados.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablaResultados.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tablaResultados.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 107F));
            tablaResultados.Controls.Add(labelCantidad, 0, 0);
            tablaResultados.Controls.Add(pictureBoxHuevo, 1, 0);
            tablaResultados.Dock = DockStyle.Fill;
            tablaResultados.Location = new Point(154, 70);
            tablaResultados.Name = "tablaResultados";
            tablaResultados.RowCount = 1;
            tablaResultados.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tablaResultados.Size = new Size(427, 111);
            tablaResultados.TabIndex = 4;
            // 
            // labelCantidad
            // 
            labelCantidad.AutoSize = true;
            labelCantidad.Dock = DockStyle.Fill;
            labelCantidad.Font = new Font("Segoe UI", 54.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCantidad.ForeColor = Color.White;
            labelCantidad.Location = new Point(3, 0);
            labelCantidad.Name = "labelCantidad";
            labelCantidad.Size = new Size(214, 111);
            labelCantidad.TabIndex = 0;
            labelCantidad.Text = "X0";
            labelCantidad.TextAlign = ContentAlignment.TopRight;
            // 
            // pictureBoxHuevo
            // 
            pictureBoxHuevo.Dock = DockStyle.Fill;
            pictureBoxHuevo.Location = new Point(223, 3);
            pictureBoxHuevo.Name = "pictureBoxHuevo";
            pictureBoxHuevo.Size = new Size(94, 105);
            pictureBoxHuevo.TabIndex = 1;
            pictureBoxHuevo.TabStop = false;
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
            // panelGuarderia
            // 
            panelGuarderia.Controls.Add(comentario);
            panelGuarderia.Controls.Add(dittoSprite);
            panelGuarderia.Controls.Add(fondoGuarderia_front);
            panelGuarderia.Controls.Add(fondoGuarderia);
            panelGuarderia.Dock = DockStyle.Fill;
            panelGuarderia.Location = new Point(0, 0);
            panelGuarderia.Margin = new Padding(0);
            panelGuarderia.Name = "panelGuarderia";
            panelGuarderia.Size = new Size(590, 341);
            panelGuarderia.TabIndex = 0;
            // 
            // comentario
            // 
            comentario.Location = new Point(358, 162);
            comentario.Name = "comentario";
            comentario.Size = new Size(37, 38);
            comentario.TabIndex = 3;
            comentario.TabStop = false;
            // 
            // dittoSprite
            // 
            dittoSprite.Location = new Point(328, 117);
            dittoSprite.Name = "dittoSprite";
            dittoSprite.Size = new Size(100, 50);
            dittoSprite.TabIndex = 2;
            dittoSprite.TabStop = false;
            // 
            // fondoGuarderia_front
            // 
            fondoGuarderia_front.Location = new Point(47, 126);
            fondoGuarderia_front.Name = "fondoGuarderia_front";
            fondoGuarderia_front.Size = new Size(100, 50);
            fondoGuarderia_front.TabIndex = 1;
            fondoGuarderia_front.TabStop = false;
            // 
            // fondoGuarderia
            // 
            fondoGuarderia.Location = new Point(206, 126);
            fondoGuarderia.Name = "fondoGuarderia";
            fondoGuarderia.Size = new Size(100, 50);
            fondoGuarderia.TabIndex = 0;
            fondoGuarderia.TabStop = false;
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
            labelHome.Size = new Size(243, 54);
            labelHome.TabIndex = 5;
            labelHome.Text = "GUARDERIA";
            // 
            // VistaGuarderia
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(content);
            Controls.Add(header);
            Name = "VistaGuarderia";
            Size = new Size(590, 600);
            content.ResumeLayout(false);
            divisorGuarderia.ResumeLayout(false);
            labelResultados.ResumeLayout(false);
            labelResultados.PerformLayout();
            tablaResultados.ResumeLayout(false);
            tablaResultados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHuevo).EndInit();
            panelGuarderia.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)comentario).EndInit();
            ((System.ComponentModel.ISupportInitialize)dittoSprite).EndInit();
            ((System.ComponentModel.ISupportInitialize)fondoGuarderia_front).EndInit();
            ((System.ComponentModel.ISupportInitialize)fondoGuarderia).EndInit();
            header.ResumeLayout(false);
            header.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel content;
        private Panel header;
        private Label labelHome;
        private TableLayoutPanel divisorGuarderia;
        private Panel panelGuarderia;
        private TableLayoutPanel labelResultados;
        private Label labelTiradas;
        private Label labelTituloResultados;
        private Button botonGirar;
        private PictureBox comentario;
        private PictureBox dittoSprite;
        private PictureBox fondoGuarderia_front;
        private PictureBox fondoGuarderia;
        private TableLayoutPanel tablaResultados;
        private Label labelCantidad;
        private PictureBox pictureBoxHuevo;
        private Label labelResultadosTitulo;
    }
}
