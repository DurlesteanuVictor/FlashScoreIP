using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proiect_IP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            this.listBoxMeciuri.DoubleClick += 
                ListBoxMeciuri_DoubleClick;
            this.buttonExit.Click += ButtonExit_Click;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ListBoxMeciuri_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxMeciuri.SelectedItem != null)
            {
                Modele.Meci meciSelectat = (Modele.Meci)listBoxMeciuri.SelectedItem;
                EcranMeci ecran = new EcranMeci(meciSelectat);
                ecran.Show();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                DataManager.IncarcaMeciuriDinXML("feed_simulare_totala.xml");
                listBoxMeciuri.Items.Clear();
                foreach (var meci in DataManager.ToateMeciurile)
                {
                    listBoxMeciuri.Items.Add(meci);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la încărcarea meciurilor: " + ex.Message);
            }
        }

        private void ButtonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

    }
}
