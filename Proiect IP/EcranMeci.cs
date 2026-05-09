using System;
using System.Linq;
using System.Windows.Forms;

namespace Proiect_IP
{ 
    public partial class EcranMeci : Form, Modele.IMeciObserver
    {
        private Modele.Meci meciulMeu;
        private int minutCurent = 0;
        private Timer timerMeci; 

        public EcranMeci(Modele.Meci meciTrimis)
        {
            InitializeComponent();
            meciulMeu = meciTrimis;
            timerMeci = new Timer();
            timerMeci.Interval = 1000;
            timerMeci.Tick += TimerMeci_Tick;
            this.Load += EcranMeci_Load;
            this.FormClosing += EcranMeci_FormClosing;
            this.buttonExit.Click += buttonExit_Click;
        }

        private void EcranMeci_Load(object sender, EventArgs e)
        {
            meciulMeu.Aboneaza(this);
            textBoxEchipa1.Text = meciulMeu.Echipa1;
            textBoxEchipa2.Text = meciulMeu.Echipa2;

            ResetareInterfataLaZero();
            timerMeci.Start();
        }

        private void ResetareInterfataLaZero()
        {
            textBoxGoluriEchipa1.Text = "0";
            textBoxGoluriEchipa2.Text = "0";
            textBoxCartonaseEchipa1.Text = "0"; 
            textBoxCartonaseEchipa2.Text = "0";
            textBoxCornereEchipa1.Text = "0"; 
            textBoxCornereEchipa2.Text = "0";
            textBoxPenaltyuriEchipa1.Text = "0"; 
            textBoxPenaltyuriEchipa2.Text = "0";
            textBoxSuturiEchipa1.Text = "0"; 
            textBoxSuturiEchipa2.Text = "0";
        }

        private void TimerMeci_Tick(object sender, EventArgs e)
        {
            minutCurent++;
            labelTimp.Text = $"Timpul: {minutCurent}'";

            if (minutCurent > 90)
            {
                timerMeci.Stop();
                richTextBoxEvenimente.AppendText("\n--- MECI FINALIZAT ---");
                return;
            }
            var evenimentAcum = meciulMeu.EvenimenteleMeciului.FirstOrDefault(
                ev => ev.Minut == minutCurent);
            if (evenimentAcum != null)
            {
                richTextBoxEvenimente.AppendText($"\n[{minutCurent}'] " +
                    $"{evenimentAcum.Tip} - {evenimentAcum.Echipa}");
                meciulMeu.ProceseazaEveniment(evenimentAcum);
            }
        }
        public void ActualizeazaStatistici(Modele.Meci meci)
        {
            textBoxGoluriEchipa1.Text = meci.GoluriEchipa1.ToString();
            textBoxGoluriEchipa2.Text = meci.GoluriEchipa2.ToString();

            textBoxCartonaseEchipa1.Text = meci.CartonaseEchipa1.ToString();
            textBoxCartonaseEchipa2.Text = meci.CartonaseEchipa2.ToString();

            textBoxCornereEchipa1.Text = meci.CornereEchipa1.ToString();
            textBoxCornereEchipa2.Text = meci.CornereEchipa2.ToString();

            textBoxPenaltyuriEchipa1.Text = meci.PenaltyuriEchipa1.ToString();
            textBoxPenaltyuriEchipa2.Text = meci.PenaltyuriEchipa2.ToString();

            textBoxSuturiEchipa1.Text = meci.SuturiEchipa1.ToString();
            textBoxSuturiEchipa2.Text = meci.SuturiEchipa2.ToString();
        }

        private void EcranMeci_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerMeci.Stop();
            meciulMeu.Dezaboneaza(this);
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}