namespace yemektarifi
{
    partial class Form2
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
            label3 = new Label();
            txtTarifKullaniciID = new TextBox();
            txtTarifAdi = new TextBox();
            txtAciklama = new TextBox();
            btnTarifYukle = new Button();
            label4 = new Label();
            label5 = new Label();
            txtSure = new TextBox();
            txtPorsiyon = new TextBox();
            dgvTarifler = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTarifler).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(205, 75);
            label1.Name = "label1";
            label1.Size = new Size(108, 20);
            label1.TabIndex = 0;
            label1.Text = "TarifKullaniciID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(225, 117);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 1;
            label2.Text = "TarifAdi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(225, 163);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 2;
            label3.Text = "Aciklama";
            // 
            // txtTarifKullaniciID
            // 
            txtTarifKullaniciID.Location = new Point(319, 68);
            txtTarifKullaniciID.Name = "txtTarifKullaniciID";
            txtTarifKullaniciID.Size = new Size(125, 27);
            txtTarifKullaniciID.TabIndex = 3;
            // 
            // txtTarifAdi
            // 
            txtTarifAdi.Location = new Point(319, 110);
            txtTarifAdi.Name = "txtTarifAdi";
            txtTarifAdi.Size = new Size(125, 27);
            txtTarifAdi.TabIndex = 4;
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(319, 156);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(125, 27);
            txtAciklama.TabIndex = 5;
            // 
            // btnTarifYukle
            // 
            btnTarifYukle.Location = new Point(277, 313);
            btnTarifYukle.Name = "btnTarifYukle";
            btnTarifYukle.Size = new Size(98, 44);
            btnTarifYukle.TabIndex = 6;
            btnTarifYukle.Text = "Tarifi Yükle";
            btnTarifYukle.UseVisualStyleBackColor = true;
            btnTarifYukle.Click += btnTarifYukle_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(225, 212);
            label4.Name = "label4";
            label4.Size = new Size(38, 20);
            label4.TabIndex = 7;
            label4.Text = "Sure";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(225, 263);
            label5.Name = "label5";
            label5.Size = new Size(64, 20);
            label5.TabIndex = 8;
            label5.Text = "Porsiyon";
            // 
            // txtSure
            // 
            txtSure.Location = new Point(319, 209);
            txtSure.Name = "txtSure";
            txtSure.Size = new Size(125, 27);
            txtSure.TabIndex = 9;
            // 
            // txtPorsiyon
            // 
            txtPorsiyon.Location = new Point(319, 263);
            txtPorsiyon.Name = "txtPorsiyon";
            txtPorsiyon.Size = new Size(125, 27);
            txtPorsiyon.TabIndex = 10;
            // 
            // dgvTarifler
            // 
            dgvTarifler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTarifler.Location = new Point(529, 68);
            dgvTarifler.Name = "dgvTarifler";
            dgvTarifler.RowHeadersWidth = 51;
            dgvTarifler.Size = new Size(635, 372);
            dgvTarifler.TabIndex = 11;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1268, 511);
            Controls.Add(dgvTarifler);
            Controls.Add(txtPorsiyon);
            Controls.Add(txtSure);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnTarifYukle);
            Controls.Add(txtAciklama);
            Controls.Add(txtTarifAdi);
            Controls.Add(txtTarifKullaniciID);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dgvTarifler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtTarifKullaniciID;
        private TextBox txtTarifAdi;
        private TextBox txtAciklama;
        private Button btnTarifYukle;
        private Label label4;
        private Label label5;
        private TextBox txtSure;
        private TextBox txtPorsiyon;
        private DataGridView dgvTarifler;
    }
}