using System;
using System.Collections.Generic;

namespace func_rocket;

public class LevelsTask
{
    static readonly Physics standardPhysics = new();

    static readonly Rocket defaultRocket =
        new Rocket(new Vector(200, 500), Vector.Zero, -0.5 * Math.PI);

    static readonly Vector defaultTarget =
        new Vector(600, 200);

    public static IEnumerable<Level> CreateLevels()
    {
        yield return new Level("Zero",
            defaultRocket,
            defaultTarget,
            (size, location) => Vector.Zero,
            standardPhysics);

        yield return new Level("Heavy",
            defaultRocket,
            defaultTarget,
            (size, location) => new Vector(0, 0.9),
            standardPhysics);

        yield return new Level("Up",
            defaultRocket,
            new Vector(700, 500),
            (size, location) =>
            {
                var d = size.Y - location.Y;
                var force = 300 / (d + 300.0);
                return new Vector(0, -force);
            },
            standardPhysics);

        yield return new Level("WhiteHole",
            defaultRocket,
            defaultTarget,
            (size, location) =>
                GetRadialForce(location, defaultTarget, 140, false),
            standardPhysics);

        yield return new Level("BlackHole",
            defaultRocket,
            defaultTarget,
            (size, location) =>
            {
                var anomaly = (defaultRocket.Location + defaultTarget) * 0.5;
                return GetRadialForce(location, anomaly, 300, true);
            },
            standardPhysics);

        yield return new Level("BlackAndWhite",
            defaultRocket,
            defaultTarget,
            (size, location) =>
            {
                var anomaly = (defaultRocket.Location + defaultTarget) * 0.5;

                var white = GetRadialForce(location, defaultTarget, 140, false);
                var black = GetRadialForce(location, anomaly, 300, true);

                return (white + black) * 0.5;
            },
            standardPhysics);
    }

    private static Vector GetRadialForce(
        Vector location,
        Vector center,
        double k,
        bool attract)
    {
        var direction = attract
            ? (center - location)
            : (location - center);

        var d = direction.Length;

        if (d == 0) return Vector.Zero;

        var force = k * d / (d * d + 1);

        return direction.Normalize() * force;
    }
}