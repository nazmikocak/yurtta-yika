using System.Text.RegularExpressions;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Service.Utilities
{
    /// <summary>
    /// Turns the code of a machine into the name students see.
    /// </summary>
    public static partial class MachineNameFormatter
    {
        /// <summary>
        /// Reads "Y3" as "Yıkama 3"; a code of another form follows the type unchanged.
        /// </summary>
        public static string Format(string code, MachineType type)
        {
            var name = type.Equals(MachineType.Washing) ? "Yıkama" : "Kurutma";
            return $"{name} {(NumberedCode().IsMatch(code) ? code[1..] : code)}";
        }


        [GeneratedRegex("^[YK][0-9]+$")]
        private static partial Regex NumberedCode();
    }
}
