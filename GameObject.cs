namespace SpaceInvadersArcade
{
    public class GameObject
    {
        public Vecteur2D Position {  get; set; }
        public int Vies { get; set; }
        public Bitmap Sprire { get; set; }

        public bool EstVivant => Vies > 0;

        public GameObject(Vecteur2D position, int vies, Bitmap sprite)
        {
            this.Position = position;
            this.Vies = vies;
            this.Sprire = sprite;
        }

        public abstract void Update(double deltaTime);
        public abstract void Draw(Graphics g);
    }
}
