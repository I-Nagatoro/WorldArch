using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace WorldArchitect.Core
{
    public class WorldRenderer
    {
        public WriteableBitmap? RenderBiomeMap(BiomeType[,] biomeMap)
        {
            try
            {
                int width = biomeMap.GetLength(0);
                int height = biomeMap.GetLength(1);
        
                Console.WriteLine($"Creating bitmap: {width}x{height}");
        
                if (width == 0 || height == 0)
                {
                    Console.WriteLine("Empty biome map, skipping bitmap creation");
                    return null;
                }

                var bitmap = new WriteableBitmap(
                    new PixelSize(width, height), 
                    new Vector(96, 96), 
                    PixelFormat.Bgra8888, 
                    AlphaFormat.Opaque);

                using (var buffer = bitmap.Lock())
                {
                    unsafe
                    {
                        byte* ptr = (byte*)buffer.Address;
                
                        for (int y = 0; y < height; y++)
                        {
                            for (int x = 0; x < width; x++)
                            {
                                var color = BiomeGenerator.GetBiomeColor(biomeMap[x, y]);
                        
                                int offset = (y * width + x) * 4;
                                ptr[offset] = color.B;     // Blue
                                ptr[offset + 1] = color.G; // Green
                                ptr[offset + 2] = color.R; // Red
                                ptr[offset + 3] = 255;     // Alpha (fully opaque)
                        
                                // Отладочный вывод для первых нескольких пикселей
                                if (x < 3 && y < 3)
                                {
                                    Console.WriteLine($"Pixel [{x},{y}]: {biomeMap[x,y]} -> {color}");
                                }
                            }
                        }
                    }
                }
        
                Console.WriteLine("Bitmap created successfully");
                return bitmap;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in RenderBiomeMap: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return null;
            }
        }

        public async Task<WriteableBitmap?> RenderBiomeMapAsync(BiomeType[,] biomeMap)
        {
            return await Task.Run(() => RenderBiomeMap(biomeMap));
        }
    }
}