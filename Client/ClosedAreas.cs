using System.Linq;

namespace LastShift;

/// <summary>A part of Factory, between two corners.</summary>
public readonly record struct Block(float X0, float Y0, float Z0, float X1, float Y1, float Z1)
{
    public bool Contains(float x, float y, float z)
    {
        return x >= X0 && x <= X1 && y >= Y0 && y <= Y1 && z >= Z0 && z <= Z1;
    }
}

/// <summary>The two parts of Factory under the open sky: the yard in the south and the loading area at the Gate_o exit. The enemies cannot walk in the second one at all.</summary>
public static class ClosedAreas
{
    // The offices upstairs stick out over the loading area, and stay open.
    public static readonly Block[] Areas =
    {
        new(-10.8f, -1, -60, 41.3f, 14, -41.4f),
        new(-10.8f, -1, -41.4f, 17.5f, 14, -40.1f),
        new(7.1f, -1, 46.1f, 33.8f, 4, 49),
        new(7.1f, -1, 49, 33.8f, 14, 70),
        new(7.1f, -1, 43.6f, 10.5f, 14, 49)
    };

    /// <summary>The player cannot get through these. They stand right behind the walls, doors and windows.</summary>
    public static readonly Block[] Walls =
    {
        new(-11, -1, -40.1f, 17.7f, 14, -39.9f),
        new(17.5f, -1, -41.4f, 17.7f, 14, -36),
        new(17.5f, -1, -41.4f, 41.5f, 14, -41.2f),
        new(41.3f, -1, -57, 41.5f, 14, -41.2f),
        new(7, -1, 43.4f, 10.7f, 14, 43.6f),
        new(10.5f, 4, 43.4f, 10.7f, 14, 49),
        new(10.5f, -1, 43.4f, 10.7f, 4.4f, 46.1f),
        new(10.5f, -1, 45.9f, 33.9f, 4.4f, 46.1f),
        new(10.5f, 4.2f, 45.9f, 33.9f, 4.4f, 49),
        new(10.5f, 4.2f, 48.8f, 33.9f, 14, 49),
        new(6.9f, -1, 43.4f, 7.1f, 14, 69)
    };

    /// <summary>The yard is the only one of them that the enemies know their way in.</summary>
    public static readonly Block[] Ground =
    {
        new(-10.8f, -1, -57, 41.2f, 3, -41.6f),
        new(-10.8f, -1, -41.6f, 17.4f, 3, -40.2f)
    };

    /// <summary>The door to the yard that is open otherwise, and the one that is locked already.</summary>
    public static readonly string[] Doors = { "door_Factory_Rework_Background_00022", "door_Factory_Rework_Background_00016" };

    public static bool Contain(float x, float y, float z)
    {
        return Areas.Any(area => area.Contains(x, y, z));
    }
}
