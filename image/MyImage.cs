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
            for(int i = 0; i < hauteur; i++)
            {
                for(int j = 0; j < largeur; j++)
                {
                    matrice_pixel[i, j] = new Pixel(tab_byte[cmpt], tab_byte[cmpt + 1], tab_byte[cmpt + 2]);
                    cmpt += 3;
                }
            }
        }

        public string Image { get { return image; } set { value = image; } }
        public int Taille_fichier { get { return taille_fichier;} set { value = taille_fichier; } }
        public int Taille_offset { get { return taille_offset; } set { taille_offset = value; } }
        public int HeaderInfo { get { return headerInfo; } set { headerInfo = value; } }
        public int Largeur { get { return largeur; } set { largeur = value; } }
        public int Hauteur { get { return hauteur; } set { hauteur = value; } }
        public int Nb_Bits { get { return nb_Bits; } set { nb_Bits = value;} }
        public Pixel[,] Matrice_pixel { get { return matrice_pixel;} set { value = matrice_pixel; } }


        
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

            AffichageImage(byteFile);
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

        public byte[] Convertir_Int_To_Endian(int val,int taille)
        {
            byte[] res = new byte[taille];
            for (int i = 0; i < taille; i++, val /= 256)
            {
                res[i] = (byte)(val % 256);
            }
            return res;
        }


        
    }
}
