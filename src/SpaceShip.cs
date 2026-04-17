namespace SpaceInvadersArcade
{
    public class SpaceShip : GameObject
    {
        private double speedPixelPerSecond;
        public Vecteur2D position { get; set; };
        public int lives { get; set; };
        public Bitmap image { get; set; };

        public SpaceShip(Vecteur2D position, int lives, Bitmap image)
        {
            this.position = position;
            this.lives = lives;
            this.image = image;
        }
    }
}