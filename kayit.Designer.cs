namespace OtelUygulamasi
{
    partial class kayit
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
            back = new Button();
            label1 = new Label();
            txt_Tc = new TextBox();
            label2 = new Label();
            txt_name = new TextBox();
            txt_surname = new TextBox();
            txt_tel = new TextBox();
            txt_adres = new TextBox();
            label3 = new Label();
            label = new Label();
            label5 = new Label();
            txt_kayit = new Button();
            dataGridView1 = new DataGridView();
            btn_delete = new Button();
            btn_update = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // back
            // 
            back.Location = new Point(694, 409);
            back.Name = "back";
            back.Size = new Size(94, 29);
            back.TabIndex = 0;
            back.Text = "Geri";
            back.UseVisualStyleBackColor = true;
            back.Click += back_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(12, 28);
            label1.Name = "label1";
            label1.Size = new Size(23, 20);
            label1.TabIndex = 1;
            label1.Text = "Tc";
            // 
            // txt_Tc
            // 
            txt_Tc.Location = new Point(12, 51);
            txt_Tc.Name = "txt_Tc";
            txt_Tc.Size = new Size(125, 27);
            txt_Tc.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(12, 100);
            label2.Name = "label2";
            label2.Size = new Size(28, 20);
            label2.TabIndex = 3;
            label2.Text = "Ad";
            // 
            // txt_name
            // 
            txt_name.Location = new Point(12, 123);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(125, 27);
            txt_name.TabIndex = 4;
            // 
            // txt_surname
            // 
            txt_surname.Location = new Point(12, 185);
            txt_surname.Name = "txt_surname";
            txt_surname.Size = new Size(125, 27);
            txt_surname.TabIndex = 5;
            // 
            // txt_tel
            // 
            txt_tel.Location = new Point(12, 252);
            txt_tel.Name = "txt_tel";
            txt_tel.Size = new Size(125, 27);
            txt_tel.TabIndex = 6;
            // 
            // txt_adres
            // 
            txt_adres.Location = new Point(12, 313);
            txt_adres.Multiline = true;
            txt_adres.Name = "txt_adres";
            txt_adres.Size = new Size(192, 96);
            txt_adres.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(12, 162);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 8;
            label3.Text = "Soyad";
            // 
            // label
            // 
            label.AutoSize = true;
            label.BackColor = Color.Transparent;
            label.ForeColor = SystemColors.Control;
            label.Location = new Point(12, 229);
            label.Name = "label";
            label.Size = new Size(58, 20);
            label.TabIndex = 9;
            label.Text = "Telefon";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = SystemColors.Control;
            label5.Location = new Point(12, 290);
            label5.Name = "label5";
            label5.Size = new Size(47, 20);
            label5.TabIndex = 10;
            label5.Text = "Adres";
            // 
            // txt_kayit
            // 
            txt_kayit.Location = new Point(226, 313);
            txt_kayit.Name = "txt_kayit";
            txt_kayit.Size = new Size(160, 82);
            txt_kayit.TabIndex = 11;
            txt_kayit.Text = "Kayıt";
            txt_kayit.UseVisualStyleBackColor = true;
            txt_kayit.Click += txt_kayit_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(214, 57);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(556, 188);
            dataGridView1.TabIndex = 12;
            dataGridView1.DoubleClick += dataGridView1_DoubleClick;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(402, 313);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(160, 82);
            btn_delete.TabIndex = 13;
            btn_delete.Text = "Sil";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_update
            // 
            btn_update.Location = new Point(577, 313);
            btn_update.Name = "btn_update";
            btn_update.Size = new Size(160, 82);
            btn_update.TabIndex = 14;
            btn_update.Text = "Güncelle";
            btn_update.UseVisualStyleBackColor = true;
            btn_update.Click += btn_update_Click;
            // 
            // kayit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ChatGPT_Image_16_May_2026_00_17_18;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_update);
            Controls.Add(btn_delete);
            Controls.Add(dataGridView1);
            Controls.Add(txt_kayit);
            Controls.Add(label5);
            Controls.Add(label);
            Controls.Add(label3);
            Controls.Add(txt_adres);
            Controls.Add(txt_tel);
            Controls.Add(txt_surname);
            Controls.Add(txt_name);
            Controls.Add(label2);
            Controls.Add(txt_Tc);
            Controls.Add(label1);
            Controls.Add(back);
            Name = "kayit";
            Text = "kayit";
            Load += kayit_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button back;
        private Label label1;
        private TextBox txt_Tc;
        private Label label2;
        private TextBox txt_name;
        private TextBox txt_surname;
        private TextBox txt_tel;
        private TextBox txt_adres;
        private Label label3;
        private Label label;
        private Label label5;
        private Button txt_kayit;
        private DataGridView dataGridView1;
        private Button btn_delete;
        private Button btn_update;
    }
}