namespace SpaceInvadersArcade { 
    public class Game
    {
        public SpaceShip playerShip;
        public List<GameObject> GameObjects { get; private set; }

        public Game(SpaceShip player)
        {
            this.playerShip = player;
            this.GameObjects = new List<GameObject>();
        }

        //public void AddGameObject(GameObject gameObject)
        //{
        //    this.GameObjects.Add(gameObject);
        //}

        public void Update(double deltaTime)
        {
            foreach (var gameObject in GameObjects)
            {
                gameObject.Update(deltaTime);
            }
        }

        public void Draw(Graphics g)
        {
            foreach (var gameObject in GameObjects)
            {
                gameObject.Draw(g);
            }
        }
    }
}