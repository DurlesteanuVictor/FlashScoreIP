using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Proiect_IP
{
    // Putem genera random meciurile(fara xml):
    // de ex o echipa este mai defensiva sau ofensiva
    // si cu atributele astea generam ca la ms probabilitati: goluri, cartonase (
    // o echipa are atributul ofensiv foarte mare => Prob(atribut) ~ 1 => "GOOOOOOL")
    // Daca se intalnesc 2 echipe ofensive se dau multe goluri
    // Daca se intalesc 2 echipe defensive o sa fie multe cornere si 1-2 goluri
    // Practic se genereaza de parca ambele echipe ar juca "singure"
    // si asa nici nu mai tb stocate toate proprietatile meciului:
    // ca doar incrementam direct textBox-u de pe form
    internal class DataManager
    {
        public static List<Modele.Meci> ToateMeciurile { get; set; } =
            new List<Modele.Meci>();
        public static List<int> Idfavorite = new List<int>();
        public static void IncarcaMeciuriDinXML(string caleFisier)
        {
            ToateMeciurile.Clear();
            XDocument doc = XDocument.Load(caleFisier);
            foreach (XElement meciElement in doc.Descendants("Meci"))
            {
                Modele.Meci m = new Modele.Meci();
                m.Id = int.Parse(meciElement.Attribute("id").Value);
                m.Data = meciElement.Element("Data").Value;
                m.Echipa1 = meciElement.Element("Echipa1").Value;
                m.Echipa2 = meciElement.Element("Echipa2").Value;
                m.Descriere = meciElement.Element("Descriere").Value;
                foreach (XElement evElement in meciElement.Descendants(
                    "Eveniment"))
                {
                    m.EvenimenteleMeciului.Add(new Modele.Eveniment
                    {
                        Minut = int.Parse(
                            evElement.Attribute("minut").Value),
                        Tip = evElement.Attribute("tip").Value,
                        Echipa = evElement.Attribute("echipa").Value
                    });
                }
                ToateMeciurile.Add(m);
            }
        }
    }
}