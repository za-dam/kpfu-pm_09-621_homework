namespace TumakovTasks1314.Buildings;

public class Buildings
{
    private readonly Building?[] _buildings = new Building?[10];
    public int Capacity => _buildings.Length;

    public Building? this[int index]
    {
        get
        {
            if (index < 0 || index >= _buildings.Length)
                throw new IndexOutOfRangeException($"Ошибка: Индекс здания должен быть от 0 до {_buildings.Length}.");

            return _buildings[index];
        }

        set
        {
            if (index < 0 || index >= _buildings.Length)
                throw new IndexOutOfRangeException($"Ошибка: Индекс здания должен быть от 0 до {_buildings.Length}.");

            _buildings[index] = value;
        }
    }

    public Building? this[uint buildingNumber]
    {
        get
        {
            foreach (Building? building in _buildings)
            {
                if (building is not null && building.Number == buildingNumber)
                {
                    return building;
                }
            }

            return null;
        }
    }
}
