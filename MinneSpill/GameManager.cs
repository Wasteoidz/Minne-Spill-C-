using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace MinneSpill
{
    internal class GameManager
    {
        private List<Card> cards = new List<Card>();
        private Card firstSelectedCard;
        private Card secondSelectedCard;
        private bool canClick = true;
        private int matchedPairs = 0;
        private int moves = 0;

        public void GenerateBoard(string deckName)
        {
            cards.Clear();
            for (int pairId = 1; pairId <= 20; pairId++)
            {
                Card card1 = new Card
                {
                    CardId = pairId,
                    IsFlipped = false,
                    FrontImage = LoadCardFrontImage(deckName, pairId),
                    BackImage = LoadCardBackImage()
                };
                Card card2 = new Card
                {
                    CardId = pairId,
                    IsFlipped = false,
                    FrontImage = LoadCardFrontImage(deckName, pairId),
                    BackImage = LoadCardBackImage()
                };
                cards.Add(card1);
                cards.Add(card2);
            }
        }

        private Image LoadCardFrontImage(string deckName, int cardId)
        {
            string imagePath = $"Images/{deckName}/{cardId}.png";
            return Image.FromFile(imagePath);
        }

        private Image LoadCardBackImage()
        {
            Bitmap backImage = new Bitmap(100, 100);
            using (Graphics g = Graphics.FromImage(backImage))
            {
                g.FillRectangle(Brushes.HotPink, 0, 0, 100, 100);
                g.DrawRectangle(Pens.DarkBlue, 0, 0, 99, 99);

                Font font = new Font("Arial", 40, FontStyle.Bold);
                StringFormat format = new StringFormat();
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                g.DrawString("?", font, Brushes.Black, new Rectangle(0, 0, 100, 100), format);
            }
            return backImage;
        }

        public void RandomizeCards()
        {
            Random rng = new Random();
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int randomIndex = rng.Next(i + 1);
                Card temp = cards[i];
                cards[i] = cards[randomIndex];
                cards[randomIndex] = temp;
            }
        }

        public async Task<(bool isMatch, Card card1, Card card2)> CardClicked(Card clickedCard)
        {
            if (!canClick || clickedCard.IsFlipped) return (false, null, null);

            clickedCard.IsFlipped = true;

            if (firstSelectedCard == null)
            {
                firstSelectedCard = clickedCard;
                return (false, null, null);
            }
            else
            {
                moves++;
                secondSelectedCard = clickedCard;
                canClick = false;

                bool isMatch = CheckIfCardsMatch();

                if (isMatch)
                {
                    LockMatchedCards();
                    matchedPairs++;
                    canClick = true;
                    firstSelectedCard = null;
                    secondSelectedCard = null;
                    return (true, null, null);
                }
                else
                {
                    Card mismatchedCard1 = firstSelectedCard;
                    Card mismatchedCard2 = secondSelectedCard;
                    firstSelectedCard = null;
                    secondSelectedCard = null;
                    canClick = true;
                    return (false, mismatchedCard1, mismatchedCard2);
                }
            }
        }

        public bool CheckIfCardsMatch()
        {
            return firstSelectedCard.CardId == secondSelectedCard.CardId;
        }

        public void LockMatchedCards()
        {
            firstSelectedCard.IsFlipped = true;
            secondSelectedCard.IsFlipped = true;
        }

        public List<Card> GetCards() => cards;
        public int GetMoves() => moves;
        public int GetMatchedPairs() => matchedPairs;
        public bool IsGameComplete() => matchedPairs >= 20;
    }
}