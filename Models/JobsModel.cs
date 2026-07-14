namespace JobApi.Models;

public class Job
{
    public int JobId { set; get; }
    public string JobTitile { set; get; } = string.Empty;

    public string JobSkill { set; get; } = string.Empty;
}