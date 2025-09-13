using Avalonia.Media;

namespace WorldArchitect.Core
{
    public static class BiomeGenerator
    {
        public static BiomeType GetBiome(double height, double moisture)
        {
            if (height < 0.1) return BiomeType.DeepOcean;
            if (height < 0.2) return BiomeType.Ocean;
            if (height < 0.3) return BiomeType.Shore;

            if (height > 0.8) return BiomeType.Ice;

            if (moisture < 0.3) return BiomeType.Desert;
            if (moisture < 0.6) return height < 0.6 ? BiomeType.Grassland : BiomeType.Forest;
            
            return height < 0.5 ? BiomeType.Swamp : BiomeType.Rainforest;
        }

        public static Color GetBiomeColor(BiomeType biome)
        {
            try
            {
                return biome switch
                {
                    BiomeType.DeepOcean => Color.FromRgb(0, 0, 100),
                    BiomeType.Ocean => Color.FromRgb(0, 0, 200),
                    BiomeType.Shore => Color.FromRgb(210, 180, 140),
                    BiomeType.Desert => Color.FromRgb(250, 230, 160),
                    BiomeType.Grassland => Color.FromRgb(120, 180, 80),
                    BiomeType.Forest => Color.FromRgb(50, 120, 50),
                    BiomeType.Rainforest => Color.FromRgb(0, 100, 0),
                    BiomeType.Swamp => Color.FromRgb(100, 120, 80),
                    BiomeType.Tundra => Color.FromRgb(200, 200, 180),
                    BiomeType.Ice => Color.FromRgb(240, 240, 240),
                    _ => Color.FromRgb(255, 0, 255) // Яркий цвет для неизвестных биомов
                };
            }
            catch
            {
                return Color.FromRgb(255, 0, 255); // Fallback цвет при ошибке
            }
        }
    }
}