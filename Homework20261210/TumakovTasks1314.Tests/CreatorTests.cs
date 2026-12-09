namespace TumakovTasks1314.Tests;

public class CreatorTests
{
    [Fact]
    public void CreateBuild_Default_CreatesAndRegistersBuildingWithDefaults()
    {
        uint number = Creator.CreateBuild();

        try
        {
            Building? build = Creator.GetBuild(number);

            Assert.NotNull(build);
            Assert.Equal(number, build.Number);
            Assert.Equal(3.0, build.Height);
            Assert.Equal((ushort)1, build.Floors);
            Assert.Equal((ushort)1, build.Apartaments);
            Assert.Equal((ushort)1, build.Entrances);
        }
        finally
        {
            Creator.TryRemoveBuild(number);
        }
    }

    [Theory]
    [InlineData(15.5, 5)]
    [InlineData(0, 0)]
    [InlineData(100.0, 25)]
    public void CreateBuild_HeightAndFloors_CreatesAndRegistersBuildingWithProperties(
        double height, ushort floors)
    {
        uint number = Creator.CreateBuild(height, floors);

        try
        {
            Building? build = Creator.GetBuild(number);

            Assert.NotNull(build);
            Assert.Equal(number, build.Number);
            Assert.Equal(height, build.Height);
            Assert.Equal(floors, build.Floors);
            Assert.Equal(floors, build.Apartaments);
            Assert.Equal((ushort)1, build.Entrances);
        }
        finally
        {
            Creator.TryRemoveBuild(number);
        }
    }

    [Theory]
    [InlineData(30.0, 10, 120, 3)]
    [InlineData(0, 0, 0, 0)]
    [InlineData(45.5, 14, 112, 2)]
    public void CreateBuild_AllParameters_CreatesAndRegistersBuildingWithAllProperties(
        double height, ushort floors, ushort apartaments, ushort entrances)
    {
        uint number = Creator.CreateBuild(height, floors, apartaments, entrances);

        try
        {
            Building? build = Creator.GetBuild(number);

            Assert.NotNull(build);
            Assert.Equal(number, build.Number);
            Assert.Equal(height, build.Height);
            Assert.Equal(floors, build.Floors);
            Assert.Equal(apartaments, build.Apartaments);
            Assert.Equal(entrances, build.Entrances);
        }
        finally
        {
            Creator.TryRemoveBuild(number);
        }
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-100.0)]
    public void CreateBuild_NegativeHeight_ThrowsArgumentException(double negativeHeight)
    {
        Assert.Throws<ArgumentException>(() => Creator.CreateBuild(negativeHeight, 5));
        Assert.Throws<ArgumentException>(() => Creator.CreateBuild(negativeHeight, 5, 20, 1));
    }

    [Fact]
    public void CreateBuild_MultipleBuildings_GeneratesUniqueNumbersAndStoresAll()
    {
        uint firstNumber = Creator.CreateBuild();
        uint secondNumber = Creator.CreateBuild(20.0, 6);

        try
        {
            Assert.NotEqual(firstNumber, secondNumber);
            Assert.NotNull(Creator.GetBuild(firstNumber));
            Assert.NotNull(Creator.GetBuild(secondNumber));
        }
        finally
        {
            Creator.TryRemoveBuild(firstNumber);
            Creator.TryRemoveBuild(secondNumber);
        }
    }

    [Theory]
    [InlineData(0u)]
    [InlineData(999999u)]
    public void GetBuild_NonExistentNumber_ReturnsNull(uint nonExistentNumber)
    {
        Building? build = Creator.GetBuild(nonExistentNumber);

        Assert.Null(build);
    }

    [Fact]
    public void TryRemoveBuild_ExistingBuilding_RemovesFromDictionaryAndReturnsTrue()
    {
        uint number = Creator.CreateBuild();

        bool removed = Creator.TryRemoveBuild(number);
        Building? buildAfterRemoval = Creator.GetBuild(number);

        Assert.True(removed);
        Assert.Null(buildAfterRemoval);
    }

    [Fact]
    public void TryRemoveBuild_CalledTwiceForSameNumber_SecondCallReturnsFalse()
    {
        uint number = Creator.CreateBuild();

        bool firstResult = Creator.TryRemoveBuild(number);
        bool secondResult = Creator.TryRemoveBuild(number);

        Assert.True(firstResult);
        Assert.False(secondResult);
    }

    [Theory]
    [InlineData(0u)]
    [InlineData(888888u)]
    public void TryRemoveBuild_NonExistentNumber_ReturnsFalse(uint nonExistentNumber)
    {
        bool result = Creator.TryRemoveBuild(nonExistentNumber);

        Assert.False(result);
    }
}
