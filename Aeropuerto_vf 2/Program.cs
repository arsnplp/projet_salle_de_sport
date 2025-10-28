using Aeropuerto_vf;
using System.Collections;
using System.IO;




class program
{

    static void Main()
    {
        string choix = "";  // Variable pour stocker le choix de l'utilisateur

        // Demande à l'utilisateur de se connecter en tant qu'administrateur ou utilisateur
        while (choix != "1" && choix != "2")
        {
            Console.Clear();

            Console.WriteLine(@"
░░      ░░       ░░  ░░░░  ░        ░   ░░░  ░        ░░      ░░        ░       ░░░      ░░        ░░      ░░       ░░
▒  ▒▒▒▒  ▒  ▒▒▒▒  ▒   ▒▒   ▒▒▒▒  ▒▒▒▒    ▒▒  ▒▒▒▒  ▒▒▒▒  ▒▒▒▒▒▒▒▒▒▒  ▒▒▒▒  ▒▒▒▒  ▒  ▒▒▒▒  ▒▒▒▒  ▒▒▒▒  ▒▒▒▒  ▒  ▒▒▒▒  ▒
▓  ▓▓▓▓  ▓  ▓▓▓▓  ▓        ▓▓▓▓  ▓▓▓▓  ▓  ▓  ▓▓▓▓  ▓▓▓▓▓      ▓▓▓▓▓  ▓▓▓▓       ▓▓  ▓▓▓▓  ▓▓▓▓  ▓▓▓▓  ▓▓▓▓  ▓       ▓▓
█        █  ████  █  █  █  ████  ████  ██    ████  ██████████  ████  ████  ███  ██        ████  ████  ████  █  ███  ██
█  ████  █       ██  ████  █        █  ███   █        ██      █████  ████  ████  █  ████  ████  █████      ██  ████  █    
");
            Console.WriteLine(@"
░  ░░░░  ░░      ░░        ░       ░░░      ░░
▒  ▒▒▒▒  ▒  ▒▒▒▒▒▒▒  ▒▒▒▒▒▒▒  ▒▒▒▒  ▒  ▒▒▒▒▒▒▒
▓  ▓▓▓▓  ▓▓      ▓▓      ▓▓▓       ▓▓▓      ▓▓
█  ████  ███████  █  ███████  ███  ████████  █
██      ███      ██        █  ████  ██      ██");










            choix = Console.ReadLine();  // Récupère l'entrée de l'utilisateur
        }

        // Liste des vols
        List<string> ListeVols = new List<string>();

        // Boucle principale pour gérer les actions de l'utilisateur jusqu'à ce qu'il saisisse "quitter"
        while (choix != "quitter")
        {
            if (choix == "1")  // Si l'utilisateur est un administrateur
            {
                Console.Clear();
                Console.WriteLine(@"

  __       _      ____   _____   _____ _   _  
 /_ |  _  | |    / __ \ / ____| |_   _| \ | | 
  | | (_) | |   | |  | | |  __    | | |  \| | 
  | |     | |   | |  | | | |_ |   | | | . ` | 
  | |  _  | |___| |__| | |__| |  _| |_| |\  | 
  |_| (_) |______\____/ \_____| |_____|_| \_| 
                                              
                                              
");
                Console.WriteLine(@"

  ___         _____ _____ _____ _   _   _____ _   _  
 |__ \   _   / ____|_   _/ ____| \ | | |_   _| \ | | 
    ) | (_) | (___   | || |  __|  \| |   | | |  \| | 
   / /       \___ \  | || | |_ | . ` |   | | | . ` | 
  / /_   _   ____) |_| || |__| | |\  |  _| |_| |\  | 
 |____| (_) |_____/|_____\_____|_| \_| |_____|_| \_| 
                                                     
                                                     
");
                choix = Console.ReadLine();
                while (choix != "1" && choix != "2")
                {
                    choix = Console.ReadLine();
                }
                if (choix == "1")  // Si l'administrateur choisit de se connecter
                {
                    Connection(choix);  // Appel d'une fonction pour la connexion
                    Console.Clear();
                    Console.WriteLine(@"

  _  _          _____                _         ______ _       
 | || |    _   / ____|              | |       |  ____| |      
 | || |_  (_) | |     _ __ ___  __ _| |_ ___  | |__  | |_   _ 
 |__   _|     | |    | '__/ _ \/ _` | __/ _ \ |  __| | | | | |
    | |    _  | |____| | |  __/ (_| | ||  __/ | |    | | |_| |
    |_|   (_)  \_____|_|  \___|\__,_|\__\___| |_|    |_|\__, |
                                                         __/ |
                                                        |___/ 
");
                    Console.WriteLine(@"

  _____       _____       _      _          _____                                  _      
 | ____|  _  |  __ \     | |    | |        / ____|                                (_)     
 | |__   (_) | |  | | ___| | ___| |_ ___  | |     ___  _ __ ___  _ __   __ _ _ __  _  ___ 
 |___ \      | |  | |/ _ \ |/ _ \ __/ _ \ | |    / _ \| '_ ` _ \| '_ \ / _` | '_ \| |/ _ \
  ___) |  _  | |__| |  __/ |  __/ ||  __/ | |___| (_) | | | | | | |_) | (_| | | | | |  __/
 |____/  (_) |_____/ \___|_|\___|\__\___|  \_____\___/|_| |_| |_| .__/ \__,_|_| |_|_|\___|
                                                                | |                       
                                                                |_|                       
");
                    Console.WriteLine(@"

    __        _____       _      _         ______ _       
   / /    _  |  __ \     | |    | |       |  ____| |      
  / /_   (_) | |  | | ___| | ___| |_ ___  | |__  | |_   _ 
 | '_ \      | |  | |/ _ \ |/ _ \ __/ _ \ |  __| | | | | |
 | (_) |  _  | |__| |  __/ |  __/ ||  __/ | |    | | |_| |
  \___/  (_) |_____/ \___|_|\___|\__\___| |_|    |_|\__, |
                                                     __/ |
                                                    |___/ 
");
                    choix = Console.ReadLine();
                    while (choix != "4" && choix != "5" && choix != "6")
                    {
                        choix = Console.ReadLine();
                    }
                    if (choix == "4")
                    {
                        Console.Clear();
                        Cree_un_vol();  // Création d'un vol
                    }
                    else if (choix == "5")
                    {
                        Console.Clear();
                        DemandeSuppComp();  // Demande de suppression d'une compagnie
                    }
                    else if (choix == "6")
                    {
                        Console.Clear();
                        DemandeSuppVol();  // Demande de suppression d'un vol
                        
                    }
                    Console.WriteLine("Write 'quitter' to go back.");
                    while (choix != "quitter")
                    {
                        choix = Console.ReadLine();
                    }
                }
                else if (choix == "2")  // Si l'administrateur choisit de s'inscrire
                {
                    Console.Clear();
                    Code();
                    Cree_un_compte();  // Création d'un compte
                    Console.WriteLine("Write 'quitter' to go back.");
                    while (choix != "quitter")
                    {
                        choix = Console.ReadLine();
                    }
                }
            }
            else if (choix == "2")  // Si l'utilisateur est un simple utilisateur
            {
                Console.Clear();
                Console.WriteLine(@"
  __       _      ____   _____   _____ _   _  
 /_ |  _  | |    / __ \ / ____| |_   _| \ | | 
  | | (_) | |   | |  | | |  __    | | |  \| | 
  | |     | |   | |  | | | |_ |   | | | . ` | 
  | |  _  | |___| |__| | |__| |  _| |_| |\  | 
  |_| (_) |______\____/ \_____| |_____|_| \_| ");


                Console.WriteLine(@"
  ___         _____ _____ _____ _   _   _____ _   _  
 |__ \   _   / ____|_   _/ ____| \ | | |_   _| \ | | 
    ) | (_) | (___   | || |  __|  \| |   | | |  \| | 
   / /       \___ \  | || | |_ | . ` |   | | | . ` | 
  / /_   _   ____) |_| || |__| | |\  |  _| |_| |\  | 
 |____| (_) |_____/|_____\_____|_| \_| |_____|_| \_|");
                choix = Console.ReadLine();
                while (choix != "1" && choix != "2")
                {
                    choix = Console.ReadLine();
                }
                if (choix == "1")  // Si l'utilisateur choisit de se connecter
                {
                    ConnectionUsers(choix, ListeVols);  // Connexion pour les utilisateurs


                    Console.WriteLine("Write 'quitter' to go back.");
                    while (choix != "quitter")
                    {
                        choix = Console.ReadLine();
                    }
                }
                else if (choix == "2")  // Si l'utilisateur choisit de s'inscrire
                {
                    Cree_un_compte_Users();  // Création d'un compte utilisateur
                    Console.WriteLine("Write 'quitter' to go back.");
                    while (choix != "quitter")
                    {
                        choix = Console.ReadLine();
                    }
                }
            }
        }
        Main();  // Redémarrage de la fonction Main() (récursivité)
    }


    /*
    static void SupprimerVol(string destination, DateTime heureDepart)
    {
        
        string cheminFichier = "ListeVols.txt";

        string[] lignes = File.ReadAllLines(cheminFichier);

        // Rechercher la ligne correspondant au vol
        bool volTrouve = false;
        for (int i = 0; i < lignes.Length; i++)
        {
            string[] elements = lignes[i].Split(';');
            if (elements.Length == 14 && elements[7] == destination && elements[9] == heureDepart.ToString("HH:mm"))
            {
                volTrouve = true;
                // Supprimer la ligne ( ca laisse quand meme une ligne vide )
                lignes[i] = null;
                
                break;
            }
        }


        if (volTrouve)
        {
            // Enregistrer les modifications dans le fichier
            File.WriteAllLines(cheminFichier, lignes);
            Console.WriteLine("Vol supprimé avec succès.");
        }
        else
        {
            Console.WriteLine("Vol non trouvé.");
        }
    }

    */
    static void SupprimerVol(string destination, DateTime heureDepart)
    {
        string cheminFichier = "ListeVols.txt";

        string[] lignes = File.ReadAllLines(cheminFichier);

        // Utiliser une liste pour stocker les lignes dedans
        List<string> nouvellesLignes = new List<string>();

        // Rechercher la ligne pr le vole
        for (int i = 0; i < lignes.Length; i++)
        {
            string[] elements = lignes[i].Split(';');
            if (elements.Length == 14 && elements[7] == destination && elements[9] == heureDepart.ToString("HH:mm"))
            {
                // ajoute pas si le vol est trouver
                continue;
            }

            // Ajouter les lignes non liées au vol à la liste
            nouvellesLignes.Add(lignes[i]);
        }

        // Écrire les lignes dans le fichier,
        File.WriteAllLines(cheminFichier, nouvellesLignes.ToArray());
    }


    public static void CreeTicket(DateTime Heur, string destination, string NomBlocNote)
    {
        Console.Clear();
        Console.WriteLine("Complete the following information");
        string boite;
        int boiteDeInt;
        Ticket t = new Ticket();
        Console.Write("firstname : ");
        boite = Console.ReadLine(); // info client pour crée un ticket 
        t.Nom = boite;
        Console.Write("lastname : ");
        boite = Console.ReadLine();
        t.Prenom = boite;
        Console.WriteLine("Choose your class \n 1 : Business \n 2 : Classic \n 3 : Eco"); // choix de la classe du billet
        boite = Console.ReadLine();
        while (boite != "1" && boite != "2" && boite != "3")
        {
            Console.WriteLine("Your choice can only be 1,2 or 3");
            boite = Console.ReadLine();
        }
        if (boite == "1")
        {
            Console.WriteLine("You should pay : 10022.75 $"); // tarif en fonction de la classe 
        }
        if (boite == "2")
        {
            Console.WriteLine("You should pay : 4022.75 $");
        }
        if (boite == "3")
        {
            Console.WriteLine("You should pay 21.5 $");
        }
        t.Classe = boite;

        int age;
        bool isValidAge = false;
        while (!isValidAge)
        {
            Console.Write("Age : ");
            string userInput = Console.ReadLine(); // info complémentaire 

            if (int.TryParse(userInput, out age))
            {
                if (age >= 0 && age <= 100)
                {
                    isValidAge = true;
                    t.Age = age;
                }
                else
                {
                    Console.WriteLine("Veuillez entrer un entier entre 0 et 100.");
                }
            }
            else
            {
                Console.WriteLine("Veuillez entrer un entier valide.");
            }
        }

        //Regarder si ,le bloc note de la destination existe
        //si oui => afficher les place restante
        // suprimer la place qu il a choisie du bloc note




        int NombreDeSiege = 0;
        int NumSiege;
        bool isValidnum = false;
        while (!isValidnum)
        {
            //peut etre add un console clear
            Console.WriteLine("Voici la liste des place disponible");
            string filePath = NomBlocNote; // Nom du fichier bloc-note

            try
            {
                // Vérifier si le fichier existe
                if (File.Exists(filePath))
                {
                    // Lecture du fichier ligne par ligne
                    string[] lines = File.ReadAllLines(filePath);

                    // Affichage du contenu avec les numéros de ligne
                    int Taille = lines.Length / 2;
                    Console.WriteLine("      ---");
                    Console.WriteLine("      ----");
                    Console.WriteLine("      ----");
                    Console.WriteLine("      ------");
                    Console.WriteLine("      -------");
                    Console.WriteLine("      --------");
                    Console.WriteLine("      ---------");
                    Console.WriteLine("      ---------");
                    Console.WriteLine("---------------------------------------------------");
                    Console.WriteLine("      ");
                    for (int i = 0; i < Taille; i++)
                    {
                        Console.Write($"{lines[i]}" + " | ");

                    }
                    Console.WriteLine();
                    Console.WriteLine("      ");
                    for (int i = Taille; i < 2 * Taille; i++)
                    {
                        Console.Write($"{lines[i]}" + " | ");
                    }
                    Console.WriteLine("");
                    Console.WriteLine("---------------------------------------------------");
                    Console.WriteLine("      ---------");
                    Console.WriteLine("      ---------");
                    Console.WriteLine("      --------");
                    Console.WriteLine("      -------");
                    Console.WriteLine("      ------");
                    Console.WriteLine("      ----");
                    Console.WriteLine("      ----");
                    Console.WriteLine("      ---");
                }
                else
                {
                    Console.WriteLine("The File doesn't exit.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Something wrong : {ex.Message}");
            }

            Console.Write("Siege Number : ");
            string userInput = Console.ReadLine();

            if (int.TryParse(userInput, out NumSiege))
            {
                if (NumSiege >= 0 && NumSiege <= 200)
                {

                    if (PlaceDisponible(NumSiege, NomBlocNote) == true)
                    {
                        isValidnum = true;
                        ChoisirPlace(NumSiege, NomBlocNote);
                        t.Numero_siege = NumSiege;
                    }

                    else
                    {
                        Console.WriteLine("The place is already taken, select one available");
                    }
                }
                else
                {
                    Console.WriteLine("Please enter an integer between 0 and " + NombreDeSiege + ".");
                }
            }
            else
            {
                Console.WriteLine("Please enter a valid integer.");
            }
        }

        t.Heuredep = Heur;
        t.Destination = destination;                     // crée un ticket puis utilise la classe ticket
        string NomPrenom = t.Nom + t.Prenom;
        MetTicketDansBlocNote(t, NomPrenom);

    }
    static bool PlaceDisponible(int numeroPlace, string BlocNote)
    {

        string filePath = BlocNote;

        try
        {
            // Vérifier si le fichier existe
            if (File.Exists(filePath))
            {

                string[] lines = File.ReadAllLines(filePath);


                if (numeroPlace > 0 && numeroPlace <= lines.Length)
                {
                    string place = lines[numeroPlace - 1]; // La numérotation des places commence à 1

                    // Vérifier si la place est marquée comme "dispo"
                    if (place.Trim().EndsWith("dispo"))
                    {
                        return true; // La place est disponible
                    }
                }
                else
                {
                    Console.WriteLine("Numéro de place invalide.");
                }
            }
            else
            {
                Console.WriteLine("Notepad file does not exist.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Something went wrong : {ex.Message}");
        }

        return false; // La place n'est pas disponible ou une erreur est survenue
    }
    static void ChoisirPlace(int numeroPlace, string NomBlocNote)
    {
        string filePath = NomBlocNote; // Nom du fichier bloc-note

        try
        {
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                bool PlaceChoisi = false;
                // Vérification de la validité du numéro de place
                while (PlaceChoisi == false)
                {
                    if (numeroPlace > 0 && numeroPlace <= lines.Length)
                    {
                        lines[numeroPlace - 1] = lines[numeroPlace - 1].Replace("dispo", "prise");

                        // Reecrire toutes les ligne dans le fichier
                        File.WriteAllLines(filePath, lines);

                        Console.WriteLine($"The place {numeroPlace} was marked as taken.");

                        PlaceChoisi = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid seat number.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Notepad file does not exist.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Something went wrong : {ex.Message}");
        }

    }

    //method pour cree un blocknotee qui contient les place de l'avion

    static void CreerBlocNote(string nomFichier, int nombrePlaces)//creee les bloc note pour les places
    {
        try
        {
            // Création d'un chemin complet pour le fichier
            string cheminComplet = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nomFichier);

            // Utilisation de StreamWriter pour créer le fichier
            using (StreamWriter writer = new StreamWriter(cheminComplet, false)) // false pour écraser si le fichier existe
            {
                for (int i = 1; i <= nombrePlaces; i++)
                {
                    writer.WriteLine($"{i};dispo");
                }
            }

            Console.WriteLine($"The notepad file '{nomFichier}' with {nombrePlaces} places was successfully created !");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while creating the notebook file : {ex.Message}");
        }
    }
    /*
        static void MetTicketDansBlocNote(Ticket t,string NomPrenom)
        {
            try
            {
                NomPrenom = NomPrenom + ".txt";
                // Création d'un chemin complet pour le fichier
                string cheminComplet = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, NomPrenom);

                // Utilisation de StreamWriter pour créer le fichier
                using (StreamWriter writer = new StreamWriter(cheminComplet, true))
                {
                    //ecrir le ticket
                    writer.Write("nom: " + t.Nom + "prenom: " + t.Prenom + "classe: " + t.Classe + "age: " + t.Age + "numero siege: " + t.Numero_siege + "heur de depart" + t.Heuredep + "destination: " + t.Destination);
                }

                Console.WriteLine($"Le fichier bloc-note '{NomPrenom}' a été créé avec succès !");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Une erreur s'est produite lors de la création du fichier bloc-note : {ex.Message}");
            }
        }

        static void AfficherTicket(string NomPrenom)
        {
            try
            {
                NomPrenom = NomPrenom + ".txt";
                string contenu = File.ReadAllText(NomPrenom);
                Console.WriteLine(contenu);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Le fichier spécifié est introuvable.");
            }
            catch (Exception e)
            {
                Console.WriteLine("Une erreur est survenue : " + e.Message);
            }
        }
        */
    static List<Ticket> tickets = new List<Ticket>();

    static void AjouterTicket(Ticket ticket)
    {
        tickets.Add(ticket);
    }

    static void MetTicketDansBlocNote(Ticket t, string NomPrenom)
    {
        try
        {
            NomPrenom = NomPrenom + ".txt";
            string cheminComplet = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, NomPrenom); // crée un chemin pour le fichierr 

            using (StreamWriter writer = new StreamWriter(cheminComplet, true))
            {
                writer.WriteLine("Nom: " + t.Nom);
                writer.WriteLine("Prénom: " + t.Prenom);
                writer.WriteLine("Classe: " + t.Classe);
                writer.WriteLine("Âge: " + t.Age);
                writer.WriteLine("Numéro de siège: " + t.Numero_siege);
                writer.WriteLine("Heure de départ: " + t.Heuredep);
                writer.WriteLine("Destination: " + t.Destination);
                writer.WriteLine();
            }

            Console.WriteLine($"The notepad file '{NomPrenom}' was successfully created !");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while creating the notebook file : {ex.Message}");
        }
    }

    static void AfficherTicket(string NomPrenom)
    {
        try
        {
            NomPrenom = NomPrenom + ".txt";
            string contenu = File.ReadAllText(NomPrenom);
            Console.WriteLine($"File contents '{NomPrenom}':\n{contenu}");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("The specified file can not be found.");
        }
        catch (Exception e)
        {
            Console.WriteLine("An error has occurred : " + e.Message);
        }
    }

    //ASCII avec les info du client 


    public static void AfficherVoles(List<string> ListeVols)
    {
        string choix = "";
        Console.WriteLine("Here is the list of planned flights.");
        string cheminFichier = "Vol.txt";

        // Vérifier si le fichier existe
        if (File.Exists(cheminFichier))
        {
            // Lire toutes les lignes du fichier dans un tableau de chaînes de caractère
            string[] lignes = File.ReadAllLines(cheminFichier);

            // Ajoute chaque ligne à notre liste existante ListeVols

            foreach (string ligne in lignes)
            {
                ListeVols.Add(ligne);
            }

            // Afficher les éléments de la liste
            foreach (string ligne in ListeVols)
            {
                Console.WriteLine(ligne);
                Thread.Sleep(200);
            }
        }
        Console.WriteLine("Write the name of the destination of your choice or 'quitter' to exit");
        choix = Console.ReadLine();
        choix = char.ToUpper(choix[0]) + choix.Substring(1).ToLower(); // convertit le string avec une la 1er lettre majuscules 

        bool EstDansLaListe = false;
        string[] lign = File.ReadAllLines(cheminFichier);
        foreach (string ligne in lign)//lignes contient toutes les destination
        {
            if (ligne == choix)
            {
                EstDansLaListe = true;
            }
        }

        if (EstDansLaListe == true)
        {
            List<string> AllSameDesti = null;
            Console.WriteLine("Tres bon choix");
            AllSameDesti = new List<string>();                      // crée une liste temporaire pour afficher es destination
            string[] fichier = File.ReadAllLines("ListeVols.txt");
            foreach (string line in fichier)
            {
                string[] scan = line.Split(";");
                if (scan[1] == choix)
                {
                    AllSameDesti.Add(line);             // Ajoute les destinations a la suite dans la liste 
                }

            }
            foreach (string lig in AllSameDesti)
            {
                Console.WriteLine(lig);                 // Ecris les destinations pour l'utilisateur

                Thread.Sleep(200);
            }
            string Filetempo = "Filetempo.txt";
            using (StreamWriter tempo = new StreamWriter(Filetempo))
            {
                foreach (string a in AllSameDesti)
                {
                    tempo.WriteLine(a);                 // Rempli la liste temporaire 
                }

            }


        }
        else
        {
            Console.WriteLine("This destination is not in the list");

        }

    }
    // pour securiser les saisie


    static string ObtenirChaineNonVide(string invite)
    {
        string saisieUtilisateur;
        do
        {
            Console.Write(invite);
            saisieUtilisateur = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(saisieUtilisateur));
        return saisieUtilisateur;
    }

    // saisie sécurisée de type DateTime
    static DateTime ObtenirDateHeure(string invite)
    {
        DateTime saisieUtilisateur;
        while (!DateTime.TryParseExact(ObtenirChaineNonVide(invite), "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out saisieUtilisateur))
        {
            Console.WriteLine("Format de date invalide. Veuillez utiliser le format YYYY-MM-DD.");
        }
        return saisieUtilisateur;
    }

    // saisie sécurisée de type double
    static double ObtenirDouble(string invite)
    {
        double saisieUtilisateur;
        while (!double.TryParse(ObtenirChaineNonVide(invite), out saisieUtilisateur))
        {
            Console.WriteLine("Saisie invalide. Veuillez entrer un nombre valide.");
        }
        return saisieUtilisateur;
    }

    // saisie sécurisée de type int
    static int ObtenirEntier(string invite)
    {
        int saisieUtilisateur;
        while (!int.TryParse(ObtenirChaineNonVide(invite), out saisieUtilisateur))
        {
            Console.WriteLine("Saisie invalide. Veuillez entrer un nombre valide.");
        }
        return saisieUtilisateur;
    }

    public static void Cree_un_vol()
    {

        // Cree une instance de compagnie aerienne, avion
        Compagnie_Aerienne compagnie = new Compagnie_Aerienne();
        Avion avion = new Avion();


        Console.WriteLine("Enter the airline company details:");

        // Saisie sécurisée pour le nom de la compagnie
        compagnie.Nom = ObtenirChaineNonVide("Nom : ");
        compagnie.Date_creation = ObtenirDateHeure("Date de création (AAAA-MM-JJ) : ");
        compagnie.Chiffre_affaire = ObtenirDouble("Chiffre d'affaires : ");
        compagnie.Nombre_avion = ObtenirEntier("Nombre d'avions : ");
        compagnie.Nombre_pilote_attitré = ObtenirEntier("Nombre de pilotes attitrés : ");
        Compagnie_Aerienne ca = new Compagnie_Aerienne(compagnie.Nom, compagnie.Date_creation, compagnie.Chiffre_affaire, compagnie.Nombre_avion, compagnie.Nombre_pilote_attitré);

        Console.Clear();

        // demande a l'utilisateur les informations d'un avion

        Console.WriteLine("\nEnter the airplane details:");
        avion.Marque = ObtenirChaineNonVide("Marque : ");
        avion.Modele = ObtenirChaineNonVide("Modèle : ");
        avion.Immatriculation = ObtenirChaineNonVide("Numéro d'immatriculation : ");
        avion.Numero_vol = ObtenirChaineNonVide("Numéro de vol : ");
        avion.Mise_service = ObtenirDateHeure("Date de mise en service (AAAA-MM-JJ) : ");

        Console.Clear();
        // demande des informations en plus 
        Console.WriteLine("\nEnter additional flight details:");
        Console.Write("Departure Time (HH:mm): ");
        DateTime heureDep;
        while (!DateTime.TryParseExact(Console.ReadLine(), "HH:mm", null, System.Globalization.DateTimeStyles.None, out heureDep))
        {
            Console.WriteLine("Invalid time format. Please use HH:mm format.");
        }

        Console.Write("Departure City: ");
        string villeDepart = Console.ReadLine();
        villeDepart = char.ToUpper(villeDepart[0]) + villeDepart.Substring(1).ToLower(); // demande ville depart
        Console.Write("Arrival City: ");
        string villeArrivee = Console.ReadLine();
        villeArrivee = char.ToUpper(villeArrivee[0]) + villeArrivee.Substring(1).ToLower();// demande ville arrivée
        Console.Write("Number of Passengers: ");
        int nbPLaces = int.Parse(Console.ReadLine());   // demande nombre place
        Console.Write("Name of the blocNote (Destination+Heur): "); 
        string NomFichier = $"{Console.ReadLine()}.txt";

        CreerBlocNote(NomFichier, nbPLaces);
        Console.Write("Track number: ");
        string Piste = Console.ReadLine();          // demande la piste a utilise pour le vol 
        Piste P = new Piste(Piste, heureDep);
        bool boule = P.PisteEstUtilisee(Piste, heureDep);
        while (boule == true)
        {
            Console.WriteLine("The track is already used");   // verif si la piste est utilise a cette heure ci 
            Piste = Console.ReadLine();
            boule = P.PisteEstUtilisee(Piste, heureDep);
        }

        // Exemple d'utilisation de la méthode PisteEstUtilisee

        Console.Write("Flight Number: ");
        string numero_vol = Console.ReadLine(); // demande le numero de vol 


        Vole vol = new Vole(compagnie, numero_vol, avion, heureDep, villeDepart, villeArrivee, nbPLaces, Piste); // crée et initialise un vol
        Console.Clear();
        // remplie l'historique de vol 
        using (StreamWriter c = new StreamWriter("ListeVols.txt", true))
        {
            c.WriteLine($"Compagnie Aérienne;{compagnie.Nom};Numéro de Vol;{vol.Numero_vol};Départ;{vol.VilleD};Arrivée;{vol.VilleA};Heure de départ;{vol.Heuredep:HH:mm};Nombre de passagers;{vol.NbPlaces};Track;{vol.Piste}");
        }
        using (StreamWriter villedep = new StreamWriter("Vol.txt", true))
        {
            villedep.WriteLine(vol.VilleD);
        }
        Console.WriteLine("\nFlight created successfully!");
        RepertorierVolParCompagnieAerienne(vol, ca);
        Main();
    }


    #region Finito

    public static void Code()
    {

        // Initialise un code secret que l'entreprise communique afin de securisée le tout 
        int code = 0;
        Console.WriteLine("Veuillez entrez le code secret que votre entreprise vous a fourni.");
        Thread.Sleep(10000);
        Console.WriteLine("\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\nLe Code Secret est 3519 ;) ");
        code = Convert.ToInt32(Console.ReadLine());

        while (code != 3519)
        {
            Console.WriteLine("Code Erronné");
            code = Convert.ToInt32(Console.ReadLine());
        }
    }

    public static void SupprimerCompagnieAerienne(string nomCompagnie)
    {
        string FilePath = "VolsParCompagnieAerienne";
        string chemincompagnieaerienne = Path.Combine(FilePath, $"{nomCompagnie}_Vols.txt");
        //string listesupp = "ListeCompagniesAeriennes.txt";

        if (File.Exists(chemincompagnieaerienne))
        {
            // Supprimer le fichier de notes associé à la compagnie aérienne
            File.Delete(chemincompagnieaerienne);
            Console.WriteLine($"The airline notes file '{nomCompagnie}' has been deleted.");

            Console.WriteLine($"The airline company '{nomCompagnie}' was removed from the master list.");
        }
        else
        {
            Console.WriteLine($"No notes files found for airline '{nomCompagnie}'.");
        }
    }

    public static void RepertorierVolParCompagnieAerienne(Vole vol, Compagnie_Aerienne compagnie)
    {
        // Répertoire de stockage des détails des vols par compagnie aérienne
        string FilePath = "VolsParCompagnieAerienne";
        string cheminvol = Path.Combine(FilePath, $"{compagnie.Nom}_Vols.txt"); // Nom de la compagnie utilisé comme nom de fichier

        // Créer le répertoire s'il n'existe pas encore
        if (!Directory.Exists(FilePath))
        {
            Directory.CreateDirectory(FilePath);
        }

        // Écrire les détails du vol dans le fichier correspondant
        using (StreamWriter writer = new StreamWriter(cheminvol, true))
        {
            writer.WriteLine($"Compagnie Aérienne: {compagnie.Nom}, Numéro de Vol: {vol.Numero_vol}, Départ: {vol.VilleD}, Arrivée: {vol.VilleA}, Heure de départ: {vol.Heuredep:HH:mm}, Nombre de passagers: {vol.NbPlaces}");
        }

        Console.WriteLine($"\nLes détails du vol ont été enregistrés dans {cheminvol}");

        bool estPresent = false;
        string[] listeCompagnies = File.ReadAllLines(cheminvol);    // verifier si il y a presence de la compagnie aerienne pour sois la crée sois repertorie le vol dans le bloc notes 
        foreach (string ligne in listeCompagnies)
        {
            if (compagnie.Nom == ligne)
            {
                estPresent = true;
                break;
            }
        }

        if (!estPresent)
        {
            // Ajouter le nom de la compagnie à la liste maîtresse des compagnies aériennes
            string cheminListeCompagnies = "ListeCompagniesAeriennes.txt";
            using (StreamWriter ajouter = new StreamWriter(cheminListeCompagnies, true))
            {
                ajouter.WriteLine(compagnie.Nom);
            }

            Console.WriteLine($"The airline company '{compagnie.Nom}' has been added to the master airline list.");



            Console.WriteLine($"Flight details were recorded in {cheminvol}");

            Thread.Sleep(5000);
        }
        else
        {
            Console.WriteLine("The airline you entered is already in the airline list.");
        }
    }

    // Methode qui demande les informations pour supprimer une companies aerienne 
    public static void DemandeSuppComp()
    {
       
        Console.WriteLine("Quelle compagnie aerienne voulez-vous supprimer");
        string compagniesupp = Console.ReadLine();
        string nomCompagnieASupprimer = compagniesupp; // Remplacez par le nom de la compagnie à supprimer
        SupprimerCompagnieAerienne(nomCompagnieASupprimer);
        Main();
    }

    /*
    public static void AfficherDetailsCompagnie(Compagnie_Aerienne c)
    {
        Console.WriteLine("Airline Company Details:");
        Console.WriteLine($"Name: {c.Nom}");
        Console.WriteLine($"Creation Date: {c.Date_creation.ToString("yyyy-MM-dd")}");
        Console.WriteLine($"Revenue: {c.Chiffre_affaire:C}"); // Format currency
        Console.WriteLine($"Number of planes: {c.Nombre_avion}");
        Console.WriteLine($"Number of assigned pilots: {c.Nombre_pilote_attitré}");
    }
    */
    public static void AfficherVolsParDestination(Compagnie_Aerienne compagnie, string depart)
    {
        string FilePath = "VolsParCompagnieAerienne";
        string cheminvol = Path.Combine(FilePath, $"{compagnie.Nom}_Vols.txt");

        if (File.Exists(cheminvol))
        {
            Console.WriteLine($"Company flights '{compagnie.Nom}' Since '{depart}':");

            string[] volDetails = File.ReadAllLines(cheminvol);

            foreach (string ligne in volDetails)
            {
                // Vérifier si la ligne contient la destination spécifiée
                if (ligne.Contains($"Départ: {depart}"))
                {
                    Console.WriteLine(ligne);
                }
            }
        }
        else
        {
            Console.WriteLine($"No notes files found for airline '{compagnie.Nom}'.");
        }
    }

    public static void demandedestination()
    {
        // Demander à l'utilisateur le nom de la compagnie aérienne a supprimer
        Console.Write("Company Name: ");
        string nomCompagnie = Console.ReadLine();


        DateTime dateCreation = DateTime.Now;
        double chiffreAffaires = 0;
        int nombreAvions = 0;
        int nombrePilotesAttitres = 0;

        // Créer une nouvelle instance de Compagnie_Aerienne avec les atributs saisis par l'utilisateur
        Compagnie_Aerienne compagnie = new Compagnie_Aerienne(nomCompagnie, dateCreation, chiffreAffaires, nombreAvions, nombrePilotesAttitres);
        Console.WriteLine("Where are you leaving from ?");
        string depart = Console.ReadLine();
        
        AfficherVolsParDestination(compagnie, depart);
    }
    // Methode de creation de compte dans un bloc notes le bloc note sera pour l'utilisateur 
    public static void Cree_un_compte_Users()
    {
        string file = "IdentifiantUsers.txt";
        StreamWriter fiche = new StreamWriter(file, true);
        string info = "";

        Console.Clear();
        Console.Write("LastName : ");
        info = Console.ReadLine();
        fiche.Write(info + ";");

        Console.Write("FirstName : ");
        info = Console.ReadLine();
        fiche.Write(info + ";");

        Console.Write("Mail : ");
        info = Console.ReadLine();
        fiche.Write(info + ";");

        Console.Write("PassWord : ");
        info = Console.ReadLine();
        fiche.Write(info + ";");

        string verif = info;
        Console.Write("Check your password: ");
        info = Console.ReadLine();
        while (info != verif)
        {
            info = Console.ReadLine();
        }
        Console.WriteLine("Your account has been created.");

        fiche.Write("\n");
        fiche.Close();
    }

    public static void Connection(string choix)
    {
        string road_file = "Identifiant.txt";
        FileInfo fileinfo = new FileInfo(road_file);    // Parcouris le bloc note identifiant 
        long tailleoct = fileinfo.Length;
        int taille = (int)tailleoct;


        string[] file = File.ReadAllLines("Identifiant.txt");
        string[] nom = new string[taille];
        string[] prenom = new string[taille];
        string[] adresse = new string[taille];
        string[] mdp = new string[taille];
        int i = 0;
        foreach (string line in file)
        {
            string[] scan = line.Split(";");            // recupere le nom
            nom[i] = scan[0];
            i++;
        }
        int j = 0;
        foreach (string line in file)
        {

            string[] scan = line.Split(";");        // recupere le prenom 
            prenom[j] = scan[1];
            j++;

        }
        int k = 0;
        foreach (string line in file)
        {
            string[] scan = line.Split(";");            // recupere l'adresse
            adresse[k] = scan[2];
            k++;
        }
        int l = 0;
        foreach (string line in file)
        {
            string[] scan = line.Split(";");            // recupere le mot de passe 
            mdp[l] = scan[3];
            l++;
        }



        bool presence = false;
        while (presence == false)
        {
            Console.Clear();
            Console.Write("MAIL : ");
            choix = Console.ReadLine();
            foreach (string ad in adresse)              // demande a l'utilisateur son adresse mail la trouver dans le bloc note pour recupere par la suite l'indice dans le tableau de l'adrese mail 
            {
                if (choix == ad)
                {
                    presence = true;
                    break;
                }
                else
                {
                    presence = false;
                }
            }

        }


        for (int m = 0; m < adresse.Length; m++)
        {
            if (choix == adresse[m])
            {
                int z = m;
                Console.Clear();
                Console.Write("PASSWORD : ");                   // Compare a l'aide de l'indice de l'adresse mail si le mot de passe est correct ou erroné  
                choix = Console.ReadLine();
                while (choix != mdp[z])
                {
                    Console.Clear();
                    Console.Write("PASSWORD : ");
                    choix = Console.ReadLine();


                }
                Console.Clear();
                Console.WriteLine("Welcome " + prenom[z]);





            }

        }
    }

    // Methode qui demande les informations d'un vol pour le supprimer 
    public static void DemandeSuppVol()
    {
        Console.Write("Company Name: ");
        string nomCompagnie = Console.ReadLine();
        Console.Write("Creation date (YYYY-MM-DD): ");
        DateTime dateCreation = DateTime.Parse(Console.ReadLine());
        Console.Write("Turnover: ");
        double chiffreAffaires = double.Parse(Console.ReadLine());
        Console.Write("Number of aircraft: ");
        int nombreAvions = int.Parse(Console.ReadLine());
        Console.Write("Number of assigned pilots: ");
        int nombrePilotesAttitres = int.Parse(Console.ReadLine());

        // Créer une nouvelle instance de Compagnie_Aerienne avec les détails saisis par l'utilisateur
        Compagnie_Aerienne compagnie = new Compagnie_Aerienne(nomCompagnie, dateCreation, chiffreAffaires, nombreAvions, nombrePilotesAttitres);
        Console.Clear();

        Console.WriteLine("What is the destination of the flight ?");
        string vold = Console.ReadLine();
        Console.WriteLine("What time is the flight ?");
        DateTime heureDep;
        while (!DateTime.TryParseExact(Console.ReadLine(), "HH:mm", null, System.Globalization.DateTimeStyles.None, out heureDep))
        {
            Console.WriteLine("Invalid time format. Please use HH:mm format.");
        }
        SupprimerVol(vold, heureDep);
        SupprimerVolParDestinationEtHeureDepart(compagnie, vold, heureDep);
        Main();
    }

    public static void SupprimerVolParDestinationEtHeureDepart(Compagnie_Aerienne compagnie, string destination, DateTime heureDepart)
    {
        string FilePath = "VolsParCompagnieAerienne";
        string chemindepart = Path.Combine(FilePath, $"{compagnie.Nom}_Vols.txt");

        if (File.Exists(chemindepart))
        {
            // Lire toutes les lignes du fichier
            List<string> lines = new List<string>(File.ReadAllLines(chemindepart));

            // Recherche de l'index de la ligne correspondant au vol avec la même destination et heure de départ
            int indexToRemove = -1;
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Contains($"Arrivée: {destination}, Heure de départ: {heureDepart:HH:mm}"))
                {
                    indexToRemove = i;
                    break;
                }
            }

            // Si la ligne est trouvée, la supprimer
            if (indexToRemove != -1)
            {
                lines.RemoveAt(indexToRemove);
                // Écrire les lignes mises à jour dans le fichier
                File.WriteAllLines(chemindepart, lines);

                Console.WriteLine($"The flight to '{destination}' has {heureDepart:HH:mm} was deleted from notepad.");
            }
            else
            {
                Console.WriteLine($"No flights found for departure city '{destination}' has {heureDepart:HH:mm}.");
            }
        }
        else
        {
            Console.WriteLine($"No notes files found for airline '{compagnie.Nom}'.");
        }
        //suprimer le bloc note avec les places
        /*
        if (File.Exists())
        {
            // Lire toutes les lignes du fichier
            List<string> lines = new List<string>(File.ReadAllLines(departureNotePath));

            // Recherche de l'index de la ligne correspondant au vol avec la même destination et heure de départ
            int indexToRemove = -1;
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Contains($"Arrivée: {destination}, Heure de départ: {heureDepart:HH:mm}"))
                {
                    indexToRemove = i;
                    break;
                }
            }

            // Si la ligne est trouvée, la supprimer
            if (indexToRemove != -1)
            {
                lines.RemoveAt(indexToRemove);
                // Écrire les lignes mises à jour dans le fichier
                File.WriteAllLines(departureNotePath, lines);

                Console.WriteLine($"\nLe vol vers '{destination}' à {heureDepart:HH:mm} a été supprimé du bloc-notes.");
            }
            else
            {
                Console.WriteLine($"\nAucun vol trouvé pour la ville de départ '{destination}' à {heureDepart:HH:mm}.");
            }
        }
        else
        {
            Console.WriteLine($"\nAucun fichier de notes trouvé pour la compagnie aérienne '{compagnie.Nom}'.");
        }
        */
    }

    public static void ConnectionUsers(string choix, List<string> ListeVols)
    {
        string road_file = "IdentifiantUsers.txt";
        FileInfo fileinfo = new FileInfo(road_file);
        long tailleoct = fileinfo.Length;
        int taille = (int)tailleoct;


        string[] file = File.ReadAllLines("IdentifiantUsers.txt");
        string[] nom = new string[taille];
        string[] prenom = new string[taille];
        string[] adresse = new string[taille];
        string[] mdp = new string[taille];
        int i = 0;
        string NomPrenom = "";
        foreach (string line in file)
        {
            string[] scan = line.Split(";");
            nom[i] = scan[0];                                   // trie le nom dans une liste 
            i++;
        }

        int j = 0;
        foreach (string line in file)
        {

            string[] scan = line.Split(";");
            prenom[j] = scan[1];                                  // trie le prenom dans une liste
            j++;


        }
        int k = 0;
        foreach (string line in file)
        {
            string[] scan = line.Split(";");
            adresse[k] = scan[2];                               // trie l'adresse dans une liste 
            k++;
        }
        int l = 0;
        foreach (string line in file)
        {
            string[] scan = line.Split(";");
            mdp[l] = scan[3];                                    // trie le mot de passe dans une liste 
            l++;
        }



        bool presence = false;
        while (presence == false)
        {
            Console.Clear();
            Console.Write("Nom : ");
            string mon = Console.ReadLine();
            Console.Write("Prenom : ");                             // demande les info du client pour qu'il puisse se connecter 
            string monerp = Console.ReadLine();
            NomPrenom = monerp + mon;
            Console.Write("MAIL : ");
            choix = Console.ReadLine();

            foreach (string ad in adresse)
            {
                if (choix == ad)
                {
                    presence = true;
                    break;
                }                                                   // on parcours la liste des adresse pour verifier si elle est presente
                else
                {
                    presence = false;
                }
            }

        }


        for (int m = 0; m < adresse.Length; m++)                        // si elle y est on recupere son indice 
        {
            if (choix == adresse[m])
            {
                int z = m;
                Console.Clear();
                Console.Write("MOT DE PASSE : ");
                choix = Console.ReadLine();
                while (choix != mdp[z])                                 // grace a l'indice de l'adresse on peut verifier si le mot de passe associe a l'adresse est correcte 
                {
                    Console.Clear();
                    Console.Write("MOT DE PASSE : ");
                    choix = Console.ReadLine();


                }

                Console.WriteLine("1 : Consulter ses tickets");
                Console.WriteLine("2 : Reserver un nouveau ticket");            // on peut consulter le ticket crée apres la reservation d'un vol
                choix = "0";
                while (choix != "1" && choix != "2")
                {
                    choix = Console.ReadLine();
                }

                if (choix == "1")
                {
                    Console.Clear();
                    Console.WriteLine("Voicie Tout Vos ticket");
                    AfficherTicket(NomPrenom);                          // ecris le ticket
                }
                if (choix == "2")
                {



                    demandedestination();
                    Console.WriteLine("Enter the following flight information :");
                    Console.Write("The destination : ");
                    string D = Console.ReadLine();                                                  
                    D = char.ToUpper(D[0]) + D.Substring(1).ToLower();

                    DateTime heureSaisie = DateTime.MinValue; // Valeur par défaut
                    string formatHeure = "HH:mm"; // Format de l'heure attendu

                    bool saisieValide = false;

                    while (!saisieValide)
                    {
                        Console.WriteLine("Please enter a time in the format (hour:minute - ex. 14:30) :");
                        string saisieHeure = Console.ReadLine();

                        if (DateTime.TryParseExact(saisieHeure, formatHeure, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out heureSaisie))
                        {
                            saisieValide = true;
                            Console.WriteLine($"The time entered is : {heureSaisie.ToString(formatHeure)}");
                        }
                        else
                        {
                            Console.WriteLine("Incorrect time format !");
                        }
                    }

                    if (heureSaisie != DateTime.MinValue)
                    {

                        string BlocNote = D + Convert.ToString(heureSaisie.Hour) + Convert.ToString(heureSaisie.Minute) + ".txt";
                        Console.WriteLine(BlocNote);
                        CreeTicket(heureSaisie, D, BlocNote); // Utilisation de 'heureSaisie' après la boucle
                    }
                    else
                    {
                        Console.WriteLine("No valid time entered to create ticket.");
                    }
                }
            }

        }
    }

    // Methode crée un compte admin 
    public static void Cree_un_compte()
    {
        string file = "Identifiant.txt";
        StreamWriter fiche = new StreamWriter(file, true);
        string info = "";

        Console.Clear();
        Console.Write("Entrez votre Nom : ");
        info = Console.ReadLine();
        fiche.Write(info + ";");

        Console.Write("Entrez votre Prénom : ");
        info = Console.ReadLine();
        fiche.Write(info + ";");

        Console.Write("Veuillez saisir votre adresse mail : ");
        info = Console.ReadLine();
        fiche.Write(info + ";");

        Console.Write("Veuillez saisir votre mot de passe : ");
        info = Console.ReadLine();
        fiche.Write(info + ";");

        string verif = info;
        Console.Write("Verifiez votre mot de passe : ");
        info = Console.ReadLine();
        while (info != verif)
        {
            info = Console.ReadLine();
        }
        Console.WriteLine("Votre compte a bien été crée.");

        fiche.Write("\n");
        fiche.Close();
    }







    #endregion





}
