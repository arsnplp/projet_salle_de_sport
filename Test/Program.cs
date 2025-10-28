using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Exemple d'utilisation
        List<string> liste = new List<string> { "abc", "def", "ghi", "jkl", "mno", "pqr", "stu" };
        string valeurRecherchee = "jkl";
        bool resultat = RechercheDichotomiqueRecursif(liste, valeurRecherchee, 0, liste.Count - 1);

        if (resultat)
        {
            Console.WriteLine($"La valeur '{valeurRecherchee}' a été trouvée dans la liste.");
        }
        else
        {
            Console.WriteLine($"La valeur '{valeurRecherchee}' n'a pas été trouvée dans la liste.");
        }
    }

    static bool RechercheDichotomiqueRecursif(List<string> liste, string val, int g, int d)
    {
        if (g > d)
        {
            return false;
        }

        int m = (g + d) / 2;

        if (liste[m] == val)
        {
            return true;
        }
        else if (String.Compare(liste[m], val) > 0)
        {
            return RechercheDichotomiqueRecursif(liste, val, g, m - 1);
        }
        else
        {
            return RechercheDichotomiqueRecursif(liste, val, m + 1, d);
        }
    }
}

