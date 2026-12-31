using System;
using System.Linq;
using EFT;
using EFT.Interactive;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;

namespace LastShift;

/// <summary>Keeps everyone out of the closed areas for as long as the raid lasts.</summary>
internal static class Yards
{
    // The game's own invisible walls at the end of the map. Bullets and eyes go through.
    private const string WallLayer = "LevelBorder";

    // On the floor of the main hall, where the game puts scavs.
    private static readonly Vector3 Hall = new(8.1f, 0.1f, -8.6f);

    private static GameObject _root;
    private static Vector3 _lastInside;

    public static void Close()
    {
        if (_root != null)
        {
            return;
        }

        _lastInside = Hall;
        _root = new GameObject("LastShiftWalls");
        foreach (var wall in ClosedAreas.Walls)
        {
            var part = Part(wall);
            part.layer = LayerMask.NameToLayer(WallLayer);
            part.AddComponent<BoxCollider>().size = Size(wall);
        }

        foreach (var ground in ClosedAreas.Ground)
        {
            var hole = Part(ground).AddComponent<NavMeshObstacle>();
            hole.shape = NavMeshObstacleShape.Box;
            hole.size = Size(ground);
            hole.carveOnlyStationary = false;
            hole.carving = true;
        }

        var locked = 0;
        foreach (var door in Object.FindObjectsOfType<WorldInteractiveObject>())
        {
            if (!ClosedAreas.Doors.Contains(door.Id))
            {
                continue;
            }

            try
            {
                if (door.DoorState == EDoorState.Open)
                {
                    door.ForceCloseLocalDoor(false);
                }

                door.ForceLockedState();
                door.Operatable = false;
                locked++;
            }
            catch (Exception exception)
            {
                // The wall behind it is enough.
                LastShiftPlugin.LogSource.LogWarning($"Could not lock {door.Id}. {exception.Message.Split('\n')[0]}");
            }
        }

        LastShiftPlugin.Detail($"Closed the outside: {ClosedAreas.Walls.Length} walls, {locked} doors.");
    }

    public static void Open()
    {
        if (_root != null)
        {
            Object.Destroy(_root);
        }

        _root = null;
    }

    /// <summary>For whoever starts out there or gets there in a way nobody thought of.</summary>
    public static void Tick(Player me)
    {
        if (!IsClosed(me.Position))
        {
            _lastInside = me.Position;
            return;
        }

        LastShiftPlugin.LogSource.LogInfo($"Brought the player back inside from {me.Position}.");
        me.Teleport(_lastInside, true);
    }

    public static bool IsClosed(Vector3 place)
    {
        return ClosedAreas.Contain(place.x, place.y, place.z);
    }

    /// <summary>Where an enemy goes who is out there and has no better place.</summary>
    public static Vector3 Inside => Hall;

    private static GameObject Part(Block block)
    {
        var part = new GameObject("Part");
        part.transform.SetParent(_root.transform, false);
        part.transform.position = new Vector3((block.X0 + block.X1) / 2, (block.Y0 + block.Y1) / 2, (block.Z0 + block.Z1) / 2);
        return part;
    }

    private static Vector3 Size(Block block)
    {
        return new Vector3(block.X1 - block.X0, block.Y1 - block.Y0, block.Z1 - block.Z0);
    }
}
