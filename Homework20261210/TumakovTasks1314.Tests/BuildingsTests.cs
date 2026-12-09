using BuildingsCollection = TumakovTasks1314.Buildings.Buildings;

namespace TumakovTasks1314.Tests;

public class BuildingsTests
{
    [Fact]
    public void Capacity_NewInstance_ReturnsTen()
    {
        var buildings = new BuildingsCollection();

        Assert.Equal(10, buildings.Capacity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(9)]
    public void IntIndexer_DefaultState_ReturnsNull(int index)
    {
        var buildings = new BuildingsCollection();

        Building? result = buildings[index];

        Assert.Null(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(9)]
    public void IntIndexer_SetAndGetValidIndex_StoresAndReturnsSameBuilding(int index)
    {
        var buildings = new BuildingsCollection();
        var building = new Building(30.0, 10, 80, 2);

        buildings[index] = building;
        Building? actual = buildings[index];

        Assert.Same(building, actual);
    }

    [Fact]
    public void IntIndexer_SetNullToOccupiedSlot_ClearsSlot()
    {
        var buildings = new BuildingsCollection();
        buildings[3] = new Building();

        buildings[3] = null;

        Assert.Null(buildings[3]);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(10)]
    [InlineData(50)]
    public void IntIndexer_GetOutOfRangeIndex_ThrowsIndexOutOfRangeException(int invalidIndex)
    {
        var buildings = new BuildingsCollection();

        Assert.Throws<IndexOutOfRangeException>(() => _ = buildings[invalidIndex]);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(10)]
    [InlineData(50)]
    public void IntIndexer_SetOutOfRangeIndex_ThrowsIndexOutOfRangeException(int invalidIndex)
    {
        var buildings = new BuildingsCollection();
        var building = new Building();

        Assert.Throws<IndexOutOfRangeException>(() => buildings[invalidIndex] = building);
    }

    [Fact]
    public void UintIndexer_ExistingBuildingNumber_ReturnsMatchingBuilding()
    {
        var buildings = new BuildingsCollection();
        var first = new Building(15.0, 5);
        var second = new Building(30.0, 10);
        var third = new Building(45.0, 15);

        buildings[0] = first;
        buildings[4] = second;
        buildings[9] = third;

        Assert.Same(first, buildings[first.Number]);
        Assert.Same(second, buildings[second.Number]);
        Assert.Same(third, buildings[third.Number]);
    }

    [Theory]
    [InlineData(0u)]
    [InlineData(999999u)]
    public void UintIndexer_NonExistentBuildingNumber_ReturnsNull(uint nonExistentNumber)
    {
        var buildings = new BuildingsCollection();
        buildings[0] = new Building();

        Building? result = buildings[nonExistentNumber];

        Assert.Null(result);
    }

    [Fact]
    public void UintIndexer_EmptyCollection_ReturnsNull()
    {
        var buildings = new BuildingsCollection();
        var externalBuilding = new Building();

        Building? result = buildings[externalBuilding.Number];

        Assert.Null(result);
    }
}
