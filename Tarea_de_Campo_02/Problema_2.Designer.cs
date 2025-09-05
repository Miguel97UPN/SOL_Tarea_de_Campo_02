namespace Tarea_de_Campo_02
{
    partial class Problema_2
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
            this.lblImporte = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.cmbChocolates = new System.Windows.Forms.ComboBox();
            this.lblTitulo_Problema01 = new System.Windows.Forms.Label();
            this.numUpDownCantidad = new System.Windows.Forms.NumericUpDown();
            this.lblTotalPago = new System.Windows.Forms.Label();
            this.lblCaramelos = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDownCantidad)).BeginInit();
            this.SuspendLayout();
            // 
            // lblImporte
            // 
            this.lblImporte.AutoSize = true;
            this.lblImporte.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte.Location = new System.Drawing.Point(123, 461);
            this.lblImporte.Name = "lblImporte";
            this.lblImporte.Size = new System.Drawing.Size(0, 37);
            this.lblImporte.TabIndex = 17;
            // 
            // lblDescuento
            // 
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescuento.Location = new System.Drawing.Point(133, 532);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(0, 37);
            this.lblDescuento.TabIndex = 16;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 398);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(263, 37);
            this.label3.TabIndex = 15;
            this.label3.Text = "RESULTADOS: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(28, 226);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(486, 37);
            this.label2.TabIndex = 14;
            this.label2.Text = "Ingrese la cantidad de chocolate:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(228, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(286, 37);
            this.label1.TabIndex = 13;
            this.label1.Text = "Tipo de Chocolate:";
            // 
            // btnCalcular
            // 
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.Location = new System.Drawing.Point(356, 318);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(247, 48);
            this.btnCalcular.TabIndex = 12;
            this.btnCalcular.Text = "CALCULAR";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // cmbChocolates
            // 
            this.cmbChocolates.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbChocolates.FormattingEnabled = true;
            this.cmbChocolates.Items.AddRange(new object[] {
            "Primor",
            "Dulzura",
            "Tentación",
            "Explosión"});
            this.cmbChocolates.Location = new System.Drawing.Point(527, 149);
            this.cmbChocolates.Name = "cmbChocolates";
            this.cmbChocolates.Size = new System.Drawing.Size(219, 45);
            this.cmbChocolates.TabIndex = 10;
            // 
            // lblTitulo_Problema01
            // 
            this.lblTitulo_Problema01.AutoSize = true;
            this.lblTitulo_Problema01.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo_Problema01.Location = new System.Drawing.Point(107, 38);
            this.lblTitulo_Problema01.Name = "lblTitulo_Problema01";
            this.lblTitulo_Problema01.Size = new System.Drawing.Size(759, 40);
            this.lblTitulo_Problema01.TabIndex = 9;
            this.lblTitulo_Problema01.Text = "Problema 2: Cálculo de compra de dulcería.";
            this.lblTitulo_Problema01.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // numUpDownCantidad
            // 
            this.numUpDownCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numUpDownCantidad.Location = new System.Drawing.Point(527, 224);
            this.numUpDownCantidad.Name = "numUpDownCantidad";
            this.numUpDownCantidad.Size = new System.Drawing.Size(120, 44);
            this.numUpDownCantidad.TabIndex = 18;
            // 
            // lblTotalPago
            // 
            this.lblTotalPago.AutoSize = true;
            this.lblTotalPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPago.Location = new System.Drawing.Point(571, 449);
            this.lblTotalPago.Name = "lblTotalPago";
            this.lblTotalPago.Size = new System.Drawing.Size(0, 37);
            this.lblTotalPago.TabIndex = 20;
            // 
            // lblCaramelos
            // 
            this.lblCaramelos.AutoSize = true;
            this.lblCaramelos.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCaramelos.Location = new System.Drawing.Point(581, 520);
            this.lblCaramelos.Name = "lblCaramelos";
            this.lblCaramelos.Size = new System.Drawing.Size(0, 37);
            this.lblCaramelos.TabIndex = 19;
            // 
            // Problema_2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gold;
            this.ClientSize = new System.Drawing.Size(994, 614);
            this.Controls.Add(this.lblTotalPago);
            this.Controls.Add(this.lblCaramelos);
            this.Controls.Add(this.numUpDownCantidad);
            this.Controls.Add(this.lblImporte);
            this.Controls.Add(this.lblDescuento);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.cmbChocolates);
            this.Controls.Add(this.lblTitulo_Problema01);
            this.Name = "Problema_2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Problema_2";
            ((System.ComponentModel.ISupportInitialize)(this.numUpDownCantidad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblImporte;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.ComboBox cmbChocolates;
        private System.Windows.Forms.Label lblTitulo_Problema01;
        private System.Windows.Forms.NumericUpDown numUpDownCantidad;
        private System.Windows.Forms.Label lblTotalPago;
        private System.Windows.Forms.Label lblCaramelos;
    }
}