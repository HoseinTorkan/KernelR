
namespace KernelR.Domain.ValueObjects;

internal static class PhoneNumberValidator
{
    internal const int MaxLength = 16;
    internal const int MaxDigitCount = 15;

    private const string IranCallingCode = "98";
    private const string AfghanistanCallingCode = "93";

    private const char PersianZero = '\u06F0';
    private const char PersianNine = '\u06F9';

    private const char ArabicIndicZero = '\u0660';
    private const char ArabicIndicNine = '\u0669';

    private static readonly HashSet<string> CallingCodes =
        new(StringComparer.Ordinal)
        {
            "1", "7",
            "20", "27", "30", "31", "32", "33", "34", "36", "39",
            "40", "41", "43", "44", "45", "46", "47", "48", "49",
            "51", "52", "53", "54", "55", "56", "57", "58",
            "60", "61", "62", "63", "64", "65", "66",
            "81", "82", "84", "86",
            "90", "91", "92", "93", "94", "95", "98",
            "211", "212", "213", "216", "218",
            "220", "221", "222", "223", "224", "225", "226",
            "227", "228", "229", "230", "231", "232", "233",
            "234", "235", "236", "237", "238", "239", "240",
            "241", "242", "243", "244", "245", "246", "247",
            "248", "249", "250", "251", "252", "253", "254",
            "255", "256", "257", "258", "260", "261", "262",
            "263", "264", "265", "266", "267", "268", "269",
            "290", "291", "297", "298", "299",
            "350", "351", "352", "353", "354", "355", "356",
            "357", "358", "359", "370", "371", "372", "373",
            "374", "375", "376", "377", "378", "380", "381",
            "382", "383", "385", "386", "387", "389",
            "420", "421", "423",
            "500", "501", "502", "503", "504", "505", "506",
            "507", "508", "509",
            "590", "591", "592", "593", "594", "595", "596",
            "597", "598", "599",
            "670", "672", "673", "674", "675", "676", "677",
            "678", "679", "680", "681", "682", "683", "685",
            "686", "687", "688", "689", "690", "691", "692",
            "850", "852", "853", "855", "856", "880", "886",
            "960", "961", "962", "963", "964", "965", "966",
            "967", "968", "970", "971", "972", "973", "974",
            "975", "976", "977", "992", "993", "994", "995",
            "996", "998"
        };

    private static readonly string[] IranianMobilePrefixes =
    [
        "900", "901", "902", "903", "904", "905",
        "91",
        "920", "921", "922", "923",
        "93",
        "990", "991", "992", "993", "994",
        "99510", "99550",
        "996",
        "9981", "9982", "99830", "99831", "99832", "99888",
        "99900", "99901", "99902", "99903",
        "9991", "99921",
        "99930", "99931", "99932", "99933", "99934",
        "9995", "99969", "99977", "9998", "9999"
    ];

    private static readonly string[] AfghanMobilePrefixes =
    [
        "70",
        "711",
        "728", "729",
        "730",
        "744", "747", "748", "749",
        "75",
        "764", "765", "766", "767",
        "77", "78", "79"
    ];

    internal static bool TryNormalize(ReadOnlySpan<char> value, out string normalizedValue)
    {
        normalizedValue = string.Empty;

        if (value.IsEmpty || value[0] != '+')
            return false;

        Span<char> characters = stackalloc char[MaxLength];
        int written = 0;

        foreach (char inputCharacter in value)
        {
            char character = inputCharacter;

            switch (character)
            {
                case ' ' or '-':
                    continue;

                case >= PersianZero and <= PersianNine:
                    character = (char)('0' + character - PersianZero);
                    break;

                case >= ArabicIndicZero and <= ArabicIndicNine:
                    character = (char)('0' + character - ArabicIndicZero);
                    break;
            }

            if (character == '+')
            {
                if (written != 0)
                    return false;

                characters[written++] = character;
                continue;
            }

            if (character is < '0' or > '9' || written == MaxLength)
                return false;

            characters[written++] = character;
        }

        if (written is < 3 or > MaxLength)
            return false;

        string candidate = new(characters[..written]);

        if (!IsValid(candidate.AsSpan()))
            return false;

        normalizedValue = candidate;
        return true;
    }

    internal static bool IsValid(ReadOnlySpan<char> value)
    {
        if (value.Length is < 3 or > MaxLength || value[0] != '+')
            return false;

        ReadOnlySpan<char> digits = value[1..];

        if (digits.Length is < 2 or > MaxDigitCount)
            return false;

        foreach (char digit in digits)
            if (digit is < '0' or > '9')
                return false;

        string callingCode = GetCallingCode(digits);

        if (callingCode.Length == 0)
            return false;

        ReadOnlySpan<char> nationalNumber = digits[callingCode.Length..];

        return callingCode switch
        {
            IranCallingCode => IsValidIranianPhoneNumber(nationalNumber),
            AfghanistanCallingCode => IsValidAfghanPhoneNumber(nationalNumber),
            _ => false
        };
    }

    internal static bool HasValidCallingCode(ReadOnlySpan<char> digits)
        => GetCallingCode(digits).Length > 0;

    internal static string GetCallingCode(ReadOnlySpan<char> digits)
    {
        int maxLength = Math.Min(3, digits.Length);

        for (int length = maxLength; length >= 1; length--)
        {
            string candidate = digits[..length].ToString();

            if (CallingCodes.Contains(candidate))
                return candidate;
        }

        return string.Empty;
    }

    private static bool IsValidIranianPhoneNumber(ReadOnlySpan<char> value)
    {
        if (value.Length != 10)
            return false;

        foreach (string prefix in IranianMobilePrefixes)
            if (value.StartsWith(prefix.AsSpan(), StringComparison.Ordinal))
                return true;

        return false;
    }

    private static bool IsValidAfghanPhoneNumber(ReadOnlySpan<char> value)
    {
        if (value.Length != 9)
            return false;

        foreach (string prefix in AfghanMobilePrefixes)
            if (value.StartsWith(prefix.AsSpan(), StringComparison.Ordinal))
                return true;

        return false;
    }
}
