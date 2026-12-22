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
    public class Card
    {

        // public Suit suit;
        // public Value value;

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
        private static Random random = new Random();

        public void CardPlay()
        {
            Array suits = Enum.GetValues(typeof(Suit));
            Array values = Enum.GetValues(typeof(Value));

            Suit = (Suit)suits.GetValue(random.Next(0, suits.Length));
            Value = (Value)values.GetValue(random.Next(0, values.Length));
        }
    }

    public class Deck
    {
        private readonly Card[] cards = new Card[52];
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
            }
        }

        public void PrintCards()
        {
            for (int i = 0; i < cards.Length; i++)
            {
                Console.WriteLine(cards[i].Name);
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
            List<Card> cards = new List<Card>();

            Console.WriteLine("Enter the number of cards to draw: ");
            if(!int.TryParse(Console.ReadLine(), out int numCards)) return;
            
            for (int i = 0; i < numCards; i++)
            {
                cards.Add(RandomCard());
            }
            PrintCards(cards);

            cards.Sort(new CardComparerBySuit());

            Console.WriteLine("\nSorted Cards:");
            PrintCards(cards);
        }
    }
}
