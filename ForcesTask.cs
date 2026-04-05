using System;

namespace func_rocket;

public class ForcesTask
{
	public static RocketForce GetThrustForce(double forceValue) 
		=> r => new Vector(forceValue * Math.Cos(r.Direction), forceValue * Math.Sin(r.Direction));

	public static RocketForce ConvertGravityToForce(Gravity gravity, Vector spaceSize)
		=> r => gravity(spaceSize, r.Location);

	public static RocketForce Sum(params RocketForce[] forces)
		=> r => 
		{
			var result = new Vector(0, 0);
			foreach (var rocketForce in forces)
				result += rocketForce(r);
			return result;
		};
}