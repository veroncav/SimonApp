using SimonSaysApp.Models;
using SimonSaysApp.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SimonSaysApp.ViewModels;

public class GameViewModel : BaseViewModel
{
    private readonly FileService _fileService;
    private readonly SoundService _sound;
    private readonly Random _rnd = new();
    private List<int> _sequence = new();
    private int _playerIndex = 0;

    public event Action<int>? RequestFlash;

    public ICommand StartCommand { get; }
    public ICommand ButtonCommand { get; }

    private string _status = "Tap Start";
    public string Status { get => _status; set => SetProperty(ref _status, value); }

    private int _score;
    public int Score { get => _score; set => SetProperty(ref _score, value); }

    public bool IsInputEnabled { get; private set; } = false;

    public GameViewModel(FileService fileService, SoundService sound)
    {
        _fileService = fileService;
        _sound = sound;

        StartCommand = new Command(async () => await StartGame());
        ButtonCommand = new Command<int>(async idx => await OnButtonPressed(idx));
    }

    public async Task StartGame()
    {
        _sequence.Clear();
        Score = 0;
        Status = "Starting...";
        await Task.Delay(300);
        await NextRound();
    }

    private async Task NextRound()
    {
        IsInputEnabled = false;
        _sequence.Add(_rnd.Next(0, 4));
        Score = _sequence.Count;
        Status = $"Round {Score}";
        await PlaySequence();
        IsInputEnabled = true;
        _playerIndex = 0;
    }

    private async Task PlaySequence()
    {
        foreach (var idx in _sequence)
        {
            RequestFlash?.Invoke(idx);
            await Task.Delay(600);
        }
    }

    private async Task OnButtonPressed(int idx)
    {
        if (!IsInputEnabled) return;

        RequestFlash?.Invoke(idx);

        if (_sequence[_playerIndex] != idx)
        {
            Status = "Wrong!";
            IsInputEnabled = false;

            // сохранить результат в TXT
            var result = new GameResult { Score = Score - 1, LevelReached = Score - 1 };
            await _fileService.SaveResultAsync(result);

            return;
        }

        _playerIndex++;
        if (_playerIndex >= _sequence.Count)
            await Task.Delay(400).ContinueWith(async _ => await NextRound());
        else
            Status = "Continue...";
    }
}
