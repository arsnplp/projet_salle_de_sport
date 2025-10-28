using Traitement_d_image;
using static System.Net.Mime.MediaTypeNames;


class program
{
    static void Main(string[] args)
    {
        Console.WriteLine("1 : Plage \n2 : Montagne \n3 : Cascade \n4 : Lena \n5 : Chatons \n6 : Joconde \n7 : Mario \n8 : Zelda");
        int res = 0;
        while (res != 1 || res != 2 || res != 3 || res != 4 || res != 5 || res != 6 || res != 7 || res != 8)
        {
            res = Convert.ToInt32(Console.ReadLine());
            break;
        }
        if (res == 1)
        {
            MyImage M1 = new MyImage("plage.bmp");
            string a = "joconde.bmp";
            MyImage M2 = new MyImage(a);
            choix1(M1,M2);

        }
        else if (res == 2)
        {
            MyImage M1 = new MyImage("montagne.bmp");
            MyImage M2 = new MyImage("lena.bmp");
            choix2(M1,M2);

        }
        else if (res == 3)
        {
            MyImage M1 = new MyImage("cascade.bmp");
            MyImage M2 = new MyImage("montagne.bmp");
            choix3(M1, M2);  
        }
        else if (res == 4)
        {
            MyImage M1 = new MyImage("lena.bmp");
            MyImage M2 = new MyImage("montagne.bmp");
            choix4(M1,M2);
            
        }
        else if (res == 5)
        {
            MyImage M1 = new MyImage("chaton.bmp");
            MyImage M2 = new MyImage("montagne.bmp");
            choix5(M1,M2);
            
        }
        else if (res == 6)
        {
            MyImage M1 = new MyImage("joconde.bmp");
            MyImage M2 = new MyImage("montagne.bmp");
            choix6(M1,M2);
            
        }
        else if (res == 7)
        {
            MyImage M1 = new MyImage("mario.bmp");
            MyImage M2 = new MyImage("montagne.bmp");
            choix7(M1,M2);
           
        }
        else if (res == 8)
        {
            MyImage M1 = new MyImage("zelda.bmp");
            MyImage M2 = new MyImage("montagne.bmp");
            choix8(M1,M2);
           
        }
    }


    //
    //
    //

    static void choix1(MyImage M1,MyImage M2)
    {
        Console.WriteLine("1 : Agrandir \n2 : Retrecir \n3 : Nuances de Gris \n4 : Miroir \n5 : Superposition \n6 : Flou \n7 : Rotaion 90 \n8 : Rotation 180");
        int val = 0;
        while (val != 1 || val != 2 || val != 3 || val != 4 || val != 5 || val != 6 || val != 7 || val != 8)
        {
            val = Convert.ToInt32(Console.ReadLine());
            break;
        }
        if (val == 1)
        {
            M1.AgrandirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'grand.bmp'.");
            M1.FromImageToFile("grand.bmp");
            
        }
        else if (val == 2)
        {
            M1.RetrecirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'petit.bmp'.");
            M1.FromImageToFile("petit.bmp");
        }
        else if (val == 3)
        {
            M1.ConvertirEnNuancesDeGris();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'nuance.bmp'.");
            M1.FromImageToFile("nuance.bmp");
        }
        else if (val == 4)
        {
            M1.Miroir();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'mimi.bmp'.");
            M1.FromImageToFile("mimi.bmp");
        }
        else if (val == 5)
        {
            M1.SuperposerImages(M2);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'supp.bmp'.");
            M1.FromImageToFile("supp.bmp");
        }
        else if (val == 6)
        {
            int[,] flou = { { 1, 1, 1 }, { 1, 1, 1 }, { 1, 1, 1 } };
            M1.AppliquerConvolution(flou);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'flou.bmp'.");
            M1.FromImageToFile("flou.bmp");
        }
        else if (val == 7)
        {
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        else if (val == 8)
        {
            M1.Rotation(90);
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        choix1(M1, M2);
    }
    static void choix2(MyImage M1,MyImage M2)
    {
        Console.WriteLine("1 : Agrandir \n2 : Retrecir \n3 : Nuances de Gris \n4 : Miroir \n5 : Superposition \n6 : Flou \n7 : Rotaion 90 \n8 : Rotation 180");
        int val = 0;
        while (val != 1 || val != 2 || val != 3 || val != 4 || val != 5 || val != 6 || val != 7 || val != 8)
        {
            val = Convert.ToInt32(Console.ReadLine());
            break;
        }
        if (val == 1)
        {
            M1.AgrandirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'grand.bmp'.");
            M1.FromImageToFile("grand.bmp");
        }
        if (val == 2)
        {
            M1.RetrecirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'petit.bmp'.");
            M1.FromImageToFile("petit.bmp");
        }
        if (val == 3)
        {
            M1.ConvertirEnNuancesDeGris();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'nuance.bmp'.");
            M1.FromImageToFile("nuance.bmp");
        }
        if (val == 4)
        {
            M1.Miroir();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'mimi.bmp'.");
            M1.FromImageToFile("mimi.bmp");
        }
        if (val == 5)
        {
            M1.SuperposerImages(M2);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'supp.bmp'.");
            M1.FromImageToFile("supp.bmp");
        }
        else if (val == 6)
        {
            int[,] flou = { { 1, 1, 1 }, { 1, 1, 1 }, { 1, 1, 1 } };
            M1.AppliquerConvolution(flou);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'flou.bmp'.");
            M1.FromImageToFile("flou.bmp");
        }
        else if (val == 7)
        {
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        else if (val == 8)
        {
            M1.Rotation(90);
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        choix2(M1, M2);
    }
    static void choix3(MyImage M1,MyImage M2)
    {
        Console.WriteLine("1 : Agrandir \n2 : Retrecir \n3 : Nuances de Gris \n4 : Miroir \n5 : Superposition \n6 : Flou \n7 : Rotaion 90 \n8 : Rotation 180");
        int val = 0;
        while (val != 1 || val != 2 || val != 3 || val != 4 || val != 5 || val != 6 || val != 7 || val != 8)
        {
            val = Convert.ToInt32(Console.ReadLine());
            break;
        }
        if (val == 1)
        {
            M1.AgrandirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'grand.bmp'.");
            M1.FromImageToFile("grand.bmp");
        }
        if (val == 2)
        {
            M1.RetrecirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'petit.bmp'.");
            M1.FromImageToFile("petit.bmp");
        }
        if (val == 3)
        {
            M1.ConvertirEnNuancesDeGris();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'nuance.bmp'.");
            M1.FromImageToFile("nuance.bmp");
        }
        if (val == 4)
        {
            M1.Miroir();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'mimi.bmp'.");
            M1.FromImageToFile("mimi.bmp");
        }
        if (val == 5)
        {
            M1.SuperposerImages(M2);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'supp.bmp'.");
            M1.FromImageToFile("supp.bmp");
        }
        else if (val == 6)
        {
            int[,] flou = { { 1, 1, 1 }, { 1, 1, 1 }, { 1, 1, 1 } };
            M1.AppliquerConvolution(flou);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'flou.bmp'.");
            M1.FromImageToFile("flou.bmp");
        }
        else if (val == 7)
        {
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        else if (val == 8)
        {
            M1.Rotation(90);
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        choix3(M1, M2);
    }
    static void choix4(MyImage M1,MyImage M2)
    {
        Console.WriteLine("1 : Agrandir \n2 : Retrecir \n3 : Nuances de Gris \n4 : Miroir \n5 : Superposition \n6 : Flou \n7 : Rotation 90 \n8 : Rotation 180");
        int val = 0;
        while (val != 1 || val != 2 || val != 3 || val != 4 || val != 5 || val != 6 || val != 7 || val != 8)
        {
            val = Convert.ToInt32(Console.ReadLine());
            break;
        }
        if (val == 1)
        {
            M1.AgrandirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'grand.bmp'.");
            M1.FromImageToFile("grand.bmp");
        }
        if (val == 2)
        {
            M1.RetrecirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'petit.bmp'.");
            M1.FromImageToFile("petit.bmp");
        }
        if (val == 3)
        {
            M1.ConvertirEnNuancesDeGris();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'nuance.bmp'.");
            M1.FromImageToFile("nuance.bmp");
        }
        if (val == 4)
        {
            M1.Miroir();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'mimi.bmp'.");
            M1.FromImageToFile("mimi.bmp");
        }
        if (val == 5)
        {
            M1.SuperposerImages(M2);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'supp.bmp'.");
            M1.FromImageToFile("supp.bmp");
        }
        else if (val == 6)
        {
            int[,] flou = { { 1, 1, 1 }, { 1, 1, 1 }, { 1, 1, 1 } };
            M1.AppliquerConvolution(flou);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'flou.bmp'.");
            M1.FromImageToFile("flou.bmp");
        }
        else if (val == 7)
        {
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        else if (val == 8)
        {
            M1.Rotation(90);
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        choix4(M1, M2);
    }
    static void choix5(MyImage M1, MyImage M2)
    {
        Console.WriteLine("1 : Agrandir \n2 : Retrecir \n3 : Nuances de Gris \n4 : Miroir \n5 : Superposition \n6 : Flou \n7 : Rotation \n8 : Rotation 180");
        int val = 0;
        while (val != 1 || val != 2 || val != 3 || val != 4 || val != 5 || val != 6 || val != 7 || val != 8)
        {
            val = Convert.ToInt32(Console.ReadLine());
            break;
        }
        if (val == 1)
        {
            M1.AgrandirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'grand.bmp'.");
            M1.FromImageToFile("grand.bmp");
        }
        if (val == 2)
        {
            M1.RetrecirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'petit.bmp'.");
            M1.FromImageToFile("petit.bmp");
        }
        if (val == 3)
        {
            M1.ConvertirEnNuancesDeGris();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'nuance.bmp'.");
            M1.FromImageToFile("nuance.bmp");
        }
        if (val == 4)
        {
            M1.Miroir();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'mimi.bmp'.");
            M1.FromImageToFile("mimi.bmp");
        }
        if (val == 5)
        {
            M1.SuperposerImages(M2);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'supp.bmp'.");
            M1.FromImageToFile("supp.bmp");
        }
        else if (val == 6)
        {
            int[,] flou = { { 1, 1, 1 }, { 1, 1, 1 }, { 1, 1, 1 } };
            M1.AppliquerConvolution(flou);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'flou.bmp'.");
            M1.FromImageToFile("flou.bmp");
        }
        else if (val == 7)
        {
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        else if (val == 8)
        {
            M1.Rotation(90);
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        choix5(M1, M2);
    }
    static void choix6(MyImage M1, MyImage M2)
    {
        Console.WriteLine("1 : Agrandir \n2 : Retrecir \n3 : Nuances de Gris \n4 : Miroir \n5 : Superposition \n6 : Flou \n7 : Rotation \n8 : Rotation 180");
        int val = 0;
        while (val != 1 || val != 2 || val != 3 || val != 4 || val != 5 || val != 6 || val != 7 || val != 8)
        {
            val = Convert.ToInt32(Console.ReadLine());
            break;
        }
        if (val == 1)
        {
            M1.AgrandirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'grand.bmp'.");
            M1.FromImageToFile("grand.bmp");
        }
        if (val == 2)
        {
            M1.RetrecirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'petit.bmp'.");
            M1.FromImageToFile("petit.bmp");
        }
        if (val == 3)
        {
            M1.ConvertirEnNuancesDeGris();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'nuance.bmp'.");
            M1.FromImageToFile("nuance.bmp");
        }
        if (val == 4)
        {
            M1.Miroir();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'mimi.bmp'.");
            M1.FromImageToFile("mimi.bmp");
        }
        if (val == 5)
        {
            M1.SuperposerImages(M2);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'supp.bmp'.");
            M1.FromImageToFile("supp.bmp");
        }
        else if (val == 6)
        {
            int[,] flou = { { 1, 1, 1 }, { 1, 1, 1 }, { 1, 1, 1 } };
            M1.AppliquerConvolution(flou);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'flou.bmp'.");
            M1.FromImageToFile("flou.bmp");
        }
        else if (val == 7)
        {
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        else if (val == 8)
        {
            M1.Rotation(90);
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        choix6(M1, M2);
    }
    static void choix7(MyImage M1, MyImage M2)
    {
        Console.WriteLine("1 : Agrandir \n2 : Retrecir \n3 : Nuances de Gris \n4 : Miroir \n5 : Superposition \n6 : Flou \n7 : Rotation \n8 : Rotation 180");
        int val = 0;
        while (val != 1 || val != 2 || val != 3 || val != 4 || val != 5 || val != 6 || val != 7 || val != 8)
        {
            val = Convert.ToInt32(Console.ReadLine());
            break;
        }
        if (val == 1)
        {
            M1.AgrandirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'grand.bmp'.");
            M1.FromImageToFile("grand.bmp");
        }
        if (val == 2)
        {
            M1.RetrecirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'petit.bmp'.");
            M1.FromImageToFile("petit.bmp");
        }
        if (val == 3)
        {
            M1.ConvertirEnNuancesDeGris();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'nuance.bmp'.");
            M1.FromImageToFile("nuance.bmp");
        }
        if (val == 4)
        {
            M1.Miroir();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'mimi.bmp'.");
            M1.FromImageToFile("mimi.bmp");
        }
        if (val == 5)
        {
            M1.SuperposerImages(M2);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'supp.bmp'.");
            M1.FromImageToFile("supp.bmp");
        }
        else if (val == 6)
        {
            int[,] flou = { { 1, 1, 1 }, { 1, 1, 1 }, { 1, 1, 1 } };
            M1.AppliquerConvolution(flou);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'flou.bmp'.");
            M1.FromImageToFile("flou.bmp");
        }
        else if (val == 7)
        {
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        else if (val == 8)
        {
            M1.Rotation(90);
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        choix7(M1, M2);
    }
    static void choix8(MyImage M1, MyImage M2)
    {
        Console.WriteLine("1 : Agrandir \n2 : Retrecir \n3 : Nuances de Gris \n4 : Miroir \n5 : Superposition \n6 : Flou \n7 : Rotation \n8 : Rotation 180");
        int val = 0;
        while (val != 1 || val != 2 || val != 3 || val != 4 || val != 5 || val != 6 || val != 7 || val != 8)
        {
            val = Convert.ToInt32(Console.ReadLine());
            break;
        }
        if (val == 1)
        {
            M1.AgrandirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'grand.bmp'.");
            M1.FromImageToFile("grand.bmp");
        }
        if (val == 2)
        {
            M1.RetrecirImage(10);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'petit.bmp'.");
            M1.FromImageToFile("petit.bmp");
        }
        if (val == 3)
        {
            M1.ConvertirEnNuancesDeGris();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'nuance.bmp'.");
            M1.FromImageToFile("nuance.bmp");
        }
        if (val == 4)
        {
            M1.Miroir();
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'mimi.bmp'.");
            M1.FromImageToFile("mimi.bmp");
        }
        if (val == 5)
        {
            M1.SuperposerImages(M2);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'supp.bmp'.");
            M1.FromImageToFile("supp.bmp");
        }
        else if (val == 6)
        {
            int[,] flou = { { 1, 1, 1 }, { 1, 1, 1 }, { 1, 1, 1 } };
            M1.AppliquerConvolution(flou);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'flou.bmp'.");
            M1.FromImageToFile("flou.bmp");
        }
        else if (val == 7)
        {
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        else if (val == 8)
        {
            M1.Rotation(90);
            M1.Rotation(90);
            Console.WriteLine("Votre image modifié est enregistré dans le fichier 'rotation.bmp'.");
            M1.FromImageToFile("rotation.bmp");
        }
        choix8(M1, M2);
    }
}
