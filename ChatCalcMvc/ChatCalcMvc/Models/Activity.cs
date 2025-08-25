namespace ChatCalcMvc.Models;

public class Activity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string EventType { get; set; } = "calc";
    public string? Expression { get; set; }
    public double? ResultNumeric { get; set; }
    public string? ResultWords { get; set; }
    public string? MetaJson { get; set; }
    public DateTime CreatedUtc { get; set; }
}
