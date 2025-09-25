using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2048WindowsFormsApp
{
    public class User
    {
        public string Name;
        public string Description;
        public int Score = 0;        

        public User(string name, string description, int score)
        {
            Name = name;
            Description = description;
            Score = score;
        }

        public void AcceptUserScore(int bestScore)
        {
            Score = bestScore;
        }       
    }
}
