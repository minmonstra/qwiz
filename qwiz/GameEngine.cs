using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qwiz
{
    public class GameEngine
    {
        private List<GameObject> gameObjects;
        public GameEngine()
        {
            gameObjects = new List<GameObject>();
        }
        public void AddGameObject(GameObject gameObject)
        {
            gameObjects.Add(gameObject);
        }
        public void RemoveGameObject(GameObject gameObject)
        {
            gameObjects.Remove(gameObject);
        }
        public void Update()
        {
            foreach (var gameObject in gameObjects)
            {
                // Логика обновления состояния объектов игры
            }
        }
    }
}
