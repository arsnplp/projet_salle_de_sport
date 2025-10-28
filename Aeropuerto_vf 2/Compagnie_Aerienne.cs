using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aeropuerto_vf
{
    internal class Compagnie_Aerienne
    {
        #region Attributs
        private string nom;
        private DateTime date_creation;
        private double chiffre_affaire;
        private int nombre_avion;
        private int nombre_pilote_attitré;
        #endregion
        // Décrire l'état de l'objet 

        #region Constructeur par defaut
        public Compagnie_Aerienne()
        {
            nom = "";
            date_creation = DateTime.MinValue;
            chiffre_affaire = 0;
            nombre_avion = 0;
            nombre_pilote_attitré = 0;
        }
        #endregion
        #region Constructeur
        public Compagnie_Aerienne(string nom, DateTime date_creation, double chiffre_affaire, int nombre_avion, int nombre_pilote_attitré)
        {
            
            this.nom = char.ToUpper(nom[0]) + nom.Substring(1).ToLower();
            this.date_creation = date_creation;
            this.chiffre_affaire = chiffre_affaire;
            this.nombre_avion = nombre_avion;
            this.nombre_pilote_attitré = nombre_pilote_attitré;
            
        }
        #endregion
        // Permettre l'initialisation des attributs

        #region Proprietes
        public string Nom { get { return nom; } set { nom = value; } }
        public DateTime Date_creation { get { return date_creation; } set { date_creation = value; } }
        public double Chiffre_affaire { get { return chiffre_affaire; } set { chiffre_affaire = value; } }
        public int Nombre_avion { get { return nombre_avion; } set { nombre_avion = value; } }
        public int Nombre_pilote_attitré { get { return nombre_pilote_attitré; } set { nombre_pilote_attitré = value; } }
        #endregion
        // Accès aux attributs en lecture et en ecriture 

    }
   
}
