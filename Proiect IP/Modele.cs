using System.Collections.Generic;

namespace Modele
{
    // IMeciObserver e subscriber
    public interface IMeciObserver
    {
        void ActualizeazaStatistici(IStatisticiMeci statistici);
    }

    public class Eveniment
    {
        public int Minut { get; set; }
        public string Tip { get; set; }
        public string Echipa { get; set; }
    }

    public interface IStatisticiMeci { 
        int ScorEchipa1 { get; }
        int ScorEchipa2 { get; }
    }

    // asa e mai usor de modificat pt tenis sau baschet
    public class StatisticiMeciFotbal: IStatisticiMeci
    {
        public int GoluriEchipa1, GoluriEchipa2;
        public int CartonaseEchipa1, CartonaseEchipa2;
        public int CornereEchipa1, CornereEchipa2;
        public int PenaltyuriEchipa1, PenaltyuriEchipa2;
        public int SuturiEchipa1, SuturiEchipa2;
        public int ScorEchipa1 => GoluriEchipa1;
        public int ScorEchipa2 => GoluriEchipa2;
    }

    public class StatisticiMeciHandbal: IStatisticiMeci
    {
        public int GoluriEchipa1, GoluriEchipa2;
        public int CartonaseEchipa1, CartonaseEchipa2;

        // la handbal exista eliminari de 2 minute fata de fotbal unde daca ai
        // primit rosu nu mai joci deloc
        public int EliminariEchipa1;
        public int EliminariEchipa2;
        public int ScorEchipa1 => GoluriEchipa1;
        public int ScorEchipa2 => GoluriEchipa2;
    }

    // Meci e Publisher
    public abstract class Meci {
        public int Id { get; set; }
        public string Data { get; set; }
        public string Echipa1 { get; set; }
        public string Echipa2 { get; set; }
        public string Descriere { get; set; }
        public abstract IStatisticiMeci Statistici { get; }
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

        protected void NotificaObservatori()
        { 
            foreach (var obs in observatori)
            {
                obs.ActualizeazaStatistici(Statistici);
            }
        }

        public abstract void ProceseazaEveniment(Eveniment ev);

        public override string ToString()
        {
            return $"{Echipa1} vs {Echipa2} ({Data})";
        }
    }
    
    public class MeciFotbal: Meci
    {
        private StatisticiMeciFotbal statistici = new StatisticiMeciFotbal();
        public override IStatisticiMeci Statistici => statistici;

        public override void ProceseazaEveniment(Eveniment ev)
        {
            bool e1 = ev.Echipa == Echipa1;

            if (ev.Tip == "Gol" || ev.Tip == "Gol (Penalty)")
            {
                if (e1) statistici.GoluriEchipa1++;
                else statistici.GoluriEchipa2++;
            }
            if (ev.Tip == "Cartonas Galben" || ev.Tip == "Cartonas Rosu")
            {
                if (e1) statistici.CartonaseEchipa1++;
                else statistici.CartonaseEchipa2++;
            }
            if (ev.Tip == "Corner")
            {
                if (e1) statistici.CornereEchipa1++;
                else statistici.CornereEchipa2++;
            }
            if (ev.Tip == "Sut pe poarta")
            {
                if (e1) statistici.SuturiEchipa1++;
                else statistici.SuturiEchipa2++;
            }
            if (ev.Tip == "Penalty Ratat" || ev.Tip == "Gol (Penalty)")
            {
                if (e1) statistici.PenaltyuriEchipa1++;
                else statistici.PenaltyuriEchipa2++;
            }

            NotificaObservatori();
        }
    }
    public class MeciHandbal : Meci
    {
        private StatisticiMeciFotbal statistici = new StatisticiMeciFotbal();
        public override IStatisticiMeci Statistici => statistici;

        public override void ProceseazaEveniment(Eveniment ev)
        {
            // if uri pt statistici handbal

            NotificaObservatori();
        }
    }

}
