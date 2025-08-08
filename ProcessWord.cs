
namespace SentenceParserDistinctChars
{
    public class ProcessWord
    {
        public string ProcessWordForDistinctCharacters(string word)
        {
            if (word.Length <= 2)
                return word;

            char first = word[0];
            char last = word[word.Length - 1];

            string middleOfWord = word.Substring(1, word.Length - 2);
            string seen = "";
            int uniqueCount = 0;

            for (int i = 0; i < middleOfWord.Length; i++)
            {
                char currenctChar = char.ToLower(middleOfWord[i]);

                bool alreadySeen = false;

                for (int j = 0; j < seen.Length; j++)
                {
                    if (seen[j] == currenctChar)
                    {
                        alreadySeen = true;
                        break;
                    }
                }

                if (!alreadySeen)
                {
                    seen += currenctChar;
                    uniqueCount++;
                }
            }

            return first.ToString() + uniqueCount + last.ToString();
        }
    }
}