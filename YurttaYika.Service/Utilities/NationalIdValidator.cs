namespace YurttaYika.Service.Utilities
{
    /// <summary>
    /// Checks the two check digits of a Turkish national id number.
    /// </summary>
    public static class NationalIdValidator
    {
        public static bool IsValid(string nationalId)
        {
            if (nationalId.Length is not 11 || nationalId[0] is '0' || !nationalId.All(char.IsAsciiDigit))
            {
                return false;
            }

            var digits = nationalId.Select(character => character - '0').ToArray();
            var odd = digits[0] + digits[2] + digits[4] + digits[6] + digits[8];
            var even = digits[1] + digits[3] + digits[5] + digits[7];
            var tenth = ((odd * 7 - even) % 10 + 10) % 10;

            return digits[9].Equals(tenth) && digits[10].Equals((odd + even + tenth) % 10);
        }
    }
}
