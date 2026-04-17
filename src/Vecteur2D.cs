using System;

namespace SpaceInvadersArcade
{
    public class Vecteur2D
    {
        // Variables
        public double x;
        public double y;

        // Constructeur paramétrique
        public Vecteur2D(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        // Propriété
        public double Norme
        {
            get { return Math.Sqrt((x * x) + (y * y)); }
        }

        public Vecteur2D sumVector(Vecteur2D vector2) { return new Vecteur2D(this.x + vector2.x, this.y + vector2.y); }

        public Vecteur2D subtractVector(Vecteur2D vector2) { return new Vecteur2D(this.x - vector2.x, this.y - vector2.y); }

        public Vecteur2D decrementVector() { return new Vecteur2D(this.x - 1, this.y - 1); }

        public Vecteur2D multiplyVector(double scale) { return new Vecteur2D(scale * this.x, scale * this.y); }

        public Vecteur2D divideVector(double scale)
        {
            if (scale == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            return new Vecteur2D(this.x / scale, this.y / scale);
        }
    }
}