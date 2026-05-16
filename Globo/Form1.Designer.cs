namespace Globo
{
    partial class Form1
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.DGVPLCs = new System.Windows.Forms.DataGridView();
            this.PNGeneral = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.PNDVG = new System.Windows.Forms.Panel();
            this.PNNavbar = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.PNLogo = new System.Windows.Forms.Panel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.DGVPLCs)).BeginInit();
            this.PNGeneral.SuspendLayout();
            this.PNDVG.SuspendLayout();
            this.PNNavbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // DGVPLCs
            // 
            this.DGVPLCs.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.DGVPLCs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVPLCs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGVPLCs.Location = new System.Drawing.Point(11, 10);
            this.DGVPLCs.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DGVPLCs.Name = "DGVPLCs";
            this.DGVPLCs.RowHeadersWidth = 51;
            this.DGVPLCs.RowTemplate.Height = 24;
            this.DGVPLCs.Size = new System.Drawing.Size(499, 379);
            this.DGVPLCs.TabIndex = 0;
            // 
            // PNGeneral
            // 
            this.PNGeneral.BackColor = System.Drawing.Color.Transparent;
            this.PNGeneral.Controls.Add(this.button2);
            this.PNGeneral.Controls.Add(this.PNDVG);
            this.PNGeneral.Controls.Add(this.PNNavbar);
            this.PNGeneral.Controls.Add(this.PNLogo);
            this.PNGeneral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PNGeneral.Location = new System.Drawing.Point(11, 10);
            this.PNGeneral.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.PNGeneral.Name = "PNGeneral";
            this.PNGeneral.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.PNGeneral.Size = new System.Drawing.Size(826, 480);
            this.PNGeneral.TabIndex = 1;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("MS Reference Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Image = global::Globo.Properties.Resources._11_104884;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.Location = new System.Drawing.Point(593, 121);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(181, 92);
            this.button2.TabIndex = 4;
            this.button2.Text = "Ver Datos";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // PNDVG
            // 
            this.PNDVG.Controls.Add(this.DGVPLCs);
            this.PNDVG.Location = new System.Drawing.Point(11, 68);
            this.PNDVG.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.PNDVG.Name = "PNDVG";
            this.PNDVG.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.PNDVG.Size = new System.Drawing.Size(521, 399);
            this.PNDVG.TabIndex = 3;
            // 
            // PNNavbar
            // 
            this.PNNavbar.Controls.Add(this.button1);
            this.PNNavbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.PNNavbar.Location = new System.Drawing.Point(11, 10);
            this.PNNavbar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.PNNavbar.Name = "PNNavbar";
            this.PNNavbar.Size = new System.Drawing.Size(804, 90);
            this.PNNavbar.TabIndex = 1;
            this.PNNavbar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PNNavbar_MouseDown);
            this.PNNavbar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PNNavbar_MouseMove);
            this.PNNavbar.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PNNavbar_MouseUp);
            // 
            // button1
            // 
            this.button1.BackgroundImage = global::Globo.Properties.Resources.cancelar;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.Dock = System.Windows.Forms.DockStyle.Right;
            this.button1.Location = new System.Drawing.Point(705, 0);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(99, 90);
            this.button1.TabIndex = 0;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // PNLogo
            // 
            this.PNLogo.BackColor = System.Drawing.Color.Transparent;
            this.PNLogo.BackgroundImage = global::Globo.Properties.Resources.El_Globo_Logo;
            this.PNLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PNLogo.Location = new System.Drawing.Point(531, 218);
            this.PNLogo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.PNLogo.Name = "PNLogo";
            this.PNLogo.Size = new System.Drawing.Size(288, 230);
            this.PNLogo.TabIndex = 2;
            // 
            // timer1
            // 
            this.timer1.Interval = 5000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(54)))), ((int)(((byte)(78)))));
            this.ClientSize = new System.Drawing.Size(848, 500);
            this.ControlBox = false;
            this.Controls.Add(this.PNGeneral);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Shown += new System.EventHandler(this.Form1_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.DGVPLCs)).EndInit();
            this.PNGeneral.ResumeLayout(false);
            this.PNDVG.ResumeLayout(false);
            this.PNNavbar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DGVPLCs;
        private System.Windows.Forms.Panel PNGeneral;
        private System.Windows.Forms.Panel PNNavbar;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel PNLogo;
        private System.Windows.Forms.Panel PNDVG;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Timer timer1;
    }
}

