namespace OtelUygulamasi
{
    partial class odalar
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
            txt_odano = new TextBox();
            Txt_kat = new TextBox();
            txt_tsay = new TextBox();
            txt_price = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btn_kayit = new Button();
            db_oda = new DataGridView();
            btn_delete = new Button();
            btn_update = new Button();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            btn_back = new Button();
            ((System.ComponentModel.ISupportInitialize)db_oda).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Location = new Point(36, 39);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 0;
            label1.Text = "Oda No";
            // 
            // txt_odano
            // 
            txt_odano.Location = new Point(36, 62);
            txt_odano.Name = "txt_odano";
            txt_odano.Size = new Size(125, 27);
            txt_odano.TabIndex = 1;
            // 
            // Txt_kat
            // 
            Txt_kat.Location = new Point(36, 115);
            Txt_kat.Name = "Txt_kat";
            Txt_kat.Size = new Size(125, 27);
            Txt_kat.TabIndex = 2;
            // 
            // txt_tsay
            // 
            txt_tsay.Location = new Point(36, 168);
            txt_tsay.Name = "txt_tsay";
            txt_tsay.Size = new Size(125, 27);
            txt_tsay.TabIndex = 3;
            // 
            // txt_price
            // 
            txt_price.Location = new Point(36, 221);
            txt_price.Name = "txt_price";
            txt_price.Size = new Size(125, 27);
            txt_price.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(36, 92);
            label2.Name = "label2";
            label2.Size = new Size(31, 20);
            label2.TabIndex = 5;
            label2.Text = "Kat";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(36, 145);
            label3.Name = "label3";
            label3.Size = new Size(85, 20);
            label3.TabIndex = 6;
            label3.Text = "Yatak Sayısı";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = SystemColors.Control;
            label4.Location = new Point(36, 198);
            label4.Name = "label4";
            label4.Size = new Size(40, 20);
            label4.TabIndex = 7;
            label4.Text = "Fiyat";
            // 
            // btn_kayit
            // 
            btn_kayit.Location = new Point(36, 276);
            btn_kayit.Name = "btn_kayit";
            btn_kayit.Size = new Size(134, 72);
            btn_kayit.TabIndex = 8;
            btn_kayit.Text = "Kayıt";
            btn_kayit.UseVisualStyleBackColor = true;
            btn_kayit.Click += btn_kayit_Click;
            // 
            // db_oda
            // 
            db_oda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            db_oda.Location = new Point(213, 39);
            db_oda.Name = "db_oda";
            db_oda.RowHeadersWidth = 51;
            db_oda.Size = new Size(575, 188);
            db_oda.TabIndex = 9;
            db_oda.DoubleClick += db_oda_DoubleClick;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(307, 276);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(134, 72);
            btn_delete.TabIndex = 10;
            btn_delete.Text = "Sil";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_update
            // 
            btn_update.Location = new Point(624, 276);
            btn_update.Name = "btn_update";
            btn_update.Size = new Size(134, 72);
            btn_update.TabIndex = 11;
            btn_update.Text = "Güncelleme";
            btn_update.UseVisualStyleBackColor = true;
            btn_update.Click += btn_update_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.Transparent;
            checkBox1.ForeColor = SystemColors.Control;
            checkBox1.Location = new Point(502, 276);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(55, 24);
            checkBox1.TabIndex = 12;
            checkBox1.Text = "Boş";
            checkBox1.UseVisualStyleBackColor = false;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.BackColor = Color.Transparent;
            checkBox2.ForeColor = Color.Transparent;
            checkBox2.Location = new Point(502, 301);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(63, 24);
            checkBox2.TabIndex = 13;
            checkBox2.Text = "Dolu";
            checkBox2.UseVisualStyleBackColor = false;
            // 
            // btn_back
            // 
            btn_back.Location = new Point(676, 409);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(94, 29);
            btn_back.TabIndex = 14;
            btn_back.Text = "Geri";
            btn_back.UseVisualStyleBackColor = true;
            btn_back.Click += btn_back_Click;
            // 
            // odalar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ChatGPT_Image_16_May_2026_00_17_18;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_back);
            Controls.Add(checkBox2);
            Controls.Add(checkBox1);
            Controls.Add(btn_update);
            Controls.Add(btn_delete);
            Controls.Add(db_oda);
            Controls.Add(btn_kayit);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txt_price);
            Controls.Add(txt_tsay);
            Controls.Add(Txt_kat);
            Controls.Add(txt_odano);
            Controls.Add(label1);
            Name = "odalar";
            Text = "odalar";
            ((System.ComponentModel.ISupportInitialize)db_oda).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txt_odano;
        private TextBox Txt_kat;
        private TextBox txt_tsay;
        private TextBox txt_price;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btn_kayit;
        private DataGridView db_oda;
        private Button btn_delete;
        private Button btn_update;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private Button btn_back;
    }
}