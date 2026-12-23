using System;
using System.IO;
using System.Linq;
using System.Collections;

namespace DeckOfCards
{
    public enum Suit
    {
        Hearts = 1,
        Diamonds = 2,
        Clubs = 3,
        Spades = 4
    }

    public enum Value
    {
        Two = 2,
        Three = 3,
        Four = 4,
        Five = 5,
        Six = 6,
        Seven = 7,
        Eight = 8,
        Nine = 9,
        Ten = 10,
        Jack = 11,
        Queen = 12,
        King = 13,
        Ace = 1
    }
    public class Card : IComparable<Card>
    {
        public int CompareTo(Card other)
        {
            return new CardComparerBySuit().Compare(this, other);
        }

        public Value Value { get; private set; }
        public Suit Suit { get; private set; }

        public Card(Value value, Suit suits)
        {
            this.Value = value;
            this.Suit = suits;
        }

        public string Name
        {
            get {return $"{Value} of {Suit}"; }
        }

        public override string ToString()
        {
            return Name;
        }
        private static Random random = new Random();

        public void CardPlay()
        {
            Array suits = Enum.GetValues(typeof(Suit));
            Array values = Enum.GetValues(typeof(Value));

            Suit = (Suit)suits.GetValue(random.Next(0, suits.Length));
            Value = (Value)values.GetValue(random.Next(0, values.Length));
        }
    }

    public class Deck : IEnumerable<Card>
    {
        private readonly Card[] cards = new Card[52];
        private static readonly Random random = new Random();
        private int count = 0;

        public Deck()
        {
            int index = 0;
            for (int suit = 1; suit <= 4; suit++)
            {
                for (int value = 1; value <= 13; value ++)
                {
                    cards[index++] = new Card((Value)value, (Suit)suit);
                }
            count = index;
            }
        }

        public IEnumerator<Card> GetEnumerator()
        {
            for (int i = 0; i < count; i++)
                yield return cards[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public void PrintCards()
        {
            for (int i = 0; i < cards.Length; i++)
            {
                Console.WriteLine(cards[i].Name);
            }
        }

        public Deck Shuffle()
        {
            for (int i = count - 1; i > 0; i--)
            {
                int j = random.Next(0, i + 1);   // 0 <= j <= i
                (cards[i], cards[j]) = (cards[j], cards[i]);   // swap
            }
            return this;
        }

        public void WriteCards(string filename)
        {
            using (var writer = new StreamWriter(filename))
            {
                for (int i = 0; i < cards.Length; i++)
                {
                    writer.WriteLine(cards[i].Name);
                }
            }
        }

        // public Deck (string filename)
        // {
        //     using (var reader = new StreamReader(filename))
        //     {
        //         while (!reader.EndOfStream)
        //         {
        //             var nextCard = reader.ReadLine();
        //             var cardParts = nextCard.Split(new char[] { ' ' });
        //             var value = cardParts[0] switch
        //             {
        //                 "Two" => Value.Two,
        //                 "Three" => Value.Three,
        //                 "Four" => Value.Four,
        //                 "Five" => Value.Five,
        //                 "Six" => Value.Six,
        //                 "Seven" => Value.Seven,
        //                 "Eight" => Value.Eight,
        //                 "Nine" => Value.Nine,
        //                 "Ten" => Value.Ten,
        //                 "Jack" => Value.Jack,
        //                 "Queen" => Value.Queen,
        //                 "King" => Value.King,
        //                 "Ace" => Value.Ace,
        //                 _ => throw new InvalidDataException($"Invalid card value: {cardParts[0]}")
        //             };
        //             var suit = cardParts[2] switch
        //             {
        //                 "Hearts" => Suit.Hearts,
        //                 "Diamonds" => Suit.Diamonds,
        //                 "Clubs" => Suit.Clubs,
        //                 "Spades" => Suit.Spades,
        //                 _ => throw new InvalidDataException($"Invalid card suit: {cardParts[2]}")
        //             };
        //             cards.Add(new Card(value, suit));
        //         }
        //     }
        // }
    }

    public class CardComparerBySuit : IComparer<Card>
    {
        public int Compare(Card x, Card y)
        {
            if(x.Suit > y.Suit)
                return 1;
            else if (x.Suit < y.Suit)
                return -1;
            else if (x.Value > y.Value)
                return 1;
            else if (x.Value < y.Value)
                return -1;
            else
                return 0;
        }
    }

    public class Program
    {
        private static readonly Random random = new Random();
        static Card RandomCard()
        {
            return new Card((Value)random.Next(1, 14), (Suit)random.Next(1, 5));
        }

        static void PrintCards(List<Card> cards)
        {
            foreach (Card card in cards)
            {
                Console.WriteLine(card.Name);
            }
        }
        static void Main(string[] args)
        {
            var deck = new Deck()
                .Shuffle()
                .Take(16);

            var grouped =
                from card in deck
                group card by card.Suit into suitGroup
                orderby suitGroup.Key descending
                select suitGroup;

            foreach (var group in grouped)
            {
                Console.WriteLine(@$"Group: {group.Key}
                                    Count: {group.Count()}
                                    Minimum: {group.Min()}
                                    Maximum: {group.Max()}");
            }
        }

    }
}
