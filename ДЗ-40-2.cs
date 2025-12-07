using System;
using System.Collections.Generic;

public class Card
{
    private string _suit;
    private string _rank;

    public Card(string suit, string rank)
    {
        _suit = suit;
        _rank = rank;
    }

    public void Display()
    {
        ConsoleColor originalColor = Console.ForegroundColor;

        if (_suit == "♥" || _suit == "♦")
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
        }

        Console.Write($"[{_rank}{_suit}] ");
        Console.ForegroundColor = originalColor;
    }

    public override string ToString()
    {
        string suitName;

        if (_suit == "♥")
            suitName = "Черви";
        else if (_suit == "♦")
            suitName = "Бубны";
        else if (_suit == "♣")
            suitName = "Трефы";
        else if (_suit == "♠")
            suitName = "Пики";
        else
            suitName = _suit;

        return $"{_rank} {suitName}";
    }
}

public class Deck
{
    private List<Card> _cards;
    private Random _random;

    public Deck()
    {
        _cards = new List<Card>();
        _random = new Random();
        Initialize();
    }

    private void Initialize()
    {
        string[] suits = { "♥", "♦", "♣", "♠" };
        string[] ranks = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A" };

        foreach (var suit in suits)
        {
            foreach (var rank in ranks)
            {
                _cards.Add(new Card(suit, rank));
            }
        }
    }

    public int Count => _cards.Count;

    public void Shuffle()
    {
        for (int i = _cards.Count - 1; i > 0; i--)
        {
            int randomIndex = _random.Next(i + 1);
            Card temp = _cards[i];
            _cards[i] = _cards[randomIndex];
            _cards[randomIndex] = temp;
        }
    }

    public Card GiveCard()
    {
        if (_cards.Count == 0)
        {
            return null;
        }

        Card card = _cards[0];
        _cards.RemoveAt(0);
        return card;
    }

    public List<Card> GiveCards(int count)
    {
        List<Card> givenCards = new List<Card>();

        for (int i = 0; i < count; i++)
        {
            Card card = GiveCard();
            if (card != null)
            {
                givenCards.Add(card);
            }
        }

        return givenCards;
    }
}

public class Player
{
    private string _name;
    private List<Card> _hand;

    public Player(string name)
    {
        _name = name;
        _hand = new List<Card>();
    }

    public string Name => _name;
    public int HandCount => _hand.Count;

    public void AddCards(List<Card> cards)
    {
        foreach (var card in cards)
        {
            if (card != null)
            {
                _hand.Add(card);
            }
        }
    }

    public void DisplayHand()
    {
        const string NoCardsMessage = "У игрока нет карт.";
        const string CardsTitle = " шт.):";

        Console.WriteLine($"Карты игрока {_name} ({_hand.Count}{CardsTitle}");

        if (_hand.Count == 0)
        {
            Console.WriteLine(NoCardsMessage);
            return;
        }

        for (int i = 0; i < _hand.Count; i++)
        {
            const int StartIndex = 1;
            Console.Write($"{i + StartIndex}. ");
            _hand[i].Display();
            Console.WriteLine($" - {_hand[i]}");
        }
    }
}

public class Dealer
{
    private const string GameStartedMessage = "Игра началась.";
    private const string DeckShuffledMessage = "Колода перемешана.";
    private const string PositiveCardsRequiredMessage = "Количество карт должно быть положительным!";
    private const string NotEnoughCardsMessage = "Недостаточно карт в колоде! Запрошено: {0}, доступно: {1}";
    private const string CardsDealtMessage = "Крупье раздал {0} карт игроку {1}";
    private const string CardsInDeckMessage = "Карт в колоде: {0}";
    private const string CardsInHandMessage = "Карт у игрока: {0}";

    private Deck _deck;
    private Player _player;

    public Dealer(Player player)
    {
        _deck = new Deck();
        _player = player;
    }

    public void StartGame()
    {
        Console.WriteLine(GameStartedMessage);
        _deck.Shuffle();
        Console.WriteLine(DeckShuffledMessage);
    }

    public void DealCards(int cardCount)
    {
        if (cardCount <= 0)
        {
            Console.WriteLine(PositiveCardsRequiredMessage);
            return;
        }

        if (cardCount > _deck.Count)
        {
            Console.WriteLine(string.Format(NotEnoughCardsMessage, cardCount, _deck.Count));
            return;
        }

        List<Card> cards = _deck.GiveCards(cardCount);
        _player.AddCards(cards);
        Console.WriteLine(string.Format(CardsDealtMessage, cardCount, _player.Name));
    }

    public void DisplayTableInfo()
    {
        Console.WriteLine(string.Format(CardsInDeckMessage, _deck.Count));
        Console.WriteLine(string.Format(CardsInHandMessage, _player.HandCount));
    }

    public void DisplayPlayerHand()
    {
        _player.DisplayHand();
    }
}

class Program
{
    private const string GameTitle = "=== КАРТОЧНАЯ ИГРА ===";
    private const string EnterNameMessage = "Введите имя игрока: ";
    private const string DefaultName = "Игрок";
    private const string MainMenuTitle = "\n=== ГЛАВНОЕ МЕНЮ ===";
    private const string MenuOption1 = "1. Получить карты от крупье";
    private const string MenuOption2 = "2. Показать карты в руке";
    private const string MenuOption3 = "3. Показать информацию о столе";
    private const string MenuOption0 = "0. Выход";
    private const string SelectActionMessage = "\nВыберите действие: ";
    private const string InvalidChoiceMessage = "Неверный выбор! Попробуйте снова.";
    private const string FarewellMessage = "Спасибо за игру! До свидания!";
    private const string DealCardsMessage = "\nСколько карт вы хотите получить? ";
    private const string InputError = "Ошибка: введите корректное число!";

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        RunGame();
    }

    private static void RunGame()
    {
        Console.WriteLine(GameTitle);

        Console.Write(EnterNameMessage);
        string playerName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(playerName))
        {
            playerName = DefaultName;
        }

        Player player = new Player(playerName);
        Dealer dealer = new Dealer(player);

        dealer.StartGame();

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine(MainMenuTitle);
            Console.WriteLine(MenuOption1);
            Console.WriteLine(MenuOption2);
            Console.WriteLine(MenuOption3);
            Console.WriteLine(MenuOption0);

            Console.Write(SelectActionMessage);
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    DealCardsMenu(dealer);
                    break;

                case "2":
                    dealer.DisplayPlayerHand();
                    break;

                case "3":
                    dealer.DisplayTableInfo();
                    break;

                case "0":
                    isRunning = false;
                    Console.WriteLine(FarewellMessage);
                    break;

                default:
                    Console.WriteLine(InvalidChoiceMessage);
                    break;
            }
        }
    }

    private static void DealCardsMenu(Dealer dealer)
    {
        Console.Write(DealCardsMessage);

        if (int.TryParse(Console.ReadLine(), out int cardCount))
        {
            dealer.DealCards(cardCount);
        }
        else
        {
            Console.WriteLine(InputError);
        }
    }
}