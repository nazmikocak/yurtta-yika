namespace YurttaYika.Infrastructure.Security
{
    /// <summary>
    /// Turns a national id number, with HMAC-SHA256 and a secret key, into the two values that may be stored; the number itself is never stored.
    /// </summary>
    public interface INationalIdHasher
    {
        /// <summary>
        /// Returns the keyed hash as 64 lowercase hexadecimal characters; the same number always gives the same hash.
        /// </summary>
        /// <remarks>There are few enough numbers to try them all, so the hash is only as safe as the secret key.</remarks>
        string Hash(string nationalId);

        /// <summary>
        /// Returns the last two digits, which the dormitory manager sees while approving a student.
        /// </summary>
        string GetLastDigits(string nationalId);
    }
}
