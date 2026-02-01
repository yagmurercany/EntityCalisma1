using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data.Entity.Migrations;


namespace EntityCalisma1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DBEntityEntities db = new DBEntityEntities();

        private void btnDersListesi_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection("data source=DESKTOP-CC0R723;initial catalog=DBEntity;integrated security=True;trustservercertificate=True;");
            SqlCommand cmd = new SqlCommand("select * from tbldersler", baglanti);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnOgrenciListele_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLOgrenci.ToList();
            dataGridView1.Columns[3].Visible = false;
            dataGridView1.Columns[4].Visible = false; //istenilmeyen sütunu gizlemek için
        }

        private void btnNotListesi_Click(object sender, EventArgs e)
        {
            DBEntityEntities db = new DBEntityEntities();
            var query = from item in db.TBLNotlar
                        select new
                        {
                            item.NotId,
                            item.TBLOgrenci.OgrenciAdi,
                            item.Ders,
                            item.Sınav1,
                            item.Sınav2,
                            item.Sınav3,
                            item.Ortalama,
                            item.Durum
                        };
            dataGridView1.DataSource = query.ToList();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            TBLOgrenci ogr = new TBLOgrenci();
            ogr.OgrenciAdi = txtOgrAdi.Text;
            ogr.OgrenciSoyadi = txtOgrSoyadi.Text;
            db.TBLOgrenci.Add(ogr);
            db.SaveChanges();
            MessageBox.Show("Yeni Öğrenci Başarıyla Eklendi");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtOgrId.Text);
            var x = db.TBLOgrenci.Find(id);//x silmek istediğimiz id yi tutuyor
            db.TBLOgrenci.Remove(x);
            db.SaveChanges();
            MessageBox.Show("Öğrenci Başarıyla Silinmiştir.");
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtOgrId.Text);
            var x = db.TBLOgrenci.Find(id);
            x.OgrenciAdi = txtOgrAdi.Text;
            x.OgrenciSoyadi = txtOgrSoyadi.Text;
            x.Fotograf = txtFotograf.Text;
            db.SaveChanges();
            MessageBox.Show("Öğrenci Kaydı Güncellenmiştir.");
        }

        private void btnProcedure_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.NOTLISTESI();
        }

        private void btnBul_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLOgrenci.Where(x => x.OgrenciAdi == txtOgrAdi.Text | x.OgrenciSoyadi == txtOgrSoyadi.Text).ToList();
        }

        private void txtOgrAdi_TextChanged(object sender, EventArgs e)
        {
            string aranan = txtOgrAdi.Text;
            var degerler = from item in db.TBLOgrenci
                           where item.OgrenciAdi.Contains(aranan)
                           select item;
            dataGridView1.DataSource = degerler.ToList();
        }

        private void btnLinqEntity_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked==true) {
                List<TBLOgrenci> list = db.TBLOgrenci.OrderBy(p => p.OgrenciAdi).ToList();
                dataGridView1.DataSource = list;
            }
            if (radioButton2.Checked==true) {
                List<TBLOgrenci> list2 = db.TBLOgrenci.OrderByDescending(p => p.OgrenciAdi).ToList();
                dataGridView1.DataSource = list2;
            }
        }
    }
}
