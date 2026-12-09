namespace TumakovTasks1314;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class BuildingDeveloperInfoAttribute : Attribute
{
    public string DeveloperName { get; }
    public string OrganizationName { get; }

    public BuildingDeveloperInfoAttribute(string developerName, string organizationName)
    {
        DeveloperName = developerName;
        OrganizationName = organizationName;
    }
}
