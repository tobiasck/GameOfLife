using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GameOfLife
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Raster r = new Raster();
            while (true)
            {
                Console.Clear();
                r.zeichneRaster();
                Thread.Sleep(50);
                r.berechneNaechsteGeneration();
            }
        }
    }
}
