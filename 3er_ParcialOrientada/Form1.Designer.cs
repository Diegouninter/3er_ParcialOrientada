namespace _3er_ParcialOrientada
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
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txbEdad = new System.Windows.Forms.TextBox();
            this.rbMB = new System.Windows.Forms.RadioButton();
            this.rbME = new System.Windows.Forms.RadioButton();
            this.rbMP = new System.Windows.Forms.RadioButton();
            this.gbMembresías = new System.Windows.Forms.GroupBox();
            this.gbServicios = new System.Windows.Forms.GroupBox();
            this.cbS2G1 = new System.Windows.Forms.CheckBox();
            this.cbS1G1 = new System.Windows.Forms.CheckBox();
            this.cbS1G2 = new System.Windows.Forms.CheckBox();
            this.cbS2G2 = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.gbMembresías.SuspendLayout();
            this.gbServicios.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(29, 575);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(106, 36);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(313, 575);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(106, 36);
            this.btnEliminar.TabIndex = 1;
            this.btnEliminar.Text = "Limpiar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(127, 226);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Edad";
            // 
            // txbEdad
            // 
            this.txbEdad.Location = new System.Drawing.Point(185, 220);
            this.txbEdad.Name = "txbEdad";
            this.txbEdad.Size = new System.Drawing.Size(100, 26);
            this.txbEdad.TabIndex = 3;
            // 
            // rbMB
            // 
            this.rbMB.AutoSize = true;
            this.rbMB.Location = new System.Drawing.Point(15, 25);
            this.rbMB.Name = "rbMB";
            this.rbMB.Size = new System.Drawing.Size(222, 24);
            this.rbMB.TabIndex = 4;
            this.rbMB.TabStop = true;
            this.rbMB.Text = "Membresía Básica   ($300)";
            this.rbMB.UseVisualStyleBackColor = true;
            // 
            // rbME
            // 
            this.rbME.AutoSize = true;
            this.rbME.Location = new System.Drawing.Point(15, 55);
            this.rbME.Name = "rbME";
            this.rbME.Size = new System.Drawing.Size(235, 24);
            this.rbME.TabIndex = 5;
            this.rbME.TabStop = true;
            this.rbME.Text = "Membresía Estándar  ($500)";
            this.rbME.UseVisualStyleBackColor = true;
            // 
            // rbMP
            // 
            this.rbMP.AutoSize = true;
            this.rbMP.Location = new System.Drawing.Point(15, 94);
            this.rbMP.Name = "rbMP";
            this.rbMP.Size = new System.Drawing.Size(232, 24);
            this.rbMP.TabIndex = 6;
            this.rbMP.TabStop = true;
            this.rbMP.Text = "Membresía Premium  ($800)";
            this.rbMP.UseVisualStyleBackColor = true;
            // 
            // gbMembresías
            // 
            this.gbMembresías.Controls.Add(this.rbMB);
            this.gbMembresías.Controls.Add(this.rbMP);
            this.gbMembresías.Controls.Add(this.rbME);
            this.gbMembresías.Location = new System.Drawing.Point(12, 271);
            this.gbMembresías.Name = "gbMembresías";
            this.gbMembresías.Size = new System.Drawing.Size(333, 138);
            this.gbMembresías.TabIndex = 7;
            this.gbMembresías.TabStop = false;
            this.gbMembresías.Text = "Membresía";
            // 
            // gbServicios
            // 
            this.gbServicios.Controls.Add(this.cbS2G1);
            this.gbServicios.Controls.Add(this.cbS1G1);
            this.gbServicios.Location = new System.Drawing.Point(12, 424);
            this.gbServicios.Name = "gbServicios";
            this.gbServicios.Size = new System.Drawing.Size(237, 108);
            this.gbServicios.TabIndex = 8;
            this.gbServicios.TabStop = false;
            this.gbServicios.Text = "Servicios";
            // 
            // cbS2G1
            // 
            this.cbS2G1.AutoSize = true;
            this.cbS2G1.Location = new System.Drawing.Point(17, 68);
            this.cbS2G1.Name = "cbS2G1";
            this.cbS2G1.Size = new System.Drawing.Size(212, 24);
            this.cbS2G1.TabIndex = 1;
            this.cbS2G1.Text = "Estacionamiento  (+$50) ";
            this.cbS2G1.UseVisualStyleBackColor = true;
            // 
            // cbS1G1
            // 
            this.cbS1G1.AutoSize = true;
            this.cbS1G1.Location = new System.Drawing.Point(17, 38);
            this.cbS1G1.Name = "cbS1G1";
            this.cbS1G1.Size = new System.Drawing.Size(213, 24);
            this.cbS1G1.TabIndex = 0;
            this.cbS1G1.Text = "Acceso a Alberca  (+$80)";
            this.cbS1G1.UseVisualStyleBackColor = true;
            // 
            // cbS1G2
            // 
            this.cbS1G2.AutoSize = true;
            this.cbS1G2.Location = new System.Drawing.Point(15, 30);
            this.cbS1G2.Name = "cbS1G2";
            this.cbS1G2.Size = new System.Drawing.Size(170, 24);
            this.cbS1G2.TabIndex = 2;
            this.cbS1G2.Text = "Nutriologo  (+$100)";
            this.cbS1G2.UseVisualStyleBackColor = true;
            // 
            // cbS2G2
            // 
            this.cbS2G2.AutoSize = true;
            this.cbS2G2.Location = new System.Drawing.Point(15, 60);
            this.cbS2G2.Name = "cbS2G2";
            this.cbS2G2.Size = new System.Drawing.Size(180, 24);
            this.cbS2G2.TabIndex = 3;
            this.cbS2G2.Text = "Guardarropa  (+$40)";
            this.cbS2G2.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbS1G2);
            this.panel1.Controls.Add(this.cbS2G2);
            this.panel1.Location = new System.Drawing.Point(257, 432);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(198, 100);
            this.panel1.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(291, 226);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 20);
            this.label2.TabIndex = 10;
            this.label2.Text = "años";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(148, 162);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(175, 20);
            this.label3.TabIndex = 11;
            this.label3.Text = "DATOS DEL CLIENTE:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(89, 86);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(330, 37);
            this.label4.TabIndex = 12;
            this.label4.Text = "Gimnacio \"Fitnes Pro\"";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(471, 40);
            this.label5.TabIndex = 13;
            this.label5.Text = "Calculadora de Membresía";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(492, 681);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gbServicios);
            this.Controls.Add(this.gbMembresías);
            this.Controls.Add(this.txbEdad);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnCalcular);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbMembresías.ResumeLayout(false);
            this.gbMembresías.PerformLayout();
            this.gbServicios.ResumeLayout(false);
            this.gbServicios.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txbEdad;
        private System.Windows.Forms.RadioButton rbMB;
        private System.Windows.Forms.RadioButton rbME;
        private System.Windows.Forms.RadioButton rbMP;
        private System.Windows.Forms.GroupBox gbMembresías;
        private System.Windows.Forms.GroupBox gbServicios;
        private System.Windows.Forms.CheckBox cbS2G1;
        private System.Windows.Forms.CheckBox cbS1G1;
        private System.Windows.Forms.CheckBox cbS1G2;
        private System.Windows.Forms.CheckBox cbS2G2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}

