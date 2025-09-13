using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using System;
using System.Globalization;
using System.Threading.Tasks;
using WorldArchitect.Core;

namespace WorldArchitect.Views
{
    public partial class MapRender : UserControl
    {
        public static readonly StyledProperty<BiomeType[,]?> BiomeMapProperty =
            AvaloniaProperty.Register<MapRender, BiomeType[,]?>(nameof(BiomeMap));

        private Camera _camera = new Camera();
        private Point? _lastMousePosition;
        private bool _isDragging = false;
        private WriteableBitmap? _currentBitmap;
        private WorldRenderer _worldRenderer = new WorldRenderer();
        private DateTime _lastRenderTime = DateTime.Now;
        private const double TargetFps = 60.0;
        private const double MinFrameTime = 1000.0 / TargetFps;

        public BiomeType[,]? BiomeMap
        {
            get => GetValue(BiomeMapProperty);
            set => SetValue(BiomeMapProperty, value);
        }


        public MapRender()
        {
            InitializeComponent();
            BiomeMap = new BiomeType[0, 0];

            // Подключаем обработчики событий мыши
            PointerWheelChanged += OnPointerWheelChanged;
            PointerPressed += OnPointerPressed;
            PointerMoved += OnPointerMoved;
            PointerReleased += OnPointerReleased;
    
            // Включаем обработку жестов
            Focusable = true;
            IsHitTestVisible = true;
    
            Console.WriteLine("MapRender initialized with event handlers");
        }
        
        private async Task UpdateBitmapAsync()
        {
            Console.WriteLine("UpdateBitmapAsync started");
    
            if (BiomeMap == null) 
            {
                Console.WriteLine("BiomeMap is null, skipping bitmap update");
                return;
            }

            try
            {
                Console.WriteLine($"Starting bitmap creation for {BiomeMap.GetLength(0)}x{BiomeMap.GetLength(1)} map");
                _currentBitmap = await _worldRenderer.RenderBiomeMapAsync(BiomeMap);
        
                if (_currentBitmap == null)
                {
                    Console.WriteLine("Bitmap creation failed - returned null");
                }
                else
                {
                    Console.WriteLine($"Bitmap created successfully: {_currentBitmap.Size.Width}x{_currentBitmap.Size.Height}");
                }
        
                InvalidateVisual();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating bitmap: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
        

        private void OnPointerWheelChanged(object? sender, PointerWheelEventArgs e)
        {
            Console.WriteLine($"Mouse wheel: {e.Delta}");
            var position = e.GetPosition(this);
            _camera.Zoom(e.Delta.Y, position.X, position.Y);
            InvalidateVisual();
        }

        private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            var point = e.GetCurrentPoint(this);
            if (point.Properties.IsLeftButtonPressed)
            {
                Console.WriteLine("Mouse pressed");
                _lastMousePosition = e.GetPosition(this);
                _isDragging = true;
            }
        }

        private void OnPointerMoved(object? sender, PointerEventArgs e)
        {
            if (_isDragging && _lastMousePosition.HasValue)
            {
                Console.WriteLine("Mouse moving while dragging");
                var newPosition = e.GetPosition(this);
                var delta = newPosition - _lastMousePosition.Value;
                _camera.Pan(delta.X, delta.Y);
                _lastMousePosition = newPosition;
                InvalidateVisual();
            }
        }

        private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
        {
            if (e.InitialPressMouseButton == MouseButton.Left)
            {
                Console.WriteLine("Mouse released");
                _isDragging = false;
                _lastMousePosition = null;
            }
        }

        private void RequestRender()
        {
            var now = DateTime.Now;
            var timeSinceLastRender = (now - _lastRenderTime).TotalMilliseconds;

            if (timeSinceLastRender >= MinFrameTime)
            {
                _lastRenderTime = now;
                InvalidateVisual();
            }
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);
    
            if (_currentBitmap == null)
            {
                // Отрисовка заглушки
                return;
            }

            // Используем параметры камеры для преобразования координат
            var visibleWidth = Bounds.Width / _camera.Scale;
            var visibleHeight = Bounds.Height / _camera.Scale;
    
            var startX = (int)Math.Max(0, Math.Floor(_camera.X));
            var startY = (int)Math.Max(0, Math.Floor(_camera.Y));
    
            var endX = (int)Math.Min(_currentBitmap.Size.Width, Math.Ceiling(_camera.X + visibleWidth));
            var endY = (int)Math.Min(_currentBitmap.Size.Height, Math.Ceiling(_camera.Y + visibleHeight));

            // Рисуем только видимую часть
            var sourceRect = new Rect(startX, startY, endX - startX, endY - startY);
            var destRect = new Rect(
                (startX - _camera.X) * _camera.Scale,
                (startY - _camera.Y) * _camera.Scale,
                (endX - startX) * _camera.Scale,
                (endY - startY) * _camera.Scale);

            context.DrawImage(_currentBitmap, sourceRect, destRect);
        }
        
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
    
            if (change.Property == BiomeMapProperty)
            {
                Console.WriteLine("BiomeMap property changed, updating bitmap");
                _ = UpdateBitmapAsync(); // Запускаем обновление битмапа
            }
        }
    }
}