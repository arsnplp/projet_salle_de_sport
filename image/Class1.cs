using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Traitement_d_image
{
    internal class Pixel
    {
        public byte rouge;
        public byte vert;
        public byte bleu;
        public Pixel(byte rouge, byte vert, byte bleu)
        {
            this.rouge = rouge;
            this.vert = vert;
            this.bleu = bleu;
        }
        public Pixel()
        {
            rouge = 0;
            vert = 0;
            bleu = 0;
        }
        public byte Rouge { get { return rouge; } }
        public byte Vert { get { return vert; } }
        public byte Bleu { get { return bleu; } }
    }
}



