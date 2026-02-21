using System.Security.Cryptography;
using System.Text;

namespace Blog.Application.Common.Security
{
    public static class TotpProvider
    {
        private const int TimeStepSeconds = 30;
        private const int Digits = 6;

        public static string GenerateSecret()
        {
            var bytes = new byte[20];
            RandomNumberGenerator.Fill(bytes);
            return Base32Encode(bytes);
        }

        public static string BuildOtpAuthUri(string issuer, string email, string secret)
        {
            var label = Uri.EscapeDataString($"{issuer}:{email}");
            var issuerEscaped = Uri.EscapeDataString(issuer);
            return $"otpauth://totp/{label}?secret={secret}&issuer={issuerEscaped}&digits={Digits}&period={TimeStepSeconds}";
        }

        public static bool VerifyCode(string secret, string code, int allowedDrift = 1)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != Digits) return false;
            if (!int.TryParse(code, out _)) return false;

            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var counter = now / TimeStepSeconds;

            for (long i = -allowedDrift; i <= allowedDrift; i++)
            {
                var otp = ComputeTotp(secret, counter + i);
                if (otp == code) return true;
            }

            return false;
        }

        public static string ComputeTotp(string secret, long counter)
        {
            var key = Base32Decode(secret);
            var counterBytes = BitConverter.GetBytes(counter);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(counterBytes);

            using var hmac = new HMACSHA1(key);
            var hash = hmac.ComputeHash(counterBytes);

            var offset = hash[^1] & 0x0F;
            var binary =
                ((hash[offset] & 0x7f) << 24) |
                ((hash[offset + 1] & 0xff) << 16) |
                ((hash[offset + 2] & 0xff) << 8) |
                (hash[offset + 3] & 0xff);

            var otp = binary % (int)Math.Pow(10, Digits);
            return otp.ToString(new string('0', Digits));
        }

        private static string Base32Encode(byte[] data)
        {
            const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
            var output = new StringBuilder();
            int bitBuffer = 0, bitCount = 0;

            foreach (var b in data)
            {
                bitBuffer = (bitBuffer << 8) | b;
                bitCount += 8;

                while (bitCount >= 5)
                {
                    var index = (bitBuffer >> (bitCount - 5)) & 31;
                    bitCount -= 5;
                    output.Append(alphabet[index]);
                }
            }

            if (bitCount > 0)
            {
                var index = (bitBuffer << (5 - bitCount)) & 31;
                output.Append(alphabet[index]);
            }

            return output.ToString();
        }

        private static byte[] Base32Decode(string input)
        {
            const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
            var cleaned = input.Trim().Replace("=", "").ToUpperInvariant();
            var output = new List<byte>();
            int bitBuffer = 0, bitCount = 0;

            foreach (var c in cleaned)
            {
                var index = alphabet.IndexOf(c);
                if (index < 0) throw new Blog.Application.Common.Exceptions.ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.InvalidBase32, "Invalid base32.");

                bitBuffer = (bitBuffer << 5) | index;
                bitCount += 5;

                if (bitCount >= 8)
                {
                    var b = (bitBuffer >> (bitCount - 8)) & 255;
                    bitCount -= 8;
                    output.Add((byte)b);
                }
            }

            return output.ToArray();
        }
    }
}
