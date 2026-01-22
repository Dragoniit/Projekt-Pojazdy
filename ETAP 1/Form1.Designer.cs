namespace EwidencjaPojazdow
{
    partial class Form1
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtRej = new System.Windows.Forms.TextBox();
            this.txtMarka = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtWlasciciel = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.nrRok = new System.Windows.Forms.NumericUpDown();
            this.datePrzeglad = new System.Windows.Forms.DateTimePicker();
            this.btnDodaj = new System.Windows.Forms.Button();
            this.Pojazdy = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nrRok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pojazdy)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nr rejestracyjny";
            // 
            // txtRej
            // 
            this.txtRej.Location = new System.Drawing.Point(98, 10);
            this.txtRej.Name = "txtRej";
            this.txtRej.Size = new System.Drawing.Size(100, 20);
            this.txtRej.TabIndex = 1;
            // 
            // txtMarka
            // 
            this.txtMarka.Location = new System.Drawing.Point(98, 36);
            this.txtMarka.Name = "txtMarka";
            this.txtMarka.Size = new System.Drawing.Size(100, 20);
            this.txtMarka.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Marka";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Rok produkcji";
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(98, 62);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(100, 20);
            this.txtModel.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 66);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Model";
            // 
            // txtWlasciciel
            // 
            this.txtWlasciciel.Location = new System.Drawing.Point(98, 142);
            this.txtWlasciciel.Name = "txtWlasciciel";
            this.txtWlasciciel.Size = new System.Drawing.Size(100, 20);
            this.txtWlasciciel.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 146);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(57, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Właściciel";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 120);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(79, 13);
            this.label8.TabIndex = 8;
            this.label8.Text = "Data przeglądu";
            // 
            // nrRok
            // 
            this.nrRok.Location = new System.Drawing.Point(98, 90);
            this.nrRok.Maximum = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            this.nrRok.Minimum = new decimal(new int[] {
            1950,
            0,
            0,
            0});
            this.nrRok.Name = "nrRok";
            this.nrRok.Size = new System.Drawing.Size(100, 20);
            this.nrRok.TabIndex = 12;
            this.nrRok.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            // 
            // datePrzeglad
            // 
            this.datePrzeglad.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datePrzeglad.Location = new System.Drawing.Point(98, 116);
            this.datePrzeglad.MinDate = new System.DateTime(2025, 1, 1, 0, 0, 0, 0);
            this.datePrzeglad.Name = "datePrzeglad";
            this.datePrzeglad.Size = new System.Drawing.Size(100, 20);
            this.datePrzeglad.TabIndex = 10;
            // 
            // btnDodaj
            // 
            this.btnDodaj.Location = new System.Drawing.Point(11, 180);
            this.btnDodaj.Name = "btnDodaj";
            this.btnDodaj.Size = new System.Drawing.Size(187, 23);
            this.btnDodaj.TabIndex = 13;
            this.btnDodaj.Text = "Dodaj pojazd";
            this.btnDodaj.UseVisualStyleBackColor = true;
            // 
            // Pojazdy
            // 
            this.Pojazdy.AllowUserToAddRows = false;
            this.Pojazdy.AllowUserToDeleteRows = false;
            this.Pojazdy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.Pojazdy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Pojazdy.Enabled = false;
            this.Pojazdy.Location = new System.Drawing.Point(204, 10);
            this.Pojazdy.Name = "Pojazdy";
            this.Pojazdy.ReadOnly = true;
            this.Pojazdy.Size = new System.Drawing.Size(614, 312);
            this.Pojazdy.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 334);
            this.Controls.Add(this.Pojazdy);
            this.Controls.Add(this.btnDodaj);
            this.Controls.Add(this.datePrzeglad);
            this.Controls.Add(this.nrRok);
            this.Controls.Add(this.txtWlasciciel);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtMarka);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtRej);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Ewidencja Pojazdów";
            ((System.ComponentModel.ISupportInitialize)(this.nrRok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pojazdy)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRej;
        private System.Windows.Forms.TextBox txtMarka;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtWlasciciel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nrRok;
        private System.Windows.Forms.DateTimePicker datePrzeglad;
        private System.Windows.Forms.Button btnDodaj;
        private System.Windows.Forms.DataGridView Pojazdy;
    }
}

