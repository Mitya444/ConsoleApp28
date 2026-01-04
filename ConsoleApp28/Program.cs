string guessedWord = "собака";
string guessedWordForType = guessedWord;
Console.WriteLine("Hello!, try to guess guessed word!");
Console.WriteLine($"Number of letters in word: {guessedWord.Length}");

int attempts = guessedWord.Length;
while (attempts > 0)
{
    string keepedWord = "";
    int found = 0;

    Console.WriteLine($"Remaining attempts: {attempts}");
    Console.WriteLine("Write your letter: ");
    string guessedLetter = Console.ReadLine();
    char letter = guessedLetter[0];

    for (int i = 0; i < guessedWord.Length; i++)
    {
        if (guessedWord[i] == letter)
        {
            Console.WriteLine($"There is such letter at position: {i + 1}");
            found++;

        }
        else
        {
            keepedWord += guessedWord[i];
        }
    }
    if (found == 0)
    {
        Console.WriteLine("There is no such letter in word");
        attempts--;
    }
    else
    {
        guessedWord = keepedWord;
    }

    if (guessedWord == "")
    {
        Console.WriteLine($"Congratulations, you won! I guessed word: {guessedWordForType}");
        break;
    }
    else
    {
        continue;
    }
}