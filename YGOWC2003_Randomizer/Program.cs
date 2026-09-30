using System.Collections.Generic;
using System.IO;

try
{
    int deckScore = 0;
    int minScore = 0;
    int prevListNum = 0;
    string path = Directory.GetCurrentDirectory() + @"\Output";

    //Find text file for keeping track of how many iterations of a deck have been generated.  Make one if it doesn't exist.
    if (File.Exists(path + @"\ListTotal.txt"))
    {
        foreach (string line in File.ReadLines(path + @"\ListTotal.txt"))
        {
            if (int.TryParse(line, out int number))
            {
                prevListNum = number;
            }
        }
    }
    else
    {
        File.WriteAllText(path + @"\ListTotal.txt", prevListNum.ToString());
    }

    int deckNum = prevListNum;

    //Input for minimum deck score
    try
    {
        Console.WriteLine("Set the minimum Deck Score:");
        minScore = Convert.ToInt32(Console.ReadLine());
    }
    catch
    {
        Console.WriteLine("Invalid input. Minimum Deck Score set to 0.");
        minScore = 0;
    }

    //Keep refreshing the deck until it meets the minimum score requirement.  Will generate at least one list if score is set to 0.
    while (deckScore < minScore || deckNum <= prevListNum)
    {
        deckNum++;
        deckScore = DeckGenerator(deckNum);
        Console.WriteLine("Decklist #" + deckNum + " generated!");

        if (deckScore >= minScore)
        {
            File.WriteAllText(path + @"\ListTotal.txt", deckNum.ToString());
        }
    }
}
catch (Exception e)
{
    Console.WriteLine(e);
}

static int DeckGenerator(int deckNum)
{
    try
    {
        var rng = new Random();
        int mainCardPullMax = 60;
        int fusionCardPullMax = 20;
        int deckScore = 0;

        //Cards that cannot be added to a deck (Unused for WC2003, but an option for someone looking to customize the randomizer)
        string[] forbiddenList = { };
        //Cards that can only exist at 1 copy in the deck
        string[] limitedList = { "Witch of the Black Forest", "Cyber Jar", "Jinzo", "Slate Warrior", "Right Leg of the Forbidden One",
            "Left Leg of the Forbidden One", "Right Arm of the Forbidden One", "Left Arm of the Forbidden One", "Exodia the Forbidden One", "Morphing Jar",
            "Delinquent Duo", "Confiscation", "Heavy Storm", "Painful Choice", "The Forceful Sentry", "Snatch Steal", "Pot of Greed", "Change of Heart",
            "Monster Reborn", "Card Destruction", "Upstart Goblin", "Harpie's Feather Duster", "Premature Burial", "Swords of Revealing Light",
            "Dark Hole", "Mage Power", "Limiter Removal", "United We Stand", "Raigeki", "Imperial Order", "Mirror Force", "Ceasefire", "Bell of Destruction",
            "Magic Cylinder", "Call of the Haunted"};
        //Cards that can only exist at 2 copies in the deck
        string[] semiLimitedList = { "Sangan", "Morphing Jar #2", "Graceful Charity", "Nobleman of Crossout", "Backup Soldier" };
        
        //Cards worth 1 point to the "Deck Score"
        string[] onePoint = {"Giant Rat", "Mystic Tomato", "Mother Grizzly", "Shining Fairy", "Flying Kamakiri #1", "UFO Turtle",
            "Harpie's Brother", "La Jinn the Mystical Genie of the Lamp", "Dunames Dark Witch", "Summoned Skull", "Hysteric Fairy",
            "Axe of Despair", "Card Destruction", "Magic Cylinder", "Nobleman of Crossout", "Mystical Space Typhoon", "Sangan",
            "Mechanicalchaser", "Jirai Gumo", "Bazoo the Soul Eater", "Cyber Harpie", "Gearfried the Iron Knight", "Widespread Ruin",
            "Trap Hole", "Rush Recklessly", "Goblin Attack Force", "Negate Attack", "Horn of the Unicorn", "Dimensional Warrior",
            "Windstorm of Etaqua", "Malevolent Nuzzler", "Waboku", "Mask of the Accursed", "4-Starred Ladybug of Doom", "Giant Red Seasnake",
            "Cyber-Tech Alligator", "Shadow Spell", "7 Colored Fish", "Metalmorph", "Stim-Pack", "Black Pendant", "Soul of Purity and Light",
            "Kycoo the Ghost Destroyer", "Spellbinding Circle", "Penguin Soldier", "Messenger of Peace", "Man-Eater Bug", "Dark Elf", "Gravity Bind"};
        //Cards worth 2 points to the "Deck Score"
        string[] twoPoint = { "Gemini Elf", "Vorse Raider", "Zombyra the Dark", "Morphing Jar", "Cyber Jar", "Jinzo", "Confiscation", "The Forceful Sentry",
            "Mage Power", "Dark Hole", "Call of the Haunted", "Megamorph", "Torrential Tribute", "Magician of Faith", "Nightmare's Steelcage", "Painful Choice",
            "Slate Warrior", "Cold Wave", "The Fiend Megacyber" };
        //Cards worth 3 points to the "Deck Score"
        string[] threePoint = { "Witch of the Black Forest", "Delinquent Duo", "Heavy Storm", "Swords of Revealing Light", "United We Stand", "Snatch Steal", "Change of Heart", 
            "Bell of Destruction", "Cyber-Stein", "Solemn Judgment", "Crush Card", "Harpie's Feather Duster", "Pot of Greed", "Mirror Force", "Graceful Charity", "Monster Reborn",
            "Premature Burial", "Raigeki", "Imperial Order" };

        //Generate a pool of 60 random cards for the Main Deck.
        string[] mainDeckCards = File.ReadLines(@"MainDeckList.txt").ToArray();
        string[] mainDeckRaw = new string[mainCardPullMax];
        fillDeck(rng, 60, deckScore, mainDeckCards, mainDeckRaw, forbiddenList, limitedList, semiLimitedList, onePoint, twoPoint, threePoint);

        //Generate a pool of 20 random cards for the Fusion Deck.
        string[] fusionDeckCards = File.ReadLines(@"FusionDeckList.txt").ToArray();
        string[] fusionDeckRaw = new string[fusionCardPullMax];
        fillDeck(rng, 60, deckScore, fusionDeckCards, fusionDeckRaw, forbiddenList, limitedList, semiLimitedList, onePoint, twoPoint, threePoint);

        //Add bonuses to deck score, based on specific criteria being met.
        deckScore += DeckScoreBonus(mainDeckRaw, fusionDeckRaw);

        //Sort cards for better readability when transcribed to text file.
        Queue<string> MainDeck = new Queue<string>();
        Queue<string> FusionDeck = new Queue<string>();

        var q = from x in mainDeckRaw
                group x by x into g
                let count = g.Count()
                orderby count descending
                select new { Value = g.Key, Count = count };
        foreach (var x in q)
        {
            MainDeck.Enqueue(x.Value + " | x" + x.Count);
        }

        var y = from x in fusionDeckRaw
                group x by x into g
                let count = g.Count()
                orderby count descending
                select new { Value = g.Key, Count = count };
        foreach (var x in y)
        {
            FusionDeck.Enqueue(x.Value + " | x" + x.Count);
        }

        Queue<string> sortedMainDeck = new Queue<string>(MainDeck.OrderBy(x => x));
        Queue<string> sortedFusionDeck = new Queue<string>(FusionDeck.OrderBy(x => x));

        //Write decklist to text file
        string deckFile = "Deck Score: " + deckScore + Environment.NewLine + "(Main Deck)" + Environment.NewLine;
        foreach (var card in sortedMainDeck)
        {
            deckFile += card + Environment.NewLine;
        }

        deckFile += Environment.NewLine + "(Fusion Deck)" + Environment.NewLine;

        foreach (var card in sortedFusionDeck)
        {
            deckFile += card + Environment.NewLine;
        }

        string path = Directory.GetCurrentDirectory() + @"\Output";
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        if (File.Exists(path + @"\DeckList.txt"))
        {
            File.Delete(path + @"\DeckList.txt");
        }

        File.WriteAllText(path + @"\DeckList.txt", deckFile);
        
        return deckScore;
    }
    catch (Exception)
    {
        return -1;
    }
}

static void fillDeck(Random rng, int cardPullMax, int deckScore, string[] cardPool, string[] deck, string[] forbiddenList, string[] limitedList, string[] semiLimitedList, string[] onePoint, string[] twoPoint, string[] threePoint)
{
    int cardCount = 0;

    while (cardCount < cardPullMax)
    {
        int randomCard = rng.Next(cardPool.Length);
        deck[cardCount] = cardPool[randomCard];
        int cardCopies = 0;
        for (int i = 0; i < cardPullMax; i++)
        {
            if (deck[cardCount] == deck[i])
            {
                cardCopies++;
            }
        }

        int legalCount = 3;
        foreach (var entry in forbiddenList)
        {
            if (deck[cardCount] == entry)
            {
                legalCount = 0;
            }
        }
        foreach (var entry in limitedList)
        {
            if (deck[cardCount] == entry)
            {
                legalCount = 1;
            }
        }
        foreach (var entry in semiLimitedList)
        {
            if (deck[cardCount] == entry)
            {
                legalCount = 2;
            }
        }
        if (cardCopies <= legalCount)
        {
            cardCount++;
        }
    }

    for (int i = 0; i < deck.Length; i++)
    {
        for (int j = 0; j < onePoint.Length; j++)
        {
            if (deck[i] == onePoint[j])
            {
                deckScore += 1;
            }
        }

        for (int j = 0; j < twoPoint.Length; j++)
        {
            if (deck[i] == twoPoint[j])
            {
                deckScore += 2;
            }
        }

        for (int j = 0; j < threePoint.Length; j++)
        {
            if (deck[i] == threePoint[j])
            {
                deckScore += 3;
            }
        }
    }
}

static int DeckScoreBonus(string[] mainDeck, string[] fusionDeck)
{
    int bonusScore = 0;
    int checkedCardCount = 0;

    //Sonic Bird/Senju of the Thousand Hands + Ritual Bonus
    for (int i = 0; i < mainDeck.Length; i++)
    {
        if (mainDeck[i] == "Sonic Bird" ||  mainDeck[i] == "Senju of the Thousand Hand")
        {
            checkedCardCount++;
        }
    }
    //High Tier Rituals (Relinquished)
    if ((mainDeck.Contains("Relinquished") && mainDeck.Contains("Black Illusion Ritual")))
    {
        bonusScore += (2*checkedCardCount) + 3;
    }
    //Mid-Tier Rituals (2000 ATK and above)
    if ((mainDeck.Contains("Black Luster Soldier") && mainDeck.Contains("Black Luster Ritual")) || (mainDeck.Contains("Magician of Black Chaos") && mainDeck.Contains("Dark Magic Ritual")) 
        || (mainDeck.Contains("Super War-Lion") && mainDeck.Contains("War-Lion Ritual")) || (mainDeck.Contains("Javelin Beetle") && mainDeck.Contains("Javelin Beetle Pact")) 
        || (mainDeck.Contains("Garma Sword") && mainDeck.Contains("Garma Sword Oath")) || (mainDeck.Contains("Fiend's Mirror") && mainDeck.Contains("Beastly Mirror Ritual"))
        || (mainDeck.Contains("Chakra") && mainDeck.Contains("Ressurection of Chakra")) || (mainDeck.Contains("Crab Turtle") && mainDeck.Contains("Turtle Oath")) 
        || (mainDeck.Contains("The Masked Beast") && mainDeck.Contains("Curse of the Masked Beast")) || (mainDeck.Contains("Skull Guardian") && mainDeck.Contains("Novox's Prayer")) 
        || (mainDeck.Contains("Hungry Burger") && mainDeck.Contains("Hamburger Recipe")) || (mainDeck.Contains("Zera The Mant") && mainDeck.Contains("Zera Ritual")))
    {
        bonusScore += (2*checkedCardCount) + 2;
    }
    //Low-Tier Rituals (Under 2000 ATK)
    if ((mainDeck.Contains("Dokurorider") && mainDeck.Contains("Revival of Dokurorider")) || (mainDeck.Contains("Performance of Sword") && mainDeck.Contains("Commencement Dance")))
    {
        bonusScore += (2*checkedCardCount) + 1;
    }
    checkedCardCount = 0;

    //Nimble Momonga Bonus
    for (int i = 0; i < mainDeck.Length; i++)
    {
        if (mainDeck[i] == "Nimble Momonga")
        {
            checkedCardCount++;
        }
    }
    if (checkedCardCount > 1)
    {
        bonusScore += (1*checkedCardCount);
    }
    checkedCardCount = 0;

    //Giant Germ Bonus
    for (int i = 0; i < mainDeck.Length; i++)
    {
        if (mainDeck[i] == "Giant Germ")
        {
            checkedCardCount++;
        }
    }
    if (checkedCardCount > 1)
    {
        bonusScore += (1*checkedCardCount);
    }
    checkedCardCount = 0;

    //Bubonic Vermin Bonus
    for (int i = 0; i < mainDeck.Length; i++)
    {
        if (mainDeck[i] == "Bubonic Vermin")
        {
            checkedCardCount++;
        }
    }
    if (checkedCardCount > 1)
    {
        bonusScore += (1*checkedCardCount);
    }
    checkedCardCount = 0;

    //Dark Magic Curtain + Dark Magician
    /*Because we only need 1 Dark Magician in deck for this card to work, bonus points
     are scaled to Dark Magic Curtain which we would want more consistently in hand*/
    for (int i = 0; i < mainDeck.Length; i++)
    {
        if (mainDeck[i] == "Dark Magic Curtain")
        {
            checkedCardCount++;
        }
    }
    if (checkedCardCount > 0)
    {
        if (mainDeck.Contains("Dark Magician"))
        {
            bonusScore += (2*checkedCardCount);
        }
        checkedCardCount = 0;
    }

    //Thunder Dragon
    for (int i = 0; i < mainDeck.Length; i++)
    {
        if (mainDeck[i] == "Thunder Dragon")
        {
            checkedCardCount++;
        }
    }
    if (checkedCardCount > 2)
    {
        //Check for Twin-Headed Thunder Dragon combo
        if (fusionDeck.Contains("Twin-Headed Thunder Dragon"))
        {
            if (mainDeck.Contains("Polymerization") || mainDeck.Contains("Fusion Gate"))
            {
                bonusScore += 3;
            }
        }
        else
        {
            bonusScore += 2;
        }
    }
    checkedCardCount = 0;

    //Kuriboh + Multiply
    /*This *could* be done as a single if statement for both cards to give a static bonus score,
    but since Kuriboh has more utility in deck than Multiply, we want the value scaled to only it.*/
    for (int i = 0; i < mainDeck.Length; i++)
    {
        if (mainDeck[i] == "Kuriboh")
        {
            checkedCardCount++;
        }
    }
    if (checkedCardCount > 0)
    {
        if (mainDeck.Contains("Multiply"))
        {
            bonusScore += (1*checkedCardCount);
        }
    }

    return bonusScore;
}