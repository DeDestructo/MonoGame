using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace SpaceShooter
{
    internal class MenuItem
    {
        Texture2D texture;
        Vector2 position;
        int currentState;

        public MenuItem(Texture2D texture, Vector2 position, int currentState)
        {
            this.texture = texture;
            this.position = position;
            this.currentState = currentState;
        }

        public Texture2D Texture { get { return texture; } }
        public Vector2 Position { get { return position; } set { position = value; } }
        public int State { get { return currentState; } }
    }
}
