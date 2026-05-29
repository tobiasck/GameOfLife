using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameOfLife
{
    internal class Raster
    {

        public string[,] raster;

        public Raster()
        {
            string[,] fill= new string[20,20];
            for (int i = 0; i < 20; i++)
            {
                for (int j  = 0; j < 20; j++)
                {
                    fill[i, j] = "-";
                }
            }
            this.raster = fill;
            this.raster[10,8] = "X";
            this.raster[11, 9] = "X";
            this.raster[12, 7] = "X";

            this.raster[12, 8] = "X";
            this.raster[12, 9] = "X";
        }


        public void zeichneRaster()
        {
            Console.WriteLine();

            for (int i = 0; i < this.raster.GetLength(1); i++)
            {
                for (int j = 0;j < this.raster.GetLength(0); j++)
                {
                    Console.Write(this.raster[j, i]);
                    Console.Write(" ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();
        }


        public void berechneNaechsteGeneration()
        {
            string[,] nextGen = new string[this.raster.GetLength(0),this.raster.GetLength(1)];
            for (int i = 0; i < this.raster.GetLength(1); i++)
            {
                for (int j = 0; j < this.raster.GetLength(0); j++)
                {
                    int leben = ueberpruefeLebendeNachbarn(j, i);

                    if (leben == 2)
                    {
                        nextGen[j, i] = this.raster[j,i];
                    }
                    else if (leben == 3)
                    {
                        nextGen[j, i] = "X";
                    }
                    else{
                        nextGen[j,i] = "-";
                    }
                }
            }
            this.raster = nextGen;
        }

        public int ueberpruefeLebendeNachbarn(int x, int y)
        {
            int wert = 0;
            string check =""; 
            if (x == 0)
            {
                if(y != 0 && y != 19)
                {
                    check = "bcdef";
                }
                else if (y == 0)
                {
                    check = "def";
                }
                else if (y == 19)
                {
                    check = "bcd";
                }
            }
            else if (x == 19)
            {
                if (y != 0 && y != 19)
                {
                    check = "abfgh";
                }
                else if (y == 0)
                {
                    check = "fgh";
                }
                else if (y == 19)
                {
                    check = "abh";
                }
            }
            else if(y == 0)
            {
                check = "defgh";
            }
            else if(y == 19)
            {
                check = "abcdh";
            }
            else
            {
                check = "abcdefgh";
            }

            if (check.Contains("a") == true) { if (this.raster[x - 1, y - 1] == "X") { wert++; } }
            if (check.Contains("b") == true) { if (this.raster[x + 0, y - 1] == "X") { wert++; } }
            if (check.Contains("c") == true) { if (this.raster[x + 1, y - 1] == "X") { wert++; } }
            if (check.Contains("d") == true) { if (this.raster[x + 1, y + 0] == "X") { wert++; } }
            if (check.Contains("e") == true) { if (this.raster[x + 1, y + 1] == "X") { wert++; } }
            if (check.Contains("f") == true) { if (this.raster[x + 0, y + 1] == "X") { wert++; } }
            if (check.Contains("g") == true) { if (this.raster[x - 1, y + 1] == "X") { wert++; } }
            if (check.Contains("h") == true) { if (this.raster[x - 1, y + 0] == "X") { wert++; } }

            return wert;
        }
    }
}
