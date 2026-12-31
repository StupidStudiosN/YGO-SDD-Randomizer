# *Yugioh: Stairway to the Destined Duel* Deck Randomizer
This repository contains a simple C# command line program designed to take in two text files ("MainDeckList.txt" and "FusionList.txt"), and generates an output text file containing a random selection of 60 Main Deck cards and 20 Fusion Deck cards.

## Deck Limitations
Though unlikely, the program will prevent a list from generating with more than 3 copies of the same card, as per the standard limitation of deck construction.  In addition, the limited list from SDD is baked-in to the program, and will further restrict cards from being included if they are semi-limited, limited, or forbidden (unused by default).

## Deck Score
The "Deck Score" system is used as a basic way of automatically generating a card list with a desired quantity and quality of cards.  When generating a decklist, you will be prompted to input an integer value, and the randomizer will continue to generate decklists until one with at least the inputted value is created.  The points are determined by the "onePoint", "twoPoint", and "threePoint" arrays in the program, which denotes the individual value of a curated selection of cards when added to a list (1, 2, and 3 points respectively).  Alternatively, the generator will check for specific combinations of cards being grouped together, and will increment the point value of the final list, if any of those are present as well.

## Additional Notes
* Running the program for the first time will attempt to generate an "Output" folder on the current directory of the application.  If one already exists, the deck lists will be generated to there.
* When using a Deck Score greater than 0, the decks that do not meet the criteria will not generate text files, but they will still be counted towards the number of decks generated (found in the "ListTotal.txt" output file).

### No Generative AI/LLM was used when making this project.
