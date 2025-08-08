
namespace SentenceParserDistinctChars
{
    public class ProcessSentence
    {
        public string ProcessSentenceForDistinctCharacters(string sentence)
        {
            if (string.IsNullOrEmpty(sentence))
            {
                return string.Empty;
            }

            string result = string.Empty;
            string currentWord = string.Empty;

            ProcessWord processWord = new ProcessWord();

            for (int i = 0; i < sentence.Length; i++)
            {
                char currentChar = sentence[i];

                if (char.IsLetter(currentChar))
                {
                    currentWord += currentChar;
                }
                else
                {
                    if (currentWord.Length > 0)
                    {
                        result += processWord.ProcessWordForDistinctCharacters(currentWord);
                        currentWord = string.Empty;
                    }

                    //Words are separated by spaces or non-alphabetic characters and these separators should
                    //be maintained in their original form and location in the answer.
                    result += currentChar;
                }
            }

            // Handle last word if input ends with a letter
            if (currentWord.Length > 0)
            {
                result += processWord.ProcessWordForDistinctCharacters(currentWord);
            }

            return result;
        }
    }
}