using Blog.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Blog.Application.Common.Localization
{
    public static class SupportedLanguages
    {
        public const string Turkish = "tr";
        public const string English = "en";

        private static readonly Dictionary<string, LanguageCode> _map =
            new(StringComparer.OrdinalIgnoreCase)
            {
                [Turkish] = LanguageCode.Tr,
                [English] = LanguageCode.En
            };

        public static IReadOnlyCollection<string> All => _map.Keys;

        public static LanguageCode Default => LanguageCode.Tr;

        public static bool IsSupported(string? value)
            => TryParse(value, out _);

        public static bool TryParse(string? value, out LanguageCode language)
        {
            language = Default;
            if (string.IsNullOrWhiteSpace(value)) return false;
            var v = value.Trim().ToLowerInvariant();
            return _map.TryGetValue(v, out language);
        }

        public static LanguageCode ParseOrDefault(string? value, LanguageCode? defaultValue = null)
            => TryParse(value, out var lang) ? lang : (defaultValue ?? Default);

        public static string ToCode(LanguageCode language)
            => language switch
            {
                LanguageCode.Tr => Turkish,
                LanguageCode.En => English,
                _ => Turkish
            };
    }
}
