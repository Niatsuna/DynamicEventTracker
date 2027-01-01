using System.ComponentModel.Composition;
using Blish_HUD.Modules;
using System.Threading.Tasks;
using Blish_HUD;
using Blish_HUD.Controls;
using Microsoft.Xna.Framework;
using Blish_HUD.Settings;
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
        private HudPopup _popup;
        private SettingEntry<int> _popupX;
        private SettingEntry<int> _popupY;

        protected override Task LoadAsync()
        {
            _iconTexture = ModuleParameters.ContentsManager.GetTexture("icon.png");
            _cornerIcon = new CornerIcon(_iconTexture, "Dynamic Event Tracker")
            {
                Parent = GameService.Graphics.SpriteScreen
            };
            _window = new MainWindow();
            _popup = new HudPopup
            {
                Location = new Point(_popupX.Value, _popupY.Value),
                Parent = GameService.Graphics.SpriteScreen
            };
            _popup.Dropped += position =>
            {
                _popupX.Value = position.X;
                _popupY.Value = position.Y;
            };

            _cornerIcon.Click += (sender, e) => _window.ToggleWindow();

            return Task.CompletedTask;
         }

        protected override void Unload()
        {
            _popup?.Dispose();
            _window?.Dispose();
            _cornerIcon?.Dispose();
            _iconTexture?.Dispose();
        }

        protected override void DefineSettings(SettingCollection settings)
        {
            var hidden = settings.AddSubCollection("internal", false);
            _popupX = hidden.DefineSetting("popupX", 20);
            _popupY = hidden.DefineSetting("popupY", 200);
        }
    }
}