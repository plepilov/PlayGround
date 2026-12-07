using System;
using Xunit;

namespace MessageParser.Tests
{
    public class ParserTests
    {
        [Fact]
        public void SimpleParse()
        {
            var expected = "Sample Message".Split(' ');
            var idx = 0;
            foreach (var item in "Sample Message".Split(' '))
            {
                Assert.Equal(expected[idx++], item);
            }
        }
        
        [Fact]
        public static void SpanSplitParse()
        {
            ReadOnlySpan<char> value = "Sample Message";

            var expected = value.ToString().Split(' ');
            var idx = 0;
            foreach (var segment in value.Split(' '))
            {
                Assert.Equal(expected[idx++], value[segment].ToString());
            }
        }

        public static TheoryData<Func<string, string[]>> Parsers => new()
        {
            MessageParser.Parse,
            MessageParser.ParseSpan,
        };

        [Theory]
        [MemberData(nameof(Parsers))]
        public void ReturnsEachWord(Func<string, string[]> parse)
        {
            Assert.Equal(new[] { "one", "two", "three" }, parse("one two three"));
        }

        [Theory]
        [MemberData(nameof(Parsers))]
        public void ShorterMessageHasNoWordsFromEarlierCall(Func<string, string[]> parse)
        {
            parse("one two three four");

            Assert.Equal(new[] { "five", "six" }, parse("five six"));
        }

        [Theory]
        [MemberData(nameof(Parsers))]
        public void HandlesMoreThanTwentyWords(Func<string, string[]> parse)
        {
            var words = new string[50];
            for (var i = 0; i < words.Length; i++)
            {
                words[i] = "w" + i;
            }

            Assert.Equal(words, parse(string.Join(' ', words)));
        }

        [Theory]
        [MemberData(nameof(Parsers))]
        public void CallsDoNotShareResults(Func<string, string[]> parse)
        {
            var first = parse("a b");
            var second = parse("c d");

            Assert.NotSame(first, second);
            Assert.Equal(new[] { "a", "b" }, first);
        }

        [Theory]
        [MemberData(nameof(Parsers))]
        public void MatchesStringSplitOnEdgeCases(Func<string, string[]> parse)
        {
            foreach (var message in new[] { "", "word", "a  b", " lead", "trail " })
            {
                Assert.Equal(message.Split(' '), parse(message));
            }
        }
    }
}