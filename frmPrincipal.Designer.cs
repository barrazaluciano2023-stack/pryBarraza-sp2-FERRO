namespace pryBarraza_sp2_FERRO
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            nudCantDias = new NumericUpDown();
            rtbResultados = new RichTextBox();
            btnCalcular = new Button();
            btnCancelar = new Button();
            nudDistancia = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudCantDias).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDistancia).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F);
            label1.Location = new Point(129, 63);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 0;
            label1.Text = "Distancia ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F);
            label2.Location = new Point(129, 120);
            label2.Name = "label2";
            label2.Size = new Size(154, 20);
            label2.TabIndex = 1;
            label2.Text = "C/ Dias de Hospedaje";
            // 
            // nudCantDias
            // 
            nudCantDias.Enabled = false;
            nudCantDias.Location = new Point(308, 117);
            nudCantDias.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            nudCantDias.Name = "nudCantDias";
            nudCantDias.Size = new Size(120, 23);
            nudCantDias.TabIndex = 3;
            nudCantDias.Click += nudCantDias_Click;
            // 
            // rtbResultados
            // 
            rtbResultados.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbResultados.Location = new Point(129, 189);
            rtbResultados.Name = "rtbResultados";
            rtbResultados.Size = new Size(299, 96);
            rtbResultados.TabIndex = 4;
            rtbResultados.Text = "";
            // 
            // btnCalcular
            // 
            btnCalcular.Enabled = false;
            btnCalcular.Location = new Point(302, 308);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(126, 23);
            btnCalcular.TabIndex = 5;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(129, 308);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(126, 23);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // nudDistancia
            // 
            nudDistancia.Location = new Point(308, 65);
            nudDistancia.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudDistancia.Name = "nudDistancia";
            nudDistancia.Size = new Size(120, 23);
            nudDistancia.TabIndex = 7;
            nudDistancia.Click += nudDistancia_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(579, 450);
            Controls.Add(nudDistancia);
            Controls.Add(btnCancelar);
            Controls.Add(btnCalcular);
            Controls.Add(rtbResultados);
            Controls.Add(nudCantDias);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmPrincipal";
            Text = "Precio Boletos";
            Load += frmPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)nudCantDias).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDistancia).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private NumericUpDown nudCantDias;
        private RichTextBox rtbResultados;
        private Button btnCalcular;
        private Button btnCancelar;
        private NumericUpDown nudDistancia;
    }
}