public class Chambre
{
    #region Attributs
    private string theme;
    private int surface;
    private string orientation;
    private int num;
    private int etage;
    private bool salledebain;
    #endregion

        
        #region Constructeurs
    public Chambre()
    {
        theme = "";
        surface = 0;
        orientation = "";
        num = 0;
        etage = 0;
        salledebain = false;

    }
    #endregion

    public Chambre(string t,int s,string o, int n, int e, bool sb)
    {
        theme = t;
        surface = s;
        orientation = o; 
        num = n;
        etage = e;
        salledebain = sb;
    }

    #region Private
    private string Theme { get { return theme; } }
    public double Surface { get { return surface; } }
    public string Orientation { get { return orientation; } }
    public int Num { get { return num; } }
    public int Etage { get { return etage; } }
    public bool Salldebain { get { return salledebain; } }
    #endregion
    #region Affichage
    public string Affichage()
    {
        return "Theme: " + theme + "\nSurface: " + surface + "\nOrientation: " + orientation + "\nNumero Chambre: " + num + "\nEtage: " + etage + "\nSalle de Bain: " + salledebain;
    }

    #endregion
}


