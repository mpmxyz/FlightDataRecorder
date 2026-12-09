using FlightDataRecorder.Generators;
using FlightDataRecorder.Tests;

using FrooxEngine;

using ResoniteModLoader;

namespace FlightDataRecorder;

public class FlightDataRecorder : ResoniteMod {
	internal const string VERSION_CONSTANT = "2.0.0";
	public override string Name => "FlightDataRecorder";
	public override string Author => "mpmxyz";
	public override string Version => VERSION_CONSTANT;
	public override string Link => "https://github.com/mpmxyz/FlightDataRecorder/";

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<bool> enabled = new("enabled", "Does the mod do anything?", () => true);

	public override void OnEngineInit() {
        //Harmony harmony = new("mpmxyz.FlightDataRecorder");
        //harmony.PatchAll();
        DevCreateNewForm.AddAction("FlightDataRecorder SDK", "Data Handlers", (slot) => {
            slot.Name = "Data Handlers";
            slot.AttachComponent<DynamicReferenceVariable<Slot>>(beforeAttach: (variable) => {
                variable.VariableName.Value = "ProtoFlux.RecordData.Handlers";
                variable.Reference.Target = slot;
            });

            var handlers = HandlerDefinitions.AllHandlers;
            int i = 0;
            foreach (var handler in handlers) {
                slot.World.RunInUpdates(i, () => {
                    handler.Build(slot);
                });
                i++;
            }

            slot.OpenInspectorForTarget();
        });
        DevCreateNewForm.AddAction("FlightDataRecorder SDK", "Data Handlers Tests", (slot) => {
            slot.Name = "Data Handler Tests";

            var handlers = HandlerDefinitions.AllHandlers;
            var builder = new TestBuilder(handlers);
            builder.ReadNonExisting(slot);
            builder.WriteReadCycle(slot);
            
            slot.OpenInspectorForTarget();
        });
    }

}
