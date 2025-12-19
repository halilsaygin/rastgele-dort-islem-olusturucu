namespace RastgeleDortIslemOlusturucu
{
    partial class Form_Main
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            btn_bolme = new Button();
            btn_carpma = new Button();
            btn_cikarma = new Button();
            btn_toplama = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(btn_bolme, 1, 1);
            tableLayoutPanel1.Controls.Add(btn_carpma, 0, 1);
            tableLayoutPanel1.Controls.Add(btn_cikarma, 1, 0);
            tableLayoutPanel1.Controls.Add(btn_toplama, 0, 0);
            tableLayoutPanel1.Location = new Point(14, 14);
            tableLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(406, 273);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // btn_bolme
            // 
            btn_bolme.Dock = DockStyle.Fill;
            btn_bolme.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn_bolme.Location = new Point(213, 146);
            btn_bolme.Margin = new Padding(10);
            btn_bolme.Name = "btn_bolme";
            btn_bolme.Size = new Size(183, 117);
            btn_bolme.TabIndex = 3;
            btn_bolme.Text = "Bölme";
            btn_bolme.UseVisualStyleBackColor = true;
            btn_bolme.Click += btn_bolme_Click;
            // 
            // btn_carpma
            // 
            btn_carpma.Dock = DockStyle.Fill;
            btn_carpma.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn_carpma.Location = new Point(10, 146);
            btn_carpma.Margin = new Padding(10);
            btn_carpma.Name = "btn_carpma";
            btn_carpma.Size = new Size(183, 117);
            btn_carpma.TabIndex = 2;
            btn_carpma.Text = "Çarpma";
            btn_carpma.UseVisualStyleBackColor = true;
            btn_carpma.Click += btn_carpma_Click;
            // 
            // btn_cikarma
            // 
            btn_cikarma.Dock = DockStyle.Fill;
            btn_cikarma.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn_cikarma.Location = new Point(213, 10);
            btn_cikarma.Margin = new Padding(10);
            btn_cikarma.Name = "btn_cikarma";
            btn_cikarma.Size = new Size(183, 116);
            btn_cikarma.TabIndex = 1;
            btn_cikarma.Text = "Çıkarma";
            btn_cikarma.UseVisualStyleBackColor = true;
            btn_cikarma.Click += btn_cikarma_Click;
            // 
            // btn_toplama
            // 
            btn_toplama.Dock = DockStyle.Fill;
            btn_toplama.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn_toplama.Location = new Point(10, 10);
            btn_toplama.Margin = new Padding(10);
            btn_toplama.Name = "btn_toplama";
            btn_toplama.Size = new Size(183, 116);
            btn_toplama.TabIndex = 0;
            btn_toplama.Text = "Toplama";
            btn_toplama.UseVisualStyleBackColor = true;
            btn_toplama.Click += btn_toplama_Click;
            // 
            // Form_Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 301);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form_Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dört İşlem Oluşturucu";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btn_bolme;
        private System.Windows.Forms.Button btn_carpma;
        private System.Windows.Forms.Button btn_cikarma;
        private System.Windows.Forms.Button btn_toplama;
    }
}

