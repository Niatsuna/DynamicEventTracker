using System.ComponentModel.Composition;
using Blish_HUD.Modules;
using System.Threading.Tasks;
using Blish_HUD;
using Blish_HUD.Controls;
using Microsoft.Xna.Framework.Graphics;

namespace DynamicEventTracker
{
    [Export(typeof(Module))]
    public class DynamicEventTrackerModule : Module
    {
        [ImportingConstructor]
        public DynamicEventTrackerModule([Import("ModuleParameters")] ModuleParameters parameters)
            : base(parameters) { }

        private Texture2D _iconTexture;
        private CornerIcon _cornerIcon;
        private MainWindow _window;

        protected override Task LoadAsync()
        {
            _iconTexture = ModuleParameters.ContentsManager.GetTexture("icon.png");
            _cornerIcon = new CornerIcon(_iconTexture, "Dynamic Event Tracker")
            {
                Parent = GameService.Graphics.SpriteScreen
            };
            _window = new MainWindow();

            _cornerIcon.Click += (sender, e) => _window.ToggleWindow();

            return Task.CompletedTask;
         }

        protected override void Unload()
        {
            _window?.Dispose();
            _cornerIcon?.Dispose();
            _iconTexture?.Dispose();
        }
    }
}