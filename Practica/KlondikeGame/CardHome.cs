using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlondikeGame
{
    public class CardHome
    {
        public List<Card> homeCard {  get; set; }
        public bool IsFuel { get; set; } = false;
        public bool GetCard(Card card)
        {
            return true;
        }
        public string GameOver()
        {
            return null;
        }
    }
}
