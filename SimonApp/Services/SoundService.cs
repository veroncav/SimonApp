using Plugin.Maui.Audio;

namespace SimonSaysApp.Services;

public class SoundService
{
    private readonly IAudioManager _audioManager;
    private readonly Dictionary<int, IAudioPlayer> _players = new();

    public SoundService(IAudioManager audioManager)
    {
        _audioManager = audioManager;
        for (int i = 0; i < 4; i++)
        {
            try
            {
                _players[i] = _audioManager.CreatePlayer($"tone{i}.wav");
            }
            catch { }
        }
    }

    public void PlayTone(int index)
    {
        if (_players.ContainsKey(index))
        {
            var p = _players[index];
            p.Stop();
            p.Play();
        }
    }
}
