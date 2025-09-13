using System;

namespace WorldArchitect.Core
{
    public class Camera
    {
        public double X { get; set; } = 0;
        public double Y { get; set; } = 0;
        public double Scale { get; set; } = 1.0;

        public void Pan(double deltaX, double deltaY)
        {
            X -= deltaX / Scale;
            Y -= deltaY / Scale;
            Console.WriteLine($"Camera panned to: {X}, {Y}");
        }

        public void Zoom(double delta, double centerX, double centerY)
        {
            var oldScale = Scale;
            Scale *= Math.Exp(delta * 0.1);
            Scale = Math.Max(0.1, Math.Min(10, Scale)); // Ограничиваем масштаб
        
            // Корректируем позицию для сохранения центра масштабирования
            var scaleRatio = Scale / oldScale;
            X = centerX / oldScale - (centerX / Scale - X) * scaleRatio;
            Y = centerY / oldScale - (centerY / Scale - Y) * scaleRatio;
        
            Console.WriteLine($"Camera zoomed: {Scale}");
        }
    }
}