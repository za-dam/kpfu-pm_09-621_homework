namespace TumakovTasks1314;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class DeveloperInfoAttribute : Attribute
{
    public string DeveloperName { get; }
    public string? DevelopmentDate { get; set; }

    public DeveloperInfoAttribute(string developerName)
    {
        DeveloperName = developerName;
    }
}
