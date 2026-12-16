using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace SpaceShooter
{
    internal class Menu
    {
        List<MenuItem> menu;
        int selected = 0;

        float currentHeight = 0;
        double lastChange = 0;
        int defaultMenuState;
        int screenWidth;
        int screenHeight;

        public Menu(int defaultMenuState, int screenWidth, int screenHeight)
        {
            menu = new List<MenuItem>();
            this.defaultMenuState = defaultMenuState;

            this.screenWidth = screenWidth;
            this.screenHeight = screenHeight;
        }

        public void AddItem(Texture2D itemTexture, int state)
        {
            float X = (screenWidth - itemTexture.Width) / 2;
            float Y = currentHeight;

            currentHeight += itemTexture.Height + 20;

            MenuItem temp = new MenuItem(itemTexture, new Vector2(X, Y), state);
            menu.Add(temp);
        }

        public void CenterMenu()
        {
            float totalHeight = currentHeight - 20;

            float startY = (screenHeight - totalHeight) / 2;

            foreach (MenuItem item in menu)
            {
                item.Position = new Vector2(item.Position.X, item.Position.Y + startY);
            }
        }

        public int Update(GameTime gameTime)
        {
            KeyboardState keyboardState = Keyboard.GetState();

            if (lastChange + 130 < gameTime.TotalGameTime.TotalMilliseconds)
            {
                if (keyboardState.IsKeyDown(Keys.Down))
                {
                    selected++;

                    if (selected > menu.Count - 1)
                        selected = 0;
                }

                if (keyboardState.IsKeyDown(Keys.Up))
                {
                    selected--;

                    if (selected < 0)
                        selected = menu.Count - 1;
                }

                lastChange = gameTime.TotalGameTime.TotalMilliseconds;
            }

            if (keyboardState.IsKeyDown(Keys.Enter) || keyboardState.IsKeyDown(Keys.Space))
                return menu[selected].State;

            return defaultMenuState;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            for (int i = 0; i < menu.Count; i++)
            {
                if (i == selected)
                    spriteBatch.Draw(menu[i].Texture, menu[i].Position, Color.CadetBlue);
                else
                    spriteBatch.Draw(menu[i].Texture, menu[i].Position, Color.WhiteSmoke);
            }
        }
    }
}
