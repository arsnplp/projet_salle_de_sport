using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aeropuerto_vf
{
    internal class Ticket
    {
        #region Attibuts
        private string nom;
        private string prenom;
        private string classe;
        private int age;
        private int numero_siege;
        private DateTime heuredep;
        private string destination;

        #endregion
        // Décrire l'état de l'objet

        #region Constructeur par defaut
        public Ticket()
        {
            nom = "";
            prenom = "";
            classe = "";
            age = 0;
            numero_siege = 0;
            heuredep = DateTime.MinValue;
            destination = "";

        }
        #endregion
        #region Constructeur
        public Ticket(string nom, string prenom, string classe, int age, int numero_siege, DateTime heuredep, string destination)
        {
            this.nom = nom;
            this.prenom = prenom;
            this.classe = classe;
            this.age = age;
            this.numero_siege = numero_siege;
            this.heuredep = heuredep;
            this.destination = destination;

        }
        #endregion
        // Permettre l'initialisation des attributs

        #region Proprietes
        public string Nom { get { return nom; } set { nom = value; } }
        public string Prenom { get { return prenom; } set { prenom = value; } }
        public string Classe { get { return classe; } set { classe = value; } }
        public int Age { get { return age; } set { age = value; } }
        public int Numero_siege { get { return numero_siege; } set { numero_siege = value; } }
        public DateTime Heuredep { get { return heuredep; } set { heuredep = value; } }
        public string Destination { get { return destination; } set { destination = value; } }

        #endregion
        // Accès aux attributs en lecture et en ecriture 


        public void AfficherTicket()
        {
            string t = "";
            t+="╔══════════════════════════════════╗\n";
            Console.WriteLine("║          BILLET D'AVION          ║");
            Console.WriteLine("║                                  ║");
            Console.WriteLine($"║ Nom      : {Nom,0}              ║");
            Console.WriteLine($"║ Prénom   : {Prenom,0}           ║");
            Console.WriteLine($"║ Classe   : {Classe,0}           ║");
            Console.WriteLine($"║ Âge      : {Age,0}              ║");
            Console.WriteLine($"║ Siège    : {Numero_siege,0}     ║");
            Console.WriteLine($"║ Départ   : {Heuredep,0}         ║");
            Console.WriteLine($"║ Destination : {Destination,0}   ║");
            Console.WriteLine("║                                  ║");
            Console.WriteLine("╚══════════════════════════════════╝");
        }
    }
}