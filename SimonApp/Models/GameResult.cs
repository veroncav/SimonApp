namespace SimonSaysApp.Models
{
    public class GameResult
    {
        public string PlayerName { get; set; } = "Player";
        public int Score { get; set; }
        public int LevelReached { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"{PlayerName} Ч {Score} очков (уровень {LevelReached}) Ч {Date:dd.MM.yyyy HH:mm}";
        }
    }
}
