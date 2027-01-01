using Blish_HUD;
using Blish_HUD.Controls;
using Blish_HUD.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace DynamicEventTracker
{
    internal class HudPopup : Control
    {
        public event Action<Point> Dropped;
        private bool _dragging;
        private Point _grabOffset;

        public HudPopup()
        {
            Size = new Point(220, 48);
            GameService.Input.Mouse.LeftMouseButtonReleased += OnMouseReleased;
        }

        protected override void OnLeftMouseButtonPressed(MouseEventArgs e)
        {
            base.OnLeftMouseButtonPressed(e);
            _dragging = true;
            _grabOffset = GameService.Input.Mouse.Position - Location;
        }

        private void OnMouseReleased(object sender, MouseEventArgs e)
        {
            if (!_dragging) return; // click not on popup
            _dragging = false;
            Dropped?.Invoke(Location);
        }

        public override void DoUpdate(GameTime gameTime)
        {
            if (_dragging)
                Location = GameService.Input.Mouse.Position - _grabOffset;
        }

        protected override void Paint(SpriteBatch spriteBatch, Rectangle bounds)
        {
            var font = GameService.Content.DefaultFont16;

            spriteBatch.DrawOnCtrl(this, ContentService.Textures.Pixel, bounds, Color.Black * 0.55f);
            spriteBatch.DrawStringOnCtrl(this, "Hello Tyria", font,
                new Rectangle(10, 4, 200, 20), Color.Gold);
            spriteBatch.DrawStringOnCtrl(this, "Drag me around", font,
                new Rectangle(10, 24, 200, 20), Color.White);
        }

        protected override void DisposeControl()
        {
            GameService.Input.Mouse.LeftMouseButtonReleased -= OnMouseReleased;
            base.DisposeControl();
        }
    }
}