using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GothicLocalizationChecker
{
    internal class Token
    {
        public string Name { get; set; }
        public bool IsArray { get; set; }
        public int ElementsCount { get; set; }
        public List<string> Values { get; set; } = new List<string>();
    }

    internal class FilesAnalyser
    {
        private string Result;
        private readonly string SourcePath;
        private readonly string LocalizationPath;

        private static readonly Regex CommentsRegex = new Regex(@"//.*|/\*[\s\S]*?\*/", RegexOptions.Compiled);
        private static readonly Regex ConstRegex = new Regex(@"const\s+string\s+(\w+)\s*(?:\[(.*?)\])?\s*=\s*(?:\{([\s\S]*?)\}|""(.*?)""|([^;]+));", RegexOptions.Compiled);

        public FilesAnalyser(string sourcePath, string localizationPath)
        {
            Result = string.Empty;
            SourcePath = sourcePath;
            LocalizationPath = localizationPath;        
        }

        public string CheckFiles()
        {
            bool failToRead = false;
            bool failToParse = false;
            Result = string.Empty;

            string sourceData = string.Empty;
            string localizationData = string.Empty;
            Dictionary<string, Token> sourceTokens = new Dictionary<string, Token>();
            Dictionary<string, Token> localizationTokens = new Dictionary<string, Token>();

            // Read files
            Result += "Start analyzation...\r\n";
            if (!ReadData(SourcePath, ref sourceData)) {
                Result += $"Fail to read sorce file: '{SourcePath}' !\r\n";
                failToRead = true;
            }
            if (!ReadData(LocalizationPath, ref localizationData)) {
                Result += $"Fail to read localization file: '{LocalizationPath}' !\r\n";
                failToRead = true;
            }

            if (failToRead) {
                Result += "\r\nCan't proceed any further - some files not found!\r\n";
                return Result; 
            }

            // Parse data
            try { sourceTokens = ParseData(sourceData); }
            catch (Exception e)
            {
                Result += $"\r\nException: {e.Message}\r\n";
                Result += $"Fail to parse source data!\r\n";
                failToParse = true;
            }

            try { localizationTokens = ParseData(localizationData); }
            catch (Exception e)
            {
                Result += $"\r\nException: {e.Message}\r\n";
                Result += $"Fail to parse localization data!\r\n";
                failToParse = true;
            }

            if (failToParse)
            {
                Result += "\r\nCan't proceed any further!\r\n";
                return Result;
            }

            // Compare
            Result += "\r\n\r\nResult:\r\n";
            Result += Compare(sourceTokens, localizationTokens);
            return Result;
        }

        // ToDo - read any encoding/detect it automaticly
        private bool ReadData(string path, ref string data)
        {
            if(!File.Exists(path)) return false;
            try { data = File.ReadAllText(path); }
            catch (Exception e) 
            {
                Result += $"\r\nException: {e.Message}\r\n";
                return false; 
            }
            return true;
        }

        private Dictionary<string, Token> ParseData(string data)
        {
            var tokens = new Dictionary<string, Token>(StringComparer.OrdinalIgnoreCase);
            string cleanContent = CommentsRegex.Replace(data, "");
            var matches = ConstRegex.Matches(cleanContent);

            foreach (Match m in matches)
            {
                var token = new Token { Name = m.Groups[1].Value };

                if (!string.IsNullOrEmpty(m.Groups[3].Value)) {
                    token.IsArray = true;
                    token.Values = ExtractStringsFromArray(m.Groups[3].Value);
                }
                else {
                    token.IsArray = false;
                    token.Values.Add(m.Groups[4].Value);
                }
                token.ElementsCount = token.Values.Count;

                if (!tokens.ContainsKey(token.Name))
                    tokens.Add(token.Name, token);
            }
            return tokens;
        }

        private List<string> ExtractStringsFromArray(string buffer)
        {
            var matches = Regex.Matches(buffer, @"""(.*?)""");
            return matches.Cast<Match>().Select(m => m.Groups[1].Value).ToList();
        }

        private string Compare(Dictionary<string, Token> source, Dictionary<string, Token> localization)
        {
            var sb = new StringBuilder();
            sb.AppendLine("");
            foreach (var srcTokPair in source)
            {
                if (!localization.TryGetValue(srcTokPair.Key, out var locToken)) {
                    sb.AppendLine($"[MISSING] - {srcTokPair.Key}");
                    continue;
                }

                if (srcTokPair.Value.IsArray)
                {
                    if (!locToken.IsArray || locToken.ElementsCount <= 1) {
                        sb.AppendLine($"[TYPE ERROR] - {srcTokPair.Key} must be array!");
                    }
                    else if (srcTokPair.Value.ElementsCount != locToken.ElementsCount) {
                        sb.AppendLine($"[ARRAY MISMATCH] - {srcTokPair.Key} (Original size: {srcTokPair.Value.ElementsCount}, Localization: {locToken.ElementsCount})");
                    }
                }

                if (locToken.ElementsCount <= 0) {
                    sb.AppendLine($"[ERROR] - {srcTokPair.Key} is empty?!");
                }
            }
            return sb.Length == 0 ? "OK!" : sb.ToString();
        }
    }
}
