using System.Reflection;

namespace TumakovTasks1314.Tests;

public class BuildingTests
{
    [Fact]
    public void Constructor_Default_SetsExpectedDefaultValues()
    {
        var building = new Building();

        Assert.True(building.Number > 0);
        Assert.Equal(3.0, building.Height);
        Assert.Equal((ushort)1, building.Floors);
        Assert.Equal((ushort)1, building.Apartaments);
        Assert.Equal((ushort)1, building.Entrances);
    }

    [Theory]
    [InlineData(15.5, 5)]
    [InlineData(0, 0)]
    [InlineData(100.0, 25)]
    public void Constructor_HeightAndFloors_SetsPropertiesAndDefaultsApartmentsAndEntrances(
        double height, ushort floors)
    {
        var building = new Building(height, floors);

        Assert.Equal(height, building.Height);
        Assert.Equal(floors, building.Floors);
        Assert.Equal(floors, building.Apartaments);
        Assert.Equal((ushort)1, building.Entrances);
    }

    [Theory]
    [InlineData(30.0, 10, 120, 3)]
    [InlineData(0, 0, 0, 0)]
    [InlineData(45.5, 14, 112, 2)]
    public void Constructor_AllParameters_SetsAllProperties(
        double height, ushort floors, ushort apartaments, ushort entrances)
    {
        var building = new Building(height, floors, apartaments, entrances);

        Assert.Equal(height, building.Height);
        Assert.Equal(floors, building.Floors);
        Assert.Equal(apartaments, building.Apartaments);
        Assert.Equal(entrances, building.Entrances);
    }

    [Fact]
    public void Constructor_TwoBuildingsCreated_GeneratesSequentialUniqueNumbers()
    {
        var first = new Building();
        var second = new Building();

        Assert.Equal(first.Number + 1, second.Number);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-100.0)]
    public void Constructor_NegativeHeight_ThrowsArgumentException(double negativeHeight)
    {
        Assert.Throws<ArgumentException>(() => new Building(negativeHeight, 5));
        Assert.Throws<ArgumentException>(() => new Building(negativeHeight, 5, 20, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(25.5)]
    public void Height_ValidValue_UpdatesProperty(double validHeight)
    {
        var building = new Building();

        building.Height = validHeight;

        Assert.Equal(validHeight, building.Height);
    }

    [Theory]
    [InlineData(-0.001)]
    [InlineData(-50.0)]
    public void Height_NegativeValue_ThrowsArgumentException(double negativeHeight)
    {
        var building = new Building();

        Assert.Throws<ArgumentException>(() => building.Height = negativeHeight);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    public void Floors_ValidValue_UpdatesProperty(ushort validFloors)
    {
        var building = new Building();

        building.Floors = validFloors;

        Assert.Equal(validFloors, building.Floors);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(200)]
    public void Apartaments_ValidValue_UpdatesProperty(ushort validApartments)
    {
        var building = new Building();

        building.Apartaments = validApartments;

        Assert.Equal(validApartments, building.Apartaments);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    public void Entrances_ValidValue_UpdatesProperty(ushort validEntrances)
    {
        var building = new Building();

        building.Entrances = validEntrances;

        Assert.Equal(validEntrances, building.Entrances);
    }

    [Theory]
    [InlineData(30.0, 10, 3.0)]
    [InlineData(10.0, 4, 2.5)]
    [InlineData(0.0, 5, 0.0)]
    public void GetFloorHeight_ValidFloors_ReturnsExpectedHeight(
        double height, ushort floors, double expectedFloorHeight)
    {
        var building = new Building(height, floors);

        double actual = building.GetFloorHeight();

        Assert.Equal(expectedFloorHeight, actual, precision: 5);
    }

    [Fact]
    public void GetFloorHeight_ZeroFloors_ReturnsPositiveInfinityOrNaN()
    {
        var buildingZeroHeight = new Building(0.0, 0);
        var buildingPositiveHeight = new Building(10.0, 0);

        Assert.True(double.IsNaN(buildingZeroHeight.GetFloorHeight()));
        Assert.True(double.IsPositiveInfinity(buildingPositiveHeight.GetFloorHeight()));
    }

    [Theory]
    [InlineData(100, 4, 25)]
    [InlineData(101, 4, 26)]
    [InlineData(0, 3, 0)]
    public void GetApartmentsPerEntrance_ValidEntrances_ReturnsCeilingDivision(
        ushort apartaments, ushort entrances, int expected)
    {
        var building = new Building(30.0, 5, apartaments, entrances);

        int actual = building.GetApartmentsPerEntrance();

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(100, 2, 10, 5)]
    [InlineData(101, 2, 10, 6)]
    [InlineData(0, 2, 5, 0)]
    public void GetApartmentsPerFloor_ValidParameters_ReturnsCeilingDivision(
        ushort apartaments, ushort entrances, ushort floors, int expected)
    {
        var building = new Building(30.0, floors, apartaments, entrances);

        int actual = building.GetApartmentsPerFloor();

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PrintEvenDistributionOfFloors_MultiEntranceAndFloor_WritesExpectedLayoutToConsole()
    {
        var building = new Building(12.0, 2, 7, 2);
        using var stringWriter = new StringWriter();
        TextWriter originalOut = Console.Out;
        Console.SetOut(stringWriter);

        try
        {
            building.PrintEvenDistributionOfFloors();
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        string expected = string.Join(Environment.NewLine, new[]
        {
            "Подъезд №1",
            "  Этаж 1 : Квартиры : [ 1, 2, ]",
            "  Этаж 2 : Квартиры : [ 3, 4, ]",
            "Подъезд №2",
            "  Этаж 1 : Квартиры : [ 5, 6, ]",
            "  Этаж 2 : Квартиры : [ 7, ]"
        });

        Assert.Equal(expected, stringWriter.ToString().Trim());
    }

    [Fact]
    public void PrintEvenDistributionOfFloors_ZeroApartments_WritesOnlyEntrances()
    {
        var building = new Building(12.0, 2, 0, 2);
        using var stringWriter = new StringWriter();
        TextWriter originalOut = Console.Out;
        Console.SetOut(stringWriter);

        try
        {
            building.PrintEvenDistributionOfFloors();
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        string expected = string.Join(Environment.NewLine, new[]
        {
            "Подъезд №1",
            "Подъезд №2"
        });

        Assert.Equal(expected, stringWriter.ToString().Trim());
    }

    [Fact]
    public void GetInfo_ReturnsFormattedBuildingDetails()
    {
        var building = new Building(30.0, 10, 80, 2);
        string expected = $""""
        Здание №.{building.Number} :
        - Высота : {building.Height} ;
        - Кол-во этажей : {building.Floors} ;
        - Общее кол-во квартир : {building.Apartaments} ;
        - Кол-во подъездов : {building.Entrances} ;
        - Высота этажа : {building.GetFloorHeight()} ;
        - Кол-во квартир на подъезд : {building.GetApartmentsPerEntrance()} ;
        - Кол-во квартир на этаже : {building.GetApartmentsPerFloor()} ;
        """";

        string actual = building.GetInfo();

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Building_HasBuildingDeveloperInfoAttributeWithExpectedValues()
    {
        var attribute = typeof(Building).GetCustomAttribute<BuildingDeveloperInfoAttribute>();

        Assert.NotNull(attribute);
        Assert.Equal("Daniar", attribute.DeveloperName);
        Assert.Equal("KFU", attribute.OrganizationName);
    }
}
