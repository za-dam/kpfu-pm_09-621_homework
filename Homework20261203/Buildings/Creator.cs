namespace Buildings;

// Вместо приватного конструктора мы могли бы просто сделать класс статическим...
public class Creator
{
    private static readonly Dictionary<uint, Building> _buildings = new();

    private Creator()
    {
    }

    private static uint RegisterBuild(Building build)
    {
        _buildings.Add(build.Number, build);
        return build.Number;
    }

    public static uint CreateBuild() => RegisterBuild(new Building());

    public static uint CreateBuild(double height, ushort floors) 
        => RegisterBuild(new Building(height, floors));

    public static uint CreateBuild(double height, ushort floors, ushort apartaments, ushort entrances) 
        => RegisterBuild(new Building(height, floors, apartaments, entrances));

    public static Building? GetBuild(uint number)
    {
        _buildings.TryGetValue(number, out var build);
        return build;
    }

    public static bool TryRemoveBuild(uint number)
    {
        return _buildings.Remove(number);
    }
}
