using System.Drawing;

namespace SpaceInvadersArcade
{
    public abstract class GameObject
    {
        public Vecteur2D Position {  get; set; }
        public int Lives { get; set; }
        public Bitmap Image { get; set; }

        public bool EstVivant => Lives > 0;

        public GameObject(Vecteur2D position, int lives, Bitmap image)
        {
            this.Position = position;
            this.Lives = lives;
            this.Image = image;
        }

        public abstract void Update(double deltaTime);
        public abstract void Draw(Graphics g);
        public bool IsAlive(int lives) 
        {
            if (lives > 0)
            {
                return true;
            } 
            else
            {
                return false;
            }
    }
}
