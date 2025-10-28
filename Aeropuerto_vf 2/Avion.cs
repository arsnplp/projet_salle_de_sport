using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aeropuerto_vf
{
    internal class Avion
    {
        #region Attributs 
        private string marque;
        private string modele;
        private string immatriculation;
        private string numero_vol;

        private DateTime mise_service;
        #endregion 
        // Décrire l'état de l'objet 

        #region Constructeur par defaut
        public Avion()
        {
            marque = "";
            modele = "";
            immatriculation = "";
            numero_vol = "";
            mise_service = DateTime.MinValue;
        }
        #endregion 
        #region Constructeur
        public Avion(string marque, string modele, string immatriculation, string numero_vol, DateTime mise_service)
        {
            this.marque = marque;
            this.modele = modele;
            this.immatriculation = immatriculation;
            this.numero_vol = numero_vol;

            this.mise_service = mise_service;
        }
        #endregion 
        // Permettre l'initialisation des attributs

        #region Proprietes
        public string Marque { get { return marque; } set { marque = value; } }
        public string Modele { get { return modele; } set { modele = value; } }
        public string Immatriculation { get { return immatriculation; } set { immatriculation = value; } }
        public string Numero_vol { get { return numero_vol; } set { numero_vol = value; } }
        public DateTime Mise_service { get { return mise_service; } set { mise_service = value; } }
        #endregion
        // Accès aux attributs en lecture et en ecriture 
    }

}
