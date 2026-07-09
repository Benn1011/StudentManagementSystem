namespace StudentManagementSystem.Common
{
    internal static class Validation
    {
        public static bool IsNullOrEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        public static bool IsPositiveInt(int value)
        {
            return value > 0;
        }

        public static bool IsValidLength(string value, int maxLength)
        {
            return !string.IsNullOrEmpty(value) && value.Length <= maxLength;
        }
    }
}
