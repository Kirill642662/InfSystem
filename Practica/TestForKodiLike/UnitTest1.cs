using KlondikeGame;


namespace TestForKodiLike
{
    public class UnitTest1
    {
        [Fact]
        public void Card_StoresRankAndSuit()
        {
            var card = new Card(Suit.Hearts, Rank.Seven);

            Assert.Equal(Rank.Seven, card.RankCard);
            Assert.Equal(Suit.Hearts, card.SuitCard);
        }
        [Fact]
        public void CorrectAddNewCard()
        {
            List<Card> cards = new List<Card>()
            {
                new Card(Suit.Clubs, Rank.Ace),
                new Card(Suit.Clubs, Rank.Two),
                new Card(Suit.Clubs, Rank.Three)
            };
            var jbhgg = new Card(Suit.Clubs, Rank.Four);
            Assert.Equal(new CardHome().GetCard(jbhgg), true);



        }
        [Fact]
        public void UnCorrectAddNewCard()
        {
            CardHome card = new CardHome();
            card.homeCard.Add(new Card(Suit.Clubs, Rank.Ace));
            card.homeCard.Add(new Card(Suit.Clubs, Rank.Two));
            var card2 = new Card(Suit.Hearts, Rank.Three);
            bool result = card.GetCard(card2);
            Assert.Equal(result, true);
        }
    }
}