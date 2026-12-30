using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace ReliveThePast;

public class ReliveThePast : Plugin<Config>
{
	public override string Name => "Relive The Past";
	public override string Description => "Respawns players as a Scientist or Class D after a set period of time if they die early in the round.";
	public override string Author { get; } = "OPGman";
	public override Version Version => new( 3, 0, 0 );
	public override Version RequiredApiVersion { get; } = new Version( LabApiProperties.CompiledVersion );

	public static ReliveThePast Instance = null!;
	public EventHandlers Events { get; } = new();

	public override void Enable()
	{
		Instance = this;
		CustomHandlersManager.RegisterEventsHandler( Events );
	}

	public override void Disable()
	{
		Instance = null!;
		CustomHandlersManager.UnregisterEventsHandler( Events );
	}
}
