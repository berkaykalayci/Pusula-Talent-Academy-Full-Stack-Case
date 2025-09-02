using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public class VowelSubsequenceResult
{
    public string Word { get; set; } = "";
    public string Sequence { get; set; } = "";
    public int Length { get; set; }
}

public static class LongestVowelSubsequenceSolver
{
    private const string Vowels = "aeiouAEIOU";
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        if (IsEmptyOrNull(words))
        {
            return SerializeEmptyResult();
        }

        var results = ProcessWords(words);
        return JsonSerializer.Serialize(results, JsonOptions);
    }

    private static bool IsEmptyOrNull(List<string> words)
    {
        return words == null || words.Count == 0;
    }

    private static string SerializeEmptyResult()
    {
        return JsonSerializer.Serialize(new List<VowelSubsequenceResult>(), JsonOptions);
    }

    private static List<VowelSubsequenceResult> ProcessWords(List<string> words)
    {
        return words.Select(FindLongestVowelSubsequence).ToList();
    }

    private static VowelSubsequenceResult FindLongestVowelSubsequence(string word)
    {
        if (string.IsNullOrEmpty(word))
        {
            return CreateEmptyResult(word);
        }

        var longestSequence = ExtractLongestVowelSequence(word);
        return CreateResult(word, longestSequence);
    }

    private static VowelSubsequenceResult CreateEmptyResult(string word)
    {
        return new VowelSubsequenceResult
        {
            Word = word ?? "",
            Sequence = "",
            Length = 0
        };
    }

    private static string ExtractLongestVowelSequence(string word)
    {
        string longestSequence = "";
        string currentSequence = "";

        foreach (char character in word)
        {
            if (IsVowel(character))
            {
                currentSequence += character;
            }
            else
            {
                longestSequence = UpdateLongestSequence(currentSequence, longestSequence);
                currentSequence = "";
            }
        }

        return UpdateLongestSequence(currentSequence, longestSequence);
    }

    private static bool IsVowel(char character)
    {
        return Vowels.Contains(character);
    }

    private static string UpdateLongestSequence(string currentSequence, string longestSequence)
    {
        return currentSequence.Length > longestSequence.Length ? currentSequence : longestSequence;
    }

    private static VowelSubsequenceResult CreateResult(string word, string sequence)
    {
        return new VowelSubsequenceResult
        {
            Word = word,
            Sequence = sequence,
            Length = sequence.Length
        };
    }
}
