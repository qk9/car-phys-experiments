using Godot;
using Godot.Collections;
using System;
namespace Experiments.Car;

public class WheelConfig
{
    [ExportGroup("Wheel Type")]
    [Export(PropertyHint.None)] public bool is_steering = false; // whether or not the wheel responds to steering input.
	[Export(PropertyHint.None)] public bool is_rear = false; // whether to reverse the steering direction for this wheel.
    [Export(PropertyHint.None)] public bool is_powered = false; // whether or not the wheel is powered by an engine.

	[ExportGroup("Suspension")]
	[Export(PropertyHint.None, "suffix:m")]public readonly float travel_length = 0.3f; // the maximum distance the wheel can travel up and down.
	[Export(PropertyHint.None, "suffix:Hz")]public readonly float ride_frequency = 1.5f; // the stiffness of the spring in the suspension; higher = stiffer.
	[Export(PropertyHint.Range, "0.05,1,0.05")]public readonly float spring_damping = 0.5f; // suspension spring damping coefficient; higher = more damping.

	// traction params
	[Export]public readonly float static_friction_coeff; // self-explanatory
	[Export]public readonly float kinetic_friction_coeff; // self-explanatory
	[Export]public readonly float friction_transfer_time; // how long it takes to transition from static to dynamic friction when the wheel enters slip.
	[Export]public readonly Curve friction_transfer_curve; // defines how friction transitions from static to kinetic over time. x=0 is the start of the transition, x=1 is the end.
	[Export]public readonly Curve slip_angle_friction_curve; // max. friction multiplier based on slip angle. x=0 is no slip,x=1 is a 180 degree slip angle.
	[Export]public readonly float rolling_resistance_coeff; // self-explanatory

	// location params
	[Export]public readonly int axle_index; // index of this wheel's axle.
	[Export]public readonly Vector3 local_position; // position of the wheel relative to the car.
}
