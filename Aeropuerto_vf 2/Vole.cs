using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Aeropuerto_vf
{
    internal class Vole
    {
        private Compagnie_Aerienne comp;
        private string numero_vol;
        private Avion av;
        private DateTime heuredep;
        private string villeD;
        private string villeA;
        private int nbPlaces;
        private string piste;
        public Vole()
        {
            var comp = new List<Compagnie_Aerienne>();
            numero_vol = "";
            var av = new List<Avion>();
            heuredep = DateTime.MinValue;
            villeD = "";
            villeA = "";
            nbPlaces = 0;
            piste = "";
        }

        public Vole(Compagnie_Aerienne comp, string numero_vol, Avion av, DateTime heuredep, string villeD, string villeA, int nbPlaces, string piste)
        {
            this.comp = comp;
            this.numero_vol = numero_vol;
            this.av = av;
            this.heuredep = heuredep;
            this.villeD = villeD;
            this.villeA = villeA;
            this.nbPlaces = nbPlaces;
            this.piste = piste;
        }

        public Compagnie_Aerienne Comp { get { return comp; } set { comp = value; } }
        public string Numero_vol { get { return numero_vol; } set { numero_vol = value; } }
        public Avion Av { get { return av; } set { av = value; } }
        public DateTime Heuredep { get { return heuredep; } set { heuredep = value; } }
        public string VilleD { get { return villeD; } set { villeD = value; } }
        public string VilleA { get { return villeA; } set { villeA = value; } }
        public int NbPlaces { get { return nbPlaces; } set { nbPlaces = value; } }
        public string Piste { get { return piste; } set { piste = value; } }

    }
} 