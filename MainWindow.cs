/*
Main Window module for the settings module available through the icon on top.
*/
using Blish_HUD;
using Blish_HUD.Content;
using Blish_HUD.Controls;
using Microsoft.Xna.Framework;

namespace DynamicEventTracker
{
  internal class MainWindow : StandardWindow
  {
    public MainWindow() : base(
      AsyncTexture2D.FromAssetId(155985), // GW2 window background
      new Rectangle(40,26,913,691), // window area
      new Rectangle(70,71,839,605)) // content area
    {
      Parent = GameService.Graphics.SpriteScreen;
      Title = "Dynamic Event Tracker";
      Location = new Point(300,300);

      // Buttons
      var tabButton = new StandardButton
      {
        Parent = this,
        Text = "Home",
        Location = new Point(0,0),
        Width = 120
      };

      // Page
      var homePage = new Panel
      {
        Parent = this,
        Location = new Point(0, 40),
        Size = new Point(800, 500)
      };

      new Label
      {
        Parent = homePage,
        Text = "Hello Tyria",
        AutoSizeWidth = true,
        AutoSizeHeight = true
      };

      tabButton.Click += (sender, e) => homePage.Show();
    }
  }
}