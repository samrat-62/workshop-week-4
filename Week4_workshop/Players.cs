using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week4_workshop
{
    public class Players
    {
        public string playerName;
        public int level;
        public int health;

        // default constructor
        public Players()
        {
            Console.WriteLine("Default constructor has been called");
        }

        // parameterized constructor
        public Players(string playerName, int level, int health)
        {
            this.playerName = playerName;
            this.level = level;
            this.health = health;
        }
    }
}
