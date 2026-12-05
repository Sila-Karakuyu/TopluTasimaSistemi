namespace TopluTasimaSistemi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            txtfiyat = new TextBox();
            label4 = new Label();
            listBox1 = new ListBox();
            Btnaracekle = new Button();
            txtguzergah = new TextBox();
            txtkapasite = new TextBox();
            label3 = new Label();
            label2 = new Label();
            cbaracturu = new ComboBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            BtnSeferbitir = new Button();
            BtnYolcuindir = new Button();
            BtnUcrettahsilet = new Button();
            BtnYolcual = new Button();
            cbarac = new ComboBox();
            label5 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtfiyat);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(listBox1);
            groupBox1.Controls.Add(Btnaracekle);
            groupBox1.Controls.Add(txtguzergah);
            groupBox1.Controls.Add(txtkapasite);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cbaracturu);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(10, 13);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(778, 287);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Araç Kayetme";
            // 
            // txtfiyat
            // 
            txtfiyat.Location = new Point(141, 185);
            txtfiyat.Name = "txtfiyat";
            txtfiyat.Size = new Size(173, 27);
            txtfiyat.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 188);
            label4.Name = "label4";
            label4.Size = new Size(40, 20);
            label4.TabIndex = 8;
            label4.Text = "Fiyat";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(357, 32);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(389, 224);
            listBox1.TabIndex = 7;
            // 
            // Btnaracekle
            // 
            Btnaracekle.Location = new Point(108, 234);
            Btnaracekle.Name = "Btnaracekle";
            Btnaracekle.Size = new Size(94, 29);
            Btnaracekle.TabIndex = 6;
            Btnaracekle.Text = "Araç Ekle";
            Btnaracekle.UseVisualStyleBackColor = true;
            Btnaracekle.Click += Btnaracekle_Click;
            // 
            // txtguzergah
            // 
            txtguzergah.Location = new Point(189, 136);
            txtguzergah.Name = "txtguzergah";
            txtguzergah.Size = new Size(125, 27);
            txtguzergah.TabIndex = 5;
            // 
            // txtkapasite
            // 
            txtkapasite.Location = new Point(141, 87);
            txtkapasite.Name = "txtkapasite";
            txtkapasite.Size = new Size(173, 27);
            txtkapasite.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 139);
            label3.Name = "label3";
            label3.Size = new Size(139, 20);
            label3.TabIndex = 3;
            label3.Text = "Güzergah Numarası";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 90);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 2;
            label2.Text = "Kapasite";
            // 
            // cbaracturu
            // 
            cbaracturu.FormattingEnabled = true;
            cbaracturu.Items.AddRange(new object[] { "Otobüs", "Metro" });
            cbaracturu.Location = new Point(141, 32);
            cbaracturu.Name = "cbaracturu";
            cbaracturu.Size = new Size(173, 28);
            cbaracturu.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 35);
            label1.Name = "label1";
            label1.Size = new Size(72, 20);
            label1.TabIndex = 0;
            label1.Text = "Araç Türü";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(BtnSeferbitir);
            groupBox2.Controls.Add(BtnYolcuindir);
            groupBox2.Controls.Add(BtnUcrettahsilet);
            groupBox2.Controls.Add(BtnYolcual);
            groupBox2.Controls.Add(cbarac);
            groupBox2.Controls.Add(label5);
            groupBox2.Location = new Point(131, 321);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(511, 172);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "İşlemler";
            // 
            // BtnSeferbitir
            // 
            BtnSeferbitir.Location = new Point(381, 112);
            BtnSeferbitir.Name = "BtnSeferbitir";
            BtnSeferbitir.Size = new Size(94, 29);
            BtnSeferbitir.TabIndex = 5;
            BtnSeferbitir.Text = "Seferi Bitir";
            BtnSeferbitir.UseVisualStyleBackColor = true;
            BtnSeferbitir.Click += BtnSeferbitir_Click;
            // 
            // BtnYolcuindir
            // 
            BtnYolcuindir.Location = new Point(270, 112);
            BtnYolcuindir.Name = "BtnYolcuindir";
            BtnYolcuindir.Size = new Size(94, 29);
            BtnYolcuindir.TabIndex = 4;
            BtnYolcuindir.Text = "Yolcu İndir";
            BtnYolcuindir.UseVisualStyleBackColor = true;
            BtnYolcuindir.Click += BtnYolcuindir_Click;
            // 
            // BtnUcrettahsilet
            // 
            BtnUcrettahsilet.Location = new Point(136, 112);
            BtnUcrettahsilet.Name = "BtnUcrettahsilet";
            BtnUcrettahsilet.Size = new Size(117, 29);
            BtnUcrettahsilet.TabIndex = 3;
            BtnUcrettahsilet.Text = "Ücret Tahsil Et";
            BtnUcrettahsilet.UseVisualStyleBackColor = true;
            BtnUcrettahsilet.Click += BtnUcrettahsilet_Click;
            // 
            // BtnYolcual
            // 
            BtnYolcual.Location = new Point(25, 112);
            BtnYolcual.Name = "BtnYolcual";
            BtnYolcual.Size = new Size(94, 29);
            BtnYolcual.TabIndex = 2;
            BtnYolcual.Text = "Yolcu Al";
            BtnYolcual.UseVisualStyleBackColor = true;
            BtnYolcual.Click += BtnYolcual_Click;
            // 
            // cbarac
            // 
            cbarac.FormattingEnabled = true;
            cbarac.Location = new Point(108, 37);
            cbarac.Name = "cbarac";
            cbarac.Size = new Size(336, 28);
            cbarac.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 40);
            label5.Name = "label5";
            label5.Size = new Size(39, 20);
            label5.TabIndex = 0;
            label5.Text = "Araç";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 508);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtguzergah;
        private TextBox txtkapasite;
        private Label label3;
        private Label label2;
        private ComboBox cbaracturu;
        private Label label1;
        private ListBox listBox1;
        private Button Btnaracekle;
        private GroupBox groupBox2;
        private TextBox txtfiyat;
        private Label label4;
        private ComboBox cbarac;
        private Label label5;
        private Button BtnYolcuindir;
        private Button BtnUcrettahsilet;
        private Button BtnYolcual;
        private Button BtnSeferbitir;
    }
}
