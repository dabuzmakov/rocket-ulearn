using System;

namespace func_rocket
{
    public class ControlTask
    {
        public static double GetAngelBetween(Vector v1, Vector v2)
            => Math.Acos((v1.X * v2.X + v1.Y * v2.Y) / (v1.Length * v2.Length));

        public static Turn ControlRocket(Rocket rocket, Vector target)
        {
            var targetVector = rocket.Location - target;
            var directionVector = new Vector(1, 0).Rotate(rocket.Direction);
            var motionVector = (directionVector + rocket.Velocity.Normalize());
            var motionToTargetAngle = GetAngelBetween(motionVector, targetVector);

            if (motionToTargetAngle <= 1e-2) return Turn.None;

            var rotatedClockwise = motionVector.Rotate(motionToTargetAngle / 2);
            var rotatedCounterClockwise = motionVector.Rotate(-motionToTargetAngle / 2);

            var angleIfTurnRight = GetAngelBetween(rotatedClockwise, targetVector);
            var angleIfTurnLeft = GetAngelBetween(rotatedCounterClockwise, targetVector);

            return angleIfTurnRight < angleIfTurnLeft ? Turn.Left : Turn.Right;
        }
    }
}