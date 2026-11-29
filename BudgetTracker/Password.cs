
using System;

namespace BudgetTracker
{
    public class Password
    {
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string passwordHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }

        public static bool IsPasswordValid(string password)
        {
            if (string.IsNullOrEmpty(password))
                return false;

            bool hasUppercase = false;
            bool hasLowercase = false;
            bool hasNumber = false;
            bool hasSpecialCharacter = false;

            foreach (char character in password)
            {
                if (char.IsUpper(character))
                    hasUppercase = true;
                else if (char.IsLower(character))
                    hasLowercase = true;
                else if (char.IsDigit(character))
                    hasNumber = true;
                else
                    hasSpecialCharacter = true;
            }

            return password.Length >= 8 &&
                   hasUppercase &&
                   hasLowercase &&
                   hasNumber &&
                   hasSpecialCharacter;
        }
    }
}
