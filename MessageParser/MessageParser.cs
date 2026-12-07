using System;

namespace MessageParser
{
    public class MessageParser
    {
        public static string[] Parse(string message) => message.Split();

        public static string[] ParseSpan(string message)
        {
            var value = message.AsSpan();
            var result = new string[value.Count(' ') + 1];
            var index = 0;
            foreach (var segment in value.Split(' '))
            {
                result[index++] = value[segment].ToString();
            }

            return result;
        }
    }
}
