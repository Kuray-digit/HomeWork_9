using System;
namespace Program
{

    interface ICipher
    {
        string encode(string text);
        string decode(string text);
    }

    class ACipher : ICipher
    {
        private string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        public string encode(string text)
        {
            string result = "";

            foreach (char c in text)
            {
                char upper = char.ToUpper(c);
                int index = alphabet.IndexOf(upper);

                if (index != -1)
                {
                    char newChar = alphabet[(index + 1) % alphabet.Length];

                    if (char.IsLower(c))
                        newChar = char.ToLower(newChar);

                    result += newChar;
                }
                else
                {
                    result += c;
                }
            }

            return result;
        }

        public string decode(string text)
        {
            string result = "";

            foreach (char c in text)
            {
                char upper = char.ToUpper(c);
                int index = alphabet.IndexOf(upper);

                if (index != -1)
                {
                    char newChar = alphabet[(index - 1 + alphabet.Length) % alphabet.Length];

                    if (char.IsLower(c))
                        newChar = char.ToLower(newChar);

                    result += newChar;
                }
                else
                {
                    result += c;
                }
            }

            return result;
        }
    }

    class BCipher : ICipher
    {
        private string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        public string encode(string text)
        {
            string result = "";

            foreach (char c in text)
            {
                char upper = char.ToUpper(c);
                int index = alphabet.IndexOf(upper);

                if (index != -1)
                {
                    char newChar = alphabet[alphabet.Length - 1 - index];

                    if (char.IsLower(c))
                        newChar = char.ToLower(newChar);

                    result += newChar;
                }
                else
                {
                    result += c;
                }
            }

            return result;
        }

        public string decode(string text)
        {
            return encode(text);
        }
    }

    class HomeWork9
    {
        static void Main()
        {
            ICipher cipherA = new ACipher();
            ICipher cipherB = new BCipher();

            Console.Write("Введите текст: ");
            string text = Console.ReadLine();

            string encodedA = cipherA.encode(text);
            string decodedA = cipherA.decode(encodedA);

            Console.WriteLine("ACipher");
            Console.WriteLine("Исходный текст: " + text);
            Console.WriteLine("Зашифрованный текст: " + encodedA);
            Console.WriteLine("Расшифрованный текст: " + decodedA);

            string encodedB = cipherB.encode(text);
            string decodedB = cipherB.decode(encodedB);

            Console.WriteLine("BCipher");
            Console.WriteLine("Исходный текст: " + text);
            Console.WriteLine("Зашифрованный текст: " + encodedB);
            Console.WriteLine("Расшифрованный текст: " + decodedB);
        }
    }
}