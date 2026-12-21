namespace WorldExplorer.Models;

public class QuizResult
{
    public DateTime PlayedAt { get; set; } = DateTime.Now;
    public int Score { get; set; }
    public int Total { get; set; }
    public double Percentage => Total == 0 ? 0 : Math.Round(100.0 * Score / Total);
}
