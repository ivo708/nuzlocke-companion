namespace BxnnyLocke
{
    partial class VistaMiscelanea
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
            botonCaramelos = new Button();
            botonShinyCharm = new Button();
            botonRewards = new Button();
            botonDebugTiradas = new Button();
            botonDebugRoles = new Button();
            botonPocionesLiga2 = new Button();
            botonPocionesLiga = new Button();
            botonPocionesMedalla8 = new Button();
            botonEscamas = new Button();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            header = new Panel();
            labelHome = new Label();
            botonResetRol = new Button();
            content.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            header.SuspendLayout();
            SuspendLayout();
            // 
            // content
            // 
            content.Controls.Add(tableLayoutPanel1);
            content.Controls.Add(pictureBox2);
            content.Controls.Add(pictureBox3);
            content.Controls.Add(pictureBox1);
            content.Dock = DockStyle.Fill;
            content.Location = new Point(0, 69);
            content.Name = "content";
            content.Padding = new Padding(15);
            content.Size = new Size(590, 531);
            content.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(botonResetRol, 1, 2);
            tableLayoutPanel1.Controls.Add(botonCaramelos, 2, 0);
            tableLayoutPanel1.Controls.Add(botonShinyCharm, 0, 0);
            tableLayoutPanel1.Controls.Add(botonRewards, 1, 0);
            tableLayoutPanel1.Controls.Add(botonDebugTiradas, 0, 3);
            tableLayoutPanel1.Controls.Add(botonDebugRoles, 1, 3);
            tableLayoutPanel1.Controls.Add(botonPocionesLiga2, 2, 1);
            tableLayoutPanel1.Controls.Add(botonPocionesLiga, 1, 1);
            tableLayoutPanel1.Controls.Add(botonPocionesMedalla8, 0, 1);
            tableLayoutPanel1.Controls.Add(botonEscamas, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(15, 15);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50.31847F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 49.68153F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 91F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tableLayoutPanel1.Size = new Size(560, 334);
            tableLayoutPanel1.TabIndex = 7;
            // 
            // botonCaramelos
            // 
            botonCaramelos.Dock = DockStyle.Top;
            botonCaramelos.Location = new Point(375, 3);
            botonCaramelos.Name = "botonCaramelos";
            botonCaramelos.Size = new Size(182, 75);
            botonCaramelos.TabIndex = 8;
            botonCaramelos.Text = "Obtener Carameloraros";
            botonCaramelos.UseVisualStyleBackColor = true;
            botonCaramelos.Click += botonCaramelos_Click;
            // 
            // botonShinyCharm
            // 
            botonShinyCharm.Dock = DockStyle.Top;
            botonShinyCharm.Location = new Point(3, 3);
            botonShinyCharm.Name = "botonShinyCharm";
            botonShinyCharm.Size = new Size(180, 75);
            botonShinyCharm.TabIndex = 6;
            botonShinyCharm.Text = "Obtener Shiny Charm";
            botonShinyCharm.UseVisualStyleBackColor = true;
            botonShinyCharm.Click += botonShinyCharm_Click;
            // 
            // botonRewards
            // 
            botonRewards.Location = new Point(189, 3);
            botonRewards.Name = "botonRewards";
            botonRewards.Size = new Size(180, 75);
            botonRewards.TabIndex = 13;
            botonRewards.Text = "Recibir Recompensas";
            botonRewards.UseVisualStyleBackColor = true;
            botonRewards.Click += botonRewards_Click;
            // 
            // botonDebugTiradas
            // 
            botonDebugTiradas.Location = new Point(3, 284);
            botonDebugTiradas.Name = "botonDebugTiradas";
            botonDebugTiradas.Size = new Size(180, 47);
            botonDebugTiradas.TabIndex = 11;
            botonDebugTiradas.Text = "tiradas++";
            botonDebugTiradas.UseVisualStyleBackColor = true;
            botonDebugTiradas.Click += botonDebugTiradas_Click;
            // 
            // botonDebugRoles
            // 
            botonDebugRoles.Location = new Point(189, 284);
            botonDebugRoles.Name = "botonDebugRoles";
            botonDebugRoles.Size = new Size(180, 47);
            botonDebugRoles.TabIndex = 12;
            botonDebugRoles.Text = "rol++";
            botonDebugRoles.UseVisualStyleBackColor = true;
            botonDebugRoles.Click += botonDebugRoles_Click;
            // 
            // botonPocionesLiga2
            // 
            botonPocionesLiga2.Location = new Point(375, 99);
            botonPocionesLiga2.Name = "botonPocionesLiga2";
            botonPocionesLiga2.Size = new Size(180, 75);
            botonPocionesLiga2.TabIndex = 14;
            botonPocionesLiga2.Text = "Obtener set Curacion\r\n(Hacen falta 1 alto mando)";
            botonPocionesLiga2.UseVisualStyleBackColor = true;
            botonPocionesLiga2.Click += botonPocionesLiga2_Click;
            // 
            // botonPocionesLiga
            // 
            botonPocionesLiga.Location = new Point(189, 99);
            botonPocionesLiga.Name = "botonPocionesLiga";
            botonPocionesLiga.Size = new Size(180, 75);
            botonPocionesLiga.TabIndex = 10;
            botonPocionesLiga.Text = "Obtener set Curacion\r\n(Hacen falta 12 medallas)";
            botonPocionesLiga.UseVisualStyleBackColor = true;
            botonPocionesLiga.Click += botonPocionesLiga_Click;
            // 
            // botonPocionesMedalla8
            // 
            botonPocionesMedalla8.Location = new Point(3, 99);
            botonPocionesMedalla8.Name = "botonPocionesMedalla8";
            botonPocionesMedalla8.Size = new Size(180, 75);
            botonPocionesMedalla8.TabIndex = 15;
            botonPocionesMedalla8.Text = "Obtener set Curacion\r\n(Hacen falta 8 medallas)";
            botonPocionesMedalla8.UseVisualStyleBackColor = true;
            botonPocionesMedalla8.Click += botonPocionesMedalla8_Click;
            // 
            // botonEscamas
            // 
            botonEscamas.Location = new Point(3, 193);
            botonEscamas.Name = "botonEscamas";
            botonEscamas.Size = new Size(180, 75);
            botonEscamas.TabIndex = 9;
            botonEscamas.Text = "Obtener Escamas Corazón";
            botonEscamas.UseVisualStyleBackColor = true;
            botonEscamas.Click += botonEscamas_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.electivireGif;
            pictureBox2.Location = new Point(15, 366);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(159, 121);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 12;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Anchor = AnchorStyles.Top;
            pictureBox3.Image = Properties.Resources.piplupGif;
            pictureBox3.Location = new Point(232, 366);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(141, 121);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 11;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.turtwigAA;
            pictureBox1.Location = new Point(443, 366);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(129, 121);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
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
            header.TabIndex = 13;
            // 
            // labelHome
            // 
            labelHome.Anchor = AnchorStyles.Left;
            labelHome.AutoSize = true;
            labelHome.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold | FontStyle.Italic);
            labelHome.ForeColor = SystemColors.ControlLightLight;
            labelHome.Location = new Point(23, 8);
            labelHome.Name = "labelHome";
            labelHome.Size = new Size(261, 54);
            labelHome.TabIndex = 5;
            labelHome.Text = "MISCELANEA";
            // 
            // botonResetRol
            // 
            botonResetRol.Location = new Point(189, 193);
            botonResetRol.Name = "botonResetRol";
            botonResetRol.Size = new Size(180, 75);
            botonResetRol.TabIndex = 16;
            botonResetRol.Text = "RESET ROL";
            botonResetRol.UseVisualStyleBackColor = true;
            botonResetRol.Click += botonResetRol_Click;
            // 
            // VistaMiscelanea
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(content);
            Controls.Add(header);
            Name = "VistaMiscelanea";
            Size = new Size(590, 600);
            content.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            header.ResumeLayout(false);
            header.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel content;
        private Button botonShinyCharm;
        private TableLayoutPanel tableLayoutPanel1;
        private Button botonCaramelos;
        private Button botonPocionesLiga;
        private Button botonEscamas;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Panel header;
        private Label labelHome;
        private Button botonDebugTiradas;
        private Button botonDebugRoles;
        private Button botonRewards;
        private Button botonPocionesLiga2;
        private Button botonPocionesMedalla8;
        private Button botonResetRol;
    }
}
