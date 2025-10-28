using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Traitement_d_image
{
    internal class MyImage
    {
        private string image;
        private int taille_fichier;
        private int taille_offset;
        private int headerInfo;
        private int largeur;
        private int hauteur;
        private int nb_Bits;
        private Pixel[,] matrice_pixel;
        public MyImage(string image, int taille_fichier, int taille_offset, int headerInfo, int largeur, int hauteur, int nb_Bits, Pixel[,] matrice_pixel)
        {
            this.image = image;
            this.taille_fichier = taille_fichier;
            this.taille_offset = taille_offset;
            this.headerInfo = headerInfo;
            this.largeur = largeur;
            this.hauteur = hauteur;
            this.nb_Bits = nb_Bits;
            this.matrice_pixel = matrice_pixel;
        }
        public MyImage(string nomfichier)
        {
            byte[] tab_byte = File.ReadAllBytes(nomfichier);
            AffichageImage(tab_byte);
            this.image = "" + Convert.ToChar(tab_byte[0]) + Convert.ToChar(tab_byte[1]);
            this.taille_fichier = Convertir_Endian_To_Int(tab_byte, 2, 6);
            this.taille_offset = Convertir_Endian_To_Int(tab_byte, 10, 14);
            this.headerInfo = Convertir_Endian_To_Int(tab_byte, 14, 18);
            this.largeur = Convertir_Endian_To_Int(tab_byte, 18, 22);
            this.hauteur = Convertir_Endian_To_Int(tab_byte, 22, 26);
            this.nb_Bits = Convertir_Endian_To_Int(tab_byte, 28, 30);
            matrice_pixel = new Pixel[hauteur, largeur];
            int cmpt = taille_offset;
            for (int i = 0; i < hauteur; i++)
            {
                for (int j = 0; j < largeur; j++)
                {
                    matrice_pixel[i, j] = new Pixel(tab_byte[cmpt], tab_byte[cmpt + 1], tab_byte[cmpt + 2]);
                    cmpt += 3;
                }
            }
        }

        public string Image { get { return image; } set { value = image; } }
        public int Taille_fichier { get { return taille_fichier; } set { value = taille_fichier; } }
        public int Taille_offset { get { return taille_offset; } set { taille_offset = value; } }
        public int HeaderInfo { get { return headerInfo; } set { headerInfo = value; } }
        public int Largeur { get { return largeur; } set { largeur = value; } }
        public int Hauteur { get { return hauteur; } set { hauteur = value; } }
        public int Nb_Bits { get { return nb_Bits; } set { nb_Bits = value; } }
        public Pixel[,] Matrice_pixel { get { return matrice_pixel; } set { value = matrice_pixel; } }



        public int Convertir_Endian_To_Int(byte[] tab, int debut, int fin)
        {
            int res = 0;
            for (int i = debut; i < fin; i++)
            {
                res += (int)(Math.Pow(256, i - debut) * tab[i]);
            }
            return res;
        }

        public void FromImageToFile(string file)
        {
            byte[] byteFile = new byte[taille_offset + matrice_pixel.Length * 3];
            byteFile[0] = (byte)image[0];
            byteFile[1] = (byte)image[1];

            byte[] interByte = Convertir_Int_To_Endian(taille_fichier, 4);
            for (int i = 2; i < 6; i++)
            {
                byteFile[i] = interByte[i - 2];
            }
            interByte = Convertir_Int_To_Endian(taille_offset, 4);
            for (int i = 10; i < 14; i++)
            {
                byteFile[i] = interByte[i - 10];
            }
            interByte = Convertir_Int_To_Endian(headerInfo, 4);
            for (int i = 14; i < 18; i++)
            {
                byteFile[i] = interByte[i - 14];
            }
            interByte = Convertir_Int_To_Endian(largeur, 4);
            for (int i = 18; i < 22; i++)
            {
                byteFile[i] = interByte[i - 18];
            }
            interByte = Convertir_Int_To_Endian(hauteur, 4);
            for (int i = 22; i < 26; i++)
            {
                byteFile[i] = interByte[i - 22];
            }
            interByte = Convertir_Int_To_Endian(nb_Bits, 2);
            byteFile[28] = interByte[0];
            byteFile[29] = interByte[1];

            int indic = taille_offset;
            for (int i = 0; i < hauteur; i++)
                for (int j = 0; j < largeur; j++)
                {
                    byteFile[indic] = matrice_pixel[i, j].bleu;
                    byteFile[indic + 1] = matrice_pixel[i, j].vert;
                    byteFile[indic + 2] = matrice_pixel[i, j].rouge;
                    indic += 3;
                }

            Console.WriteLine(byteFile.Length);
            File.WriteAllBytes(file, byteFile);


        }
        public void AffichageImage(byte[] byteFile)
        {
            for (int i = 0; i < taille_offset; i++)
                Console.Write($"{byteFile[i]}. ");
            Console.WriteLine();

            for (int i = 0; i < hauteur; i++)
            {
                for (int j = 0; j < largeur; j++)
                    Console.Write($"{matrice_pixel[i, j].bleu},{matrice_pixel[i, j].vert},{matrice_pixel[i, j].rouge}; ");
                Console.WriteLine();
            }
        }

        public byte[] Convertir_Int_To_Endian(int val, int taille)
        {
            byte[] res = new byte[taille];
            for (int i = 0; i < taille; i++, val /= 256)
            {
                res[i] = (byte)(val % 256);
            }
            return res;
        }

        public void ConvertirEnNuancesDeGris()
        {
            for (int i = 0; i < Hauteur; i++)
            {
                for (int j = 0; j < Largeur; j++)
                {
                    Pixel P = matrice_pixel[i, j];
                    int nuance = (int)(P.Rouge * 0.299 + P.Vert * 0.587 + P.Bleu * 0.114);
                    byte Gris = (byte)nuance;
                    matrice_pixel[i, j] = new Pixel(Gris, Gris, Gris);
                }
            }
        }

        public void Miroir()
        {
            for (int i = 0; i < Hauteur; i++)
            {
                for (int j = 0; j < Largeur / 2; j++)
                {
                    Pixel temp = matrice_pixel[i, j];
                    matrice_pixel[i, j] = matrice_pixel[i, Largeur - j - 1];
                    matrice_pixel[i, Largeur - j - 1] = temp;
                }
            }
        }

        public void SuperposerImages(MyImage M2)
        {
            MyImage myImage = M2;
            int MaxHauteur = Math.Max(matrice_pixel.GetLength(0), myImage.Matrice_pixel.GetLength(0));
            int MaxLargeur = Math.Max(matrice_pixel.GetLength(1), myImage.Matrice_pixel.GetLength(1));

            Pixel[,] nouvelleMatrice = new Pixel[MaxHauteur, MaxLargeur];

            for (int i = 0; i < MaxHauteur; i++)
            {
                for (int j = 0; j < MaxLargeur; j++)
                {
                    Pixel pixel1 = new Pixel(0, 0, 0);
                    if (i < matrice_pixel.GetLength(0) && j < matrice_pixel.GetLength(1))
                    {
                        pixel1 = matrice_pixel[i, j];
                    }

                    Pixel pixel2 = new Pixel(0, 0, 0);
                    if (i < myImage.Matrice_pixel.GetLength(0) && j < myImage.Matrice_pixel.GetLength(1))
                    {
                        pixel2 = myImage.Matrice_pixel[i, j];
                    }

                    double r = (pixel1.Rouge + pixel2.Rouge) / 2;
                    double v = (pixel1.Vert + pixel2.Vert) / 2;
                    double b = (pixel1.Bleu + pixel2.Bleu) / 2;

                    nouvelleMatrice[i, j] = new Pixel((byte)b, (byte)v, (byte)r);
                }
            }

            matrice_pixel = nouvelleMatrice;
            hauteur = MaxHauteur;
            largeur = MaxLargeur;
        }
        public void AgrandirImage(int facteurAgrandissement)
        {
            int nouvelleHauteur = Hauteur * facteurAgrandissement;
            int nouvelleLargeur = Largeur * facteurAgrandissement;
            Pixel[,] nouvelleDonneesImage = new Pixel[nouvelleHauteur, nouvelleLargeur];

            for (int i = 0; i < nouvelleHauteur; i++)
            {
                for (int j = 0; j < nouvelleLargeur; j++)
                {
                    int x = i / facteurAgrandissement;
                    int y = j / facteurAgrandissement;
                    nouvelleDonneesImage[i, j] = matrice_pixel[x, y];
                }
            }

            Hauteur = nouvelleHauteur;
            Largeur = nouvelleLargeur;
            matrice_pixel = nouvelleDonneesImage;
            byte[] byteFile = new byte[taille_offset + matrice_pixel.Length * 3];
            byte[] tailleFichierBytes = Convertir_Int_To_Endian(taille_fichier, 4);

            for (int i = 0; i < tailleFichierBytes.Length; i++)
            {
                byteFile[2 + i] = tailleFichierBytes[i];
            }
            byte[] largeurBytes = Convertir_Int_To_Endian(Largeur, 4);
            byte[] hauteurBytes = Convertir_Int_To_Endian(Hauteur, 4);

            for (int i = 0; i < largeurBytes.Length; i++)
            {
                byteFile[18 + i] = largeurBytes[i];
            }

            for (int i = 0; i < hauteurBytes.Length; i++)
            {
                byteFile[22 + i] = hauteurBytes[i];
            }
        }

        public void RetrecirImage(int facteurRetrecissement)
        {
            int nouvelleHauteur = Hauteur / facteurRetrecissement;
            int nouvelleLargeur = Largeur / facteurRetrecissement;
            Pixel[,] nouvelleDonneesImage = new Pixel[nouvelleHauteur, nouvelleLargeur];

            for (int i = 0; i < nouvelleHauteur; i++)
            {
                for (int j = 0; j < nouvelleLargeur; j++)
                {
                    int x = i * facteurRetrecissement;
                    int y = j * facteurRetrecissement;
                    nouvelleDonneesImage[i, j] = matrice_pixel[x, y];
                }
            }

            Hauteur = nouvelleHauteur;
            Largeur = nouvelleLargeur;
            matrice_pixel = nouvelleDonneesImage;

            taille_fichier = 54 + Hauteur * Largeur * 3;
            byte[] tailleFichierBytes = Convertir_Int_To_Endian(taille_fichier, 4);
            byte[] byteFile = new byte[taille_offset + matrice_pixel.Length * 3];
            for (int i = 0; i < tailleFichierBytes.Length; i++)
            {
                byteFile[2 + i] = tailleFichierBytes[i];
            }

            byte[] largeurBytes = Convertir_Int_To_Endian(Largeur, 4);
            byte[] hauteurBytes = Convertir_Int_To_Endian(Hauteur, 4);

            for (int i = 0; i < largeurBytes.Length; i++)
            {
                byteFile[18 + i] = largeurBytes[i];
            }

            for (int i = 0; i < hauteurBytes.Length; i++)
            {
                byteFile[22 + i] = hauteurBytes[i];
            }
        }


        public void Rotation(int degrees)
        {
            int rotations = degrees / 90;

            for (int k = 0; k < rotations; k++)
            {
                int newHeight = Largeur;
                int newWidth = Hauteur;
                Pixel[,] newMatrix = new Pixel[newHeight, newWidth];

                for (int i = 0; i < Hauteur; i++)
                {
                    for (int j = 0; j < Largeur; j++)
                    {
                        if (rotations == 1)
                            newMatrix[j, Hauteur - 1 - i] = matrice_pixel[i, j];
                        else if (rotations == 2)
                            newMatrix[Hauteur - 1 - i, Largeur - 1 - j] = matrice_pixel[i, j];
                    }
                }

                matrice_pixel = newMatrix;
                Hauteur = newHeight;
                Largeur = newWidth;
            }
        }



        public void AppliquerConvolution(int[,] noyau)
        {
            int largeurNoyau = noyau.GetLength(1);
            int hauteurNoyau = noyau.GetLength(0);
            Pixel[,] nouvelleDonneesImage = new Pixel[Hauteur, Largeur];

            for (int i = 0; i < Hauteur; i++)
            {
                for (int j = 0; j < Largeur; j++)
                {
                    int rouge = 0, vert = 0, bleu = 0;
                    for (int ki = 0; ki < hauteurNoyau; ki++)
                    {
                        for (int kj = 0; kj < largeurNoyau; kj++)
                        {
                            int x = i - hauteurNoyau / 2 + ki;
                            int y = j - largeurNoyau / 2 + kj;

                            if (x >= 0 && x < Hauteur && y >= 0 && y < Largeur)
                            {
                                Pixel p = matrice_pixel[x, y];

                                rouge += p.Rouge * noyau[ki, kj];
                                vert += p.Vert * noyau[ki, kj];
                                bleu += p.Bleu * noyau[ki, kj];
                            }
                        }
                    }

                    if (rouge / 9 > 255)
                    { rouge = 255; }
                       
                    else if (rouge / 9 < 0)
                    { rouge = 0; }
                        
                    else
                    { rouge = rouge / 9; }
               
                    if (vert / 9 > 255)
                    { vert = 255; }
                        
                    else if (vert / 9 < 0)
                    { vert = 0; }
                        
                    else
                    {vert = vert / 9;}

                    if (bleu / 9 > 255)
                    { bleu = 255;}

                    else if (bleu / 9 < 0)
                    { bleu = 0;}

                    else
                    { bleu = bleu / 9;}

                    nouvelleDonneesImage[i, j] = new Pixel((byte)bleu, (byte)vert, (byte)rouge);
                }
            }
            matrice_pixel = nouvelleDonneesImage;
        }

    }
}
