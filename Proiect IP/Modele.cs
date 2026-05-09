using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proiect_IP
{
    public class Modele
    {
        // IMeciObserver e subscriber
        public interface IMeciObserver
        {
            void ActualizeazaStatistici(Meci meci);
        }

        public class Eveniment
        {
            public int Minut { get; set; }
            public string Tip { get; set; }
            public string Echipa { get; set; }
        }

        // Meci e Publisher
        public class Meci
        {
            // nu mai bine incapsulez toate proprietatile astea intr un struct
            // sau eventual iterator array backed (tabla virtuala lab9 pag 15)
            public int Id { get; set; }
            public string Data { get; set; }
            public string Echipa1 { get; set; }
            public string Echipa2 { get; set; }
            public string Descriere { get; set; }

            public int GoluriEchipa1 { get; set; } = 0;
            public int GoluriEchipa2 { get; set; } = 0;
            public int CartonaseEchipa1 { get; set; } = 0;
            public int CartonaseEchipa2 { get; set; } = 0;
            public int CornereEchipa1 { get; set; } = 0;
            public int CornereEchipa2 { get; set; } = 0;
            public int PenaltyuriEchipa1 { get; set; } = 0;
            public int PenaltyuriEchipa2 { get; set; } = 0;
            public int SuturiEchipa1 { get; set; } = 0;
            public int SuturiEchipa2 { get; set; } = 0;

            public List<Eveniment> EvenimenteleMeciului { get; set; } =
                new List<Eveniment>();

            // lista de subscriberi
            private List<IMeciObserver> observatori = new
                List<IMeciObserver>();

            public void Aboneaza(IMeciObserver obs)
            {
                if (!observatori.Contains(obs)) observatori.Add(obs);
            }

            public void Dezaboneaza(IMeciObserver obs)
            {
                observatori.Remove(obs);
            }

            private void NotificaObservatori()
            {
                foreach (var obs in observatori)
                {
                    obs.ActualizeazaStatistici(this);
                }
            }

            public void ProceseazaEveniment(Eveniment ev)
            {
                if (ev.Tip == "Gol" || ev.Tip == "Gol (Penalty)")
                {
                    if (ev.Echipa == Echipa1) GoluriEchipa1++;
                        else GoluriEchipa2++;
                }
                if (ev.Tip == "Cartonas Galben" || ev.Tip == "Cartonas Rosu")
                {
                    if (ev.Echipa == Echipa1) CartonaseEchipa1++; 
                        else CartonaseEchipa2++;
                }
                if (ev.Tip == "Corner")
                {
                    if (ev.Echipa == Echipa1) CornereEchipa1++; 
                        else CornereEchipa2++;
                }
                if (ev.Tip == "Sut pe poarta")
                {
                    if (ev.Echipa == Echipa1) SuturiEchipa1++; 
                        else SuturiEchipa2++;
                }
                if (ev.Tip == "Penalty Ratat" || ev.Tip == "Gol (Penalty)")
                {
                    if (ev.Echipa == Echipa1) PenaltyuriEchipa1++; 
                        else PenaltyuriEchipa2++;
                }
                
                NotificaObservatori();
            }

            public override string ToString()
            {
                return $"{Echipa1} vs {Echipa2} ({Data})";
            }
        }
    }
}
