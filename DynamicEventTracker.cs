using System.ComponentModel.Composition;
using Blish_HUD.Modules;

namespace DynamicEventTracker
{
    [Export(typeof(Module))]
    public class DynamicEventTrackerModule : Module
    {
        [ImportingConstructor]
        public DynamicEventTrackerModule([Import("ModuleParameters")] ModuleParameters parameters)
            : base(parameters) { }
    }
}