namespace _3NLIDTS_JonathanGamboa_03C
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblC = new System.Windows.Forms.Label();
            this.lblF = new System.Windows.Forms.Label();
            this.lblK = new System.Windows.Forms.Label();
            this.txtCelsius = new System.Windows.Forms.TextBox();
            this.txtFahrenheit = new System.Windows.Forms.TextBox();
            this.txtKelvin = new System.Windows.Forms.TextBox();
            this.btnConvertir = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnCopiarC = new System.Windows.Forms.Button();
            this.btnCopiarF = new System.Windows.Forms.Button();
            this.btnCopiarK = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblC
            // 
            this.lblC.AutoSize = true;
            this.lblC.Location = new System.Drawing.Point(25, 30);
            this.lblC.Text = "Celsius (°C):";
            // 
            // lblF
            // 
            this.lblF.AutoSize = true;
            this.lblF.Location = new System.Drawing.Point(25, 70);
            this.lblF.Text = "Fahrenheit (°F):";
            // 
            // lblK
            // 
            this.lblK.AutoSize = true;
            this.lblK.Location = new System.Drawing.Point(25, 110);
            this.lblK.Text = "Kelvin (K):";
            // 
            // txtCelsius
            // 
            this.txtCelsius.Location = new System.Drawing.Point(120, 27);
            this.txtCelsius.Width = 120;
            // 
            // txtFahrenheit
            // 
            this.txtFahrenheit.Location = new System.Drawing.Point(120, 67);
            this.txtFahrenheit.Width = 120;
            // 
            // txtKelvin
            // 
            this.txtKelvin.Location = new System.Drawing.Point(120, 107);
            this.txtKelvin.Width = 120;
            // 
            // btnCopiarC
            // 
            this.btnCopiarC.Text = "Copiar";
            this.btnCopiarC.Location = new System.Drawing.Point(250, 25);
            this.btnCopiarC.Click += new System.EventHandler(this.btnCopiarC_Click);
            // 
            // btnCopiarF
            // 
            this.btnCopiarF.Text = "Copiar";
            this.btnCopiarF.Location = new System.Drawing.Point(250, 65);
            this.btnCopiarF.Click += new System.EventHandler(this.btnCopiarF_Click);
            // 
            // btnCopiarK
            // 
            this.btnCopiarK.Text = "Copiar";
            this.btnCopiarK.Location = new System.Drawing.Point(250, 105);
            this.btnCopiarK.Click += new System.EventHandler(this.btnCopiarK_Click);
            // 
            // btnConvertir
            // 
            this.btnConvertir.Text = "Convertir";
            this.btnConvertir.Location = new System.Drawing.Point(25, 160);
            this.btnConvertir.Click += new System.EventHandler(this.btnConvertir_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Location = new System.Drawing.Point(130, 160);
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Text = "Salir";
            this.btnSalir.Location = new System.Drawing.Point(235, 160);
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(340, 220);
            this.Controls.Add(this.lblC);
            this.Controls.Add(this.lblF);
            this.Controls.Add(this.lblK);
            this.Controls.Add(this.txtCelsius);
            this.Controls.Add(this.txtFahrenheit);
            this.Controls.Add(this.txtKelvin);
            this.Controls.Add(this.btnCopiarC);
            this.Controls.Add(this.btnCopiarF);
            this.Controls.Add(this.btnCopiarK);
            this.Controls.Add(this.btnConvertir);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnSalir);
            this.Text = "Conversor de Temperatura";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblC;
        private System.Windows.Forms.Label lblF;
        private System.Windows.Forms.Label lblK;
        private System.Windows.Forms.TextBox txtCelsius;
        private System.Windows.Forms.TextBox txtFahrenheit;
        private System.Windows.Forms.TextBox txtKelvin;
        private System.Windows.Forms.Button btnConvertir;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnCopiarC;
        private System.Windows.Forms.Button btnCopiarF;
        private System.Windows.Forms.Button btnCopiarK;
    }
}
