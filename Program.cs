using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.ObjectModel;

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
        // private static Random random = new Random();

        // public void CardPlay()
        // {
        //     Array suits = Enum.GetValues(typeof(Suit));
        //     Array values = Enum.GetValues(typeof(Value));

        //     Suit = (Suit)suits.GetValue(random.Next(0, suits.Length));
        //     Value = (Value)values.GetValue(random.Next(0, values.Length));
        // }
    }

    class Deck : ObservableCollection<Card> 
    {
        private static Random random = new Random();

        public Deck()
        {
            Reset();
        }

        public Deck(string filename)
        {
            using (var reader = new StreamReader(filename))
            {
                while (!reader.EndOfStream)
                {
                    var nextCard = reader.ReadLine();
                    var cardParts = nextCard.Split(new char[] { ' ' });
                    var value = cardParts[0] switch
                    {
                        "Ace" => Value.Ace,
                        "Two" => Value.Two,
                        "Three" => Value.Three,
                        "Four" => Value.Four,
                        "Five" => Value.Five,
                        "Six" => Value.Six,
                        "Seven" => Value.Seven,
                        "Eight" => Value.Eight,
                        "Nine" => Value.Nine,
                        "Ten" => Value.Ten,
                        "Jack" => Value.Jack,
                        "Queen" => Value.Queen,
                        "King" => Value.King,
                        _ => throw new InvalidDataException($"Unrecognized card value: {cardParts[0]}")
                    };
                    var suit = cardParts[2] switch
                    {
                        "Spades" => Suit.Spades,
                        "Clubs" => Suit.Clubs,
                        "Hearts" => Suit.Hearts,
                        "Diamonds" => Suit.Diamonds,
                        _ => throw new InvalidDataException($"Unrecognized card suit: {cardParts[2]}"),
                    };
                    Add(new Card(value, suit));
                }
            }
        }

        public void WriteCards(string filename)
        {
            using (var writer = new StreamWriter(filename))
            {
                for (int i = 0; i < Count; i++)
                {
                    writer.WriteLine(this[i].Name);
                }
            }
        }


        public Card Deal(int index)
        {
            Card cardToDeal = base[index];
            RemoveAt(index);
            return cardToDeal;
        }

        public void Reset()
        {
            Clear();
            for (int suit = 1; suit <= 4; suit++)
                for (int value = 1; value <= 13; value++)
                    Add(new Card((Value)value, (Suit)suit));
        }

        public Deck Shuffle()
        {
            List<Card> copy = new List<Card>(this);
            Clear();
            while (copy.Count > 0)
            {
                int index = random.Next(copy.Count);
                Card card = copy[index];
                copy.RemoveAt(index);
                Add(card);
            }

            return this;
        }

        public void Sort()
        {
            List<Card> sortedCards = new List<Card>(this);
            sortedCards.Sort(new CardComparerBySuit());
            Clear();
            foreach (Card card in sortedCards)
            {
                Add(card);
            }
        }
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
            var filename = "deckofcards.txt";
            Deck deck = new Deck();
            deck.Shuffle();
            for (int i = deck.Count - 1; i > 10; i--)
                deck.RemoveAt(i);
            deck.WriteCards(filename);

            Deck cardsToRead = new Deck(filename);
            foreach (var card in cardsToRead)
                Console.WriteLine(card.Name);
        }
    }
}
