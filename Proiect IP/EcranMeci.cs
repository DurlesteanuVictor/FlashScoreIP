using System;
using System.Linq;
using System.Windows.Forms;
using Modele;

namespace Proiect_IP
{ 
    public partial class EcranMeci : Form, IMeciObserver
    {
        private MeciFotbal meciulMeu;
        private int minutCurent = 0;
        private Timer timerMeci; 

        public EcranMeci(MeciFotbal meciTrimis)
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
        public void ActualizeazaStatistici(IStatisticiMeci stats)
        {
            // ii face cast lui stats in StatisticiMeciFotbal
            StatisticiMeciFotbal s = stats as StatisticiMeciFotbal;
            if (s == null) return;

            textBoxGoluriEchipa1.Text = s.GoluriEchipa1.ToString();
            textBoxGoluriEchipa2.Text = s.GoluriEchipa2.ToString();

            textBoxCartonaseEchipa1.Text = s.CartonaseEchipa1.ToString();
            textBoxCartonaseEchipa2.Text = s.CartonaseEchipa2.ToString();

            textBoxCornereEchipa1.Text = s.CornereEchipa1.ToString();
            textBoxCornereEchipa2.Text = s.CornereEchipa2.ToString();

            textBoxPenaltyuriEchipa1.Text = s.PenaltyuriEchipa1.ToString();
            textBoxPenaltyuriEchipa2.Text = s.PenaltyuriEchipa2.ToString();

            textBoxSuturiEchipa1.Text = s.SuturiEchipa1.ToString();
            textBoxSuturiEchipa2.Text = s.SuturiEchipa2.ToString();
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