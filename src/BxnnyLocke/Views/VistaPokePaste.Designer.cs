namespace BxnnyLocke
{
    partial class VistaPokePaste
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
            tableLayoutPanel1 = new TableLayoutPanel();
            PokePaste = new TextBox();
            Copiar = new Button();
            header = new Panel();
            labelHome = new Label();
            content.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            header.SuspendLayout();
            SuspendLayout();
            // 
            // content
            // 
            content.Controls.Add(tableLayoutPanel1);
            content.Dock = DockStyle.Fill;
            content.Location = new Point(0, 69);
            content.Name = "content";
            content.Padding = new Padding(15);
            content.Size = new Size(590, 531);
            content.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(PokePaste, 0, 0);
            tableLayoutPanel1.Controls.Add(Copiar, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(15, 15);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 92.81437F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.185629F));
            tableLayoutPanel1.Size = new Size(560, 501);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // PokePaste
            // 
            PokePaste.BackColor = Color.FromArgb(35, 45, 55);
            PokePaste.Dock = DockStyle.Fill;
            PokePaste.ForeColor = Color.White;
            PokePaste.Location = new Point(3, 3);
            PokePaste.Multiline = true;
            PokePaste.Name = "PokePaste";
            PokePaste.ReadOnly = true;
            PokePaste.ScrollBars = ScrollBars.Vertical;
            PokePaste.Size = new Size(554, 459);
            PokePaste.TabIndex = 0;
            // 
            // Copiar
            // 
            Copiar.Dock = DockStyle.Fill;
            Copiar.Location = new Point(3, 468);
            Copiar.Name = "Copiar";
            Copiar.Size = new Size(554, 30);
            Copiar.TabIndex = 1;
            Copiar.Text = "Copiar al portapapeles";
            Copiar.UseVisualStyleBackColor = true;
            Copiar.Click += Copiar_Click;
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
            header.TabIndex = 14;
            // 
            // labelHome
            // 
            labelHome.Anchor = AnchorStyles.Left;
            labelHome.AutoSize = true;
            labelHome.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold | FontStyle.Italic);
            labelHome.ForeColor = SystemColors.ControlLightLight;
            labelHome.Location = new Point(23, 8);
            labelHome.Name = "labelHome";
            labelHome.Size = new Size(249, 54);
            labelHome.TabIndex = 5;
            labelHome.Text = "POKE PASTE";
            // 
            // VistaPokePaste
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(content);
            Controls.Add(header);
            Name = "VistaPokePaste";
            Size = new Size(590, 600);
            content.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            header.ResumeLayout(false);
            header.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel content;
        private TextBox PokePaste;
        private TableLayoutPanel tableLayoutPanel1;
        private Button Copiar;
        private Panel header;
        private Label labelHome;
    }
}
