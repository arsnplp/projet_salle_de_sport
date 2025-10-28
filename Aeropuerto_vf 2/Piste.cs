using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aeropuerto_vf
{
    internal class Piste
    {
        #region Attributs
        public string NumeroPiste { get; set; }
        public DateTime HeureUtilisation { get; set; }


        #endregion
        // Décrire l'état de l'objet 

        #region Constructeur par defaut 
        public Piste()
        {
            NumeroPiste = "";
            HeureUtilisation = DateTime.Now;
        }
        #endregion
        #region Constructeur
        public Piste(string numeroPiste, DateTime heureUtilisation)
        {
            NumeroPiste = numeroPiste;
            HeureUtilisation = heureUtilisation;
        }
        #endregion
        // Permettre l'initialisation des attributs

        #region Proprietes

        #endregion
        // Accès aux attributs en lecture et en ecriture 
        public bool PisteEstUtilisee(string nomPiste, DateTime heureRecherchee)
        {
            try
            {
                
                string[] lignes = File.ReadAllLines("ListeVols.txt");

                
                foreach (string ligne in lignes)
                {
                    
                    string[] elements = ligne.Split(';');

                    // Vérifier si le nombre d'éléments est suffisant
                    if (elements.Length >= 14)
                    {
                        
                        string heureDepartStr = elements[9];
                        string pisteAssocieeStr = elements[13];

                        
                        if (DateTime.TryParse(heureDepartStr, out DateTime heureDepart))
                        {
                            // Comparer l'heure recherchée avec l'heure de départ
                            if (heureDepart == heureRecherchee)
                            {
                                // Comparer la piste associée avec la piste en paramètre
                                if (pisteAssocieeStr.Equals(nomPiste, StringComparison.OrdinalIgnoreCase))
                                {
                                    
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Gérer les exceptions, par exemple, en journalisant l'erreur
                Console.WriteLine($"Une erreur s'est produite : {ex.Message}");
            }

            // La piste n'est pas utilisée à l'heure spécifiée
            return false;
        }
        // Méthode pour vérifier les conflits d'horaire avec d'autres vols

    }
}
