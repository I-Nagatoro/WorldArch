using System;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WorldArchitect.Core;
using System.Threading.Tasks;
using Avalonia.Threading;

namespace WorldArchitect.ViewModels;

public partial class MainWindowViewModel : INotifyPropertyChanged
{
    private int _seed = 777;
    private double _scale = 0.015;
    private int _octaves = 10;
    private double _persistence = 0.3;
    private BiomeType[,]? _biomeMap;
    private bool _isGenerating = false;
    


    public int Seed
    {
        get => _seed;
        set { _seed = value; OnPropertyChanged(); }
    }

    public double Scale
    {
        get => _scale;
        set { _scale = value; OnPropertyChanged(); }
    }

    public int Octaves
    {
        get => _octaves;
        set { _octaves = value; OnPropertyChanged(); }
    }

    public double Persistence
    {
        get => _persistence;
        set { _persistence = value; OnPropertyChanged(); }
    }

    public BiomeType[,]? BiomeMap
    {
        get => _biomeMap;
        set { _biomeMap = value; OnPropertyChanged(); }
    }

    public bool IsGenerating
    {
        get => _isGenerating;
        set { _isGenerating = value; OnPropertyChanged(); }
    }

    // Измените тип на IAsyncRelayCommand или RelayCommand
    public IAsyncRelayCommand GenerateCommand { get; }

    public MainWindowViewModel()
    {
        BiomeMap = new BiomeType[1, 1]; 
    
        GenerateCommand = new AsyncRelayCommand(GenerateWorldAsync, () => !IsGenerating);
        _ = GenerateWorldAsync();
    }

    public async Task GenerateWorldAsync()
    {
        if (IsGenerating) return;
    
        IsGenerating = true;
        GenerateCommand.NotifyCanExecuteChanged();
    
        try
        {
            await Task.Run(() =>
            {
                var heightNoiseGen = new PerlinNoiseGenerator(Seed);
                var moistureNoiseGen = new PerlinNoiseGenerator(Seed + 1);

                int size = 1000;
                var biomeMap = new BiomeType[size, size];
                

                Parallel.For(0, size, x =>
                {
                    for (int y = 0; y < size; y++)
                    {
                        double height = heightNoiseGen.OctaveNoise(x * Scale, y * Scale, Octaves, Persistence);
                        double moisture = moistureNoiseGen.OctaveNoise(x * Scale, y * Scale, Octaves, Persistence);
                        biomeMap[x, y] = BiomeGenerator.GetBiome(height, moisture);
                    }
                });

                Dispatcher.UIThread.InvokeAsync(() =>
                {
                    BiomeMap = biomeMap;
                    Console.WriteLine($"BiomeMap updated in UI thread: {biomeMap.GetLength(0)}x{biomeMap.GetLength(1)}");
                });
            });
        }
        finally
        {
            IsGenerating = false;
            GenerateCommand.NotifyCanExecuteChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}