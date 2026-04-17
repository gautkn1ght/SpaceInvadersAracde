namespace SpaceInvadersArcade
{
    public abstract class SpaceShip : GameObject
    {
        private double speedPixelPerSecond;

        public SpaceShip(Vecteur2D position, int lives, Bitmap image, double speedPixelPerSecond) : base(position, lives, image)
        {
            this.speedPixelPerSecond = speedPixelPerSecond;
        }
    }
}