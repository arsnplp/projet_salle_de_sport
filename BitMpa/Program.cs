using System.Drawing;
Bitmap a;

namespace BitMap
{ 
    internal class BitMap
    {
        static void Main(string[] args)
        {
            Bitmap bmpImage = new Bitmap("Test001.bmp");
            Console.WriteLine("boujour");

            Console.WriteLine($"Largeur: {bmpImage.Width}\nHauteur: {bmpImage.Height}");

            for (int i = 0; i < bmpImage.Height; i++)
            {
                for (int j = 0; j < bmpImage.Width; j++) 
                {
                     Color c = bmpImage.GetPixel(i, j);
                     Color newcolor = Color.FromArgb(c.A, 150, 110, 18);
                     bmpImage. SetPixel(i, j, newcolor);
                     bmpImage.SetPixel(i, j, Color.FromArgb(c.A, 150, 110, 18));
                     
                }
            }
            bmpImage.Save("imagedestination.bmp");
        }
    }
 
}