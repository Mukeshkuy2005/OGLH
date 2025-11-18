using System;
using System.Text.RegularExpressions;

namespace OGLH.Domain.ValueObjects
{
    public sealed class Email
    {
        private static readonly Regex EmailRegex =
            new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public string Value { get; }

        public Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || !EmailRegex.IsMatch(value))
                throw new ArgumentException("Invalid email format.", nameof(value));

            Value = value.ToLowerInvariant();
        }

        public override string ToString() => Value;
    }
}
