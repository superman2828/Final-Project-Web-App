namespace Final_Project_Web_App.Models
{
    public class ScheduleGame
    {
        public int Week { get; set; }
        public string Day { get; set; } = string.Empty;
        public string AwayTeam { get; set; } = string.Empty;
        public string HomeTeam { get; set; } = string.Empty;
        public string AwayColor { get; set; } = string.Empty;
        public string HomeColor { get; set; } = string.Empty;
    }
}
