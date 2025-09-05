namespace Tarea_de_Campo_02
{
    partial class PrincipalFrm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnProblema01 = new System.Windows.Forms.Button();
            this.btnProblema02 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(100, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Problema 01:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(100, 181);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(195, 32);
            this.label2.TabIndex = 1;
            this.label2.Text = "Problema 02:";
            // 
            // btnProblema01
            // 
            this.btnProblema01.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProblema01.Location = new System.Drawing.Point(334, 90);
            this.btnProblema01.Name = "btnProblema01";
            this.btnProblema01.Size = new System.Drawing.Size(255, 48);
            this.btnProblema01.TabIndex = 2;
            this.btnProblema01.Text = "PROBLEMA 01";
            this.btnProblema01.UseVisualStyleBackColor = true;
            this.btnProblema01.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnProblema02
            // 
            this.btnProblema02.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProblema02.Location = new System.Drawing.Point(334, 174);
            this.btnProblema02.Name = "btnProblema02";
            this.btnProblema02.Size = new System.Drawing.Size(255, 48);
            this.btnProblema02.TabIndex = 3;
            this.btnProblema02.Text = "PROBLEMA 02";
            this.btnProblema02.UseVisualStyleBackColor = true;
            this.btnProblema02.Click += new System.EventHandler(this.btnProblema02_Click);
            // 
            // PrincipalFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gold;
            this.ClientSize = new System.Drawing.Size(772, 302);
            this.Controls.Add(this.btnProblema02);
            this.Controls.Add(this.btnProblema01);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "PrincipalFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PANEL PRINCIPAL";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnProblema01;
        private System.Windows.Forms.Button btnProblema02;
    }
}