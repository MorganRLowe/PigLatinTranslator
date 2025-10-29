namespace PigLatinTranslator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnTranslate_Click(object sender, EventArgs e)
        {
            string inputText = textBoxInput.Text;

            //gives error message if user doesn't enter anything 
            if (string.IsNullOrEmpty(inputText))
            {
                MessageBox.Show("Please enter text to translate");
                return;
            }
            
            //splits input by spaces and new lines 
            string[] words = inputText.Split(new[] { ' ', '\n'}, StringSplitOptions.None);
            string translated = " ";

            for (int i = 0; i < words.Length; i++)
            {

                string word = words[i];

                //will not translate words that contain symbols or numbers
                if (string.IsNullOrWhiteSpace(word) || word.Any(c => "@#$%^&*()_+[]{}|;:\"<>/0123456789".Contains(c)))
                {
                    translated += word + " "; 
                    continue;
                }

                string punctuation = GetPunctuation(word);
                string baseWord = word.TrimEnd(punctuation.ToCharArray());

                string pigLatinWord = TranslateWord(baseWord);

                //keeps the case of the original word
                if (baseWord.All(char.IsUpper))
                {
                    pigLatinWord = pigLatinWord.ToUpper();
                }
                else if (char.IsUpper(baseWord[0]))
                {
                    pigLatinWord = char.ToUpper(pigLatinWord[0]) + pigLatinWord.Substring(1).ToLower();
                }
                translated += pigLatinWord + punctuation + " ";
            }
            textBoxOutput.Text = translated.Trim();

        }
        //method to keep punctuation at the end of the translation
        public static string GetPunctuation(string word)
        {
            string result = "";
            foreach (char c in word)
            {
                if (!char.IsLetter(c) && c != '\'' && char.IsPunctuation(c))
                {
                    result += c;
                }
            }
            return result;
        }

        //translation based on whether word is a vowel or consonant
        public static string TranslateWord(string word)
        {
            int firstVowelIndex = FindFirstVowelIndex(word);

            if (firstVowelIndex == -1)
            {
                return word;
            }
            if (firstVowelIndex == 0)
            {
                return word + "way";
            }
            else
            {
                return word.Substring(firstVowelIndex) + word.Substring(0, firstVowelIndex) + "ay";
            }
        }

        //method to find the index of the first vowel to perform translation correctly, uses y rule as well
        public static int FindFirstVowelIndex(string word)
        {
            string vowels = "aeiouAEIOU";
            
                for (int i = 0; i < word.Length; i++)
                {
                    if (vowels.Contains(word[i]))
                    {
                    return i;
                        }
                    else if ((word[i] == 'y' || word[i] == 'Y') && i != 0)
                    {
                    return i;
                }

            }
            return -1;
        }

        //clears input and output text boxes upon button click
        private void BtnClear_Click(object sender, EventArgs e)
        {
            textBoxInput.Clear();
            textBoxOutput.Clear();
        }

        //closes program when user presses escape
        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}