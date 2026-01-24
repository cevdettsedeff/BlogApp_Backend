using System.Text.RegularExpressions;

namespace Blog.Application.Validation
{
    public static class Rules
    {
        public static bool BeValidOptionalUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return true;

            return Uri.TryCreate(url, UriKind.Absolute, out var u)
                   && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);
        }

        public static bool BeValidSlug(string slug)
            => Regex.IsMatch(slug, "^[a-z0-9]+(?:-[a-z0-9]+)*$"); // kebab-case
    }
}
