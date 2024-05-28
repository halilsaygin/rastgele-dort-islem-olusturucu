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
            this.btn_toplama = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_cikarma = new System.Windows.Forms.Button();
            this.btn_carpma = new System.Windows.Forms.Button();
            this.btn_bolme = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_toplama
            // 
            this.btn_toplama.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_toplama.Location = new System.Drawing.Point(14, 17);
            this.btn_toplama.Name = "btn_toplama";
            this.btn_toplama.Size = new System.Drawing.Size(140, 87);
            this.btn_toplama.TabIndex = 0;
            this.btn_toplama.Text = "Toplama";
            this.btn_toplama.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_bolme);
            this.panel1.Controls.Add(this.btn_carpma);
            this.panel1.Controls.Add(this.btn_cikarma);
            this.panel1.Controls.Add(this.btn_toplama);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(349, 238);
            this.panel1.TabIndex = 1;
            // 
            // btn_cikarma
            // 
            this.btn_cikarma.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_cikarma.Location = new System.Drawing.Point(189, 17);
            this.btn_cikarma.Name = "btn_cikarma";
            this.btn_cikarma.Size = new System.Drawing.Size(140, 87);
            this.btn_cikarma.TabIndex = 0;
            this.btn_cikarma.Text = "Çıkarma";
            this.btn_cikarma.UseVisualStyleBackColor = true;
            // 
            // btn_carpma
            // 
            this.btn_carpma.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_carpma.Location = new System.Drawing.Point(14, 130);
            this.btn_carpma.Name = "btn_carpma";
            this.btn_carpma.Size = new System.Drawing.Size(140, 87);
            this.btn_carpma.TabIndex = 0;
            this.btn_carpma.Text = "Çarpma";
            this.btn_carpma.UseVisualStyleBackColor = true;
            // 
            // btn_bolme
            // 
            this.btn_bolme.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_bolme.Location = new System.Drawing.Point(189, 130);
            this.btn_bolme.Name = "btn_bolme";
            this.btn_bolme.Size = new System.Drawing.Size(140, 87);
            this.btn_bolme.TabIndex = 0;
            this.btn_bolme.Text = "Bölme";
            this.btn_bolme.UseVisualStyleBackColor = true;
            // 
            // Form_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(372, 261);
            this.Controls.Add(this.panel1);
            this.Name = "Form_Main";
            this.ShowIcon = false;
            this.Text = "Rastgele Dört İşlem Oluştur";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_toplama;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_bolme;
        private System.Windows.Forms.Button btn_carpma;
        private System.Windows.Forms.Button btn_cikarma;
    }
}

