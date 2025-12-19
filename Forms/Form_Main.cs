using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RastgeleDortIslemOlusturucu
{
    public partial class Form_Main : Form
    {
        public Form_Main()
        {
            InitializeComponent();
            
            // İkon ayarla
            try
            {
                this.Icon = new Icon("Resources/win_app.ico");
            }
            catch
            {
                // İkon yüklenemezse varsayılan ikon kullan
            }
        }

        private void btn_toplama_Click(object sender, EventArgs e)
        {
            Form_Toplama formToplama = new Form_Toplama();
            CenterFormOnParent(formToplama);
            formToplama.Show();
        }

        private void btn_cikarma_Click(object sender, EventArgs e)
        {
            Form_Cikarma formCikarma = new Form_Cikarma();
            CenterFormOnParent(formCikarma);
            formCikarma.Show();
        }

        private void btn_carpma_Click(object sender, EventArgs e)
        {
            Form_Carpma formCarpma = new Form_Carpma();
            CenterFormOnParent(formCarpma);
            formCarpma.Show();
        }

        private void btn_bolme_Click(object sender, EventArgs e)
        {
            Form_Bolme formBolme = new Form_Bolme();
            CenterFormOnParent(formBolme);
            formBolme.Show();
        }

        private void CenterFormOnParent(Form childForm)
        {
            // Alt formun StartPosition'ını Manual yap
            childForm.StartPosition = FormStartPosition.Manual;
            
            // Ana formun merkez noktasını hesapla
            int parentCenterX = this.Location.X + (this.Width / 2);
            int parentCenterY = this.Location.Y + (this.Height / 2);
            
            // Alt formu ana formun merkezine göre konumlandır
            childForm.Location = new Point(
                parentCenterX - (childForm.Width / 2),
                parentCenterY - (childForm.Height / 2)
            );
        }
    }
}
