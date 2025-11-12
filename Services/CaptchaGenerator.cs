using System;
using System.Linq;

namespace UI_Design_Practice_3.Services
{
    public static class CaptchaGenerator
    {
        private static readonly Random random = new Random();
        private static readonly string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        public static string GenerateCaptcha(int length = 5)
        {
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string AddNoise(string captcha)
        {
            var noiseChars = new[] { '~', '`', '!', '@', '#', '$', '%', '^', '&', '*' };
            var result = captcha.ToCharArray();
            
            // Добавляем случайные символы шума
            for (int i = 0; i < captcha.Length; i++)
            {
                if (random.Next(0, 3) == 0) // 33% шанс добавить шум
                {
                    result[i] = noiseChars[random.Next(noiseChars.Length)];
                }
            }
            
            return new string(result);
        }
    }
}