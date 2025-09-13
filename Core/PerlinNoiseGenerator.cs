using System;

namespace WorldArchitect.Core
{
    public class PerlinNoiseGenerator
    {
        private readonly int[] _permutation;

        public PerlinNoiseGenerator(int seed = 0)
        {
            var rand = new Random(seed);
            int[] p = new int[256];
            
            for (int i = 0; i < 256; i++) p[i] = i;
            
            // Более эффективное перемешивание
            for (int i = 255; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                (p[i], p[j]) = (p[j], p[i]);
            }

            // Создаем удвоенный массив
            _permutation = new int[512];
            for (int i = 0; i < 512; i++)
                _permutation[i] = p[i & 255];
        }

        public double Noise(double x, double y)
        {
            int X = (int)Math.Floor(x) & 255;
            int Y = (int)Math.Floor(y) & 255;

            x -= Math.Floor(x);
            y -= Math.Floor(y);

            double u = Fade(x);
            double v = Fade(y);

            int A = _permutation[X] + Y;
            int AA = _permutation[A & 511];
            int AB = _permutation[(A + 1) & 511];
            int B = _permutation[X + 1] + Y;
            int BA = _permutation[B & 511];
            int BB = _permutation[(B + 1) & 511];

            return Lerp(v, 
                   Lerp(u, Grad(_permutation[AA], x, y), 
                        Grad(_permutation[BA], x - 1, y)),
                   Lerp(u, Grad(_permutation[AB], x, y - 1), 
                        Grad(_permutation[BB], x - 1, y - 1)));
        }

        public double OctaveNoise(double x, double y, int octaves, double persistence = 0.5)
        {
            double total = 0;
            double frequency = 1;
            double amplitude = 1;
            double maxValue = 0;

            for (int i = 0; i < octaves; i++)
            {
                total += Noise(x * frequency, y * frequency) * amplitude;
                maxValue += amplitude;
                amplitude *= persistence;
                frequency *= 2;
            }

            return total / maxValue;
        }

        private static double Fade(double t) => t * t * t * (t * (t * 6 - 15) + 10);
        private static double Lerp(double t, double a, double b) => a + t * (b - a);
        
        private static double Grad(int hash, double x, double y)
        {
            int h = hash & 15;
            double u = h < 8 ? x : y;
            double v = h < 4 ? y : (h == 12 || h == 14 ? x : 0);
            return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
        }
    }
}