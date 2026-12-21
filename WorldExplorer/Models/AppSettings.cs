namespace WorldExplorer.Models;

public class AppSettings
{
    public string Theme { get; set; } = "System";
    public string DefaultSort { get; set; } = "Name";
    public string DefaultRegion { get; set; } = "All";
    public int QuizQuestionCount { get; set; } = 10;
    public string? AvatarPath { get; set; }
}
