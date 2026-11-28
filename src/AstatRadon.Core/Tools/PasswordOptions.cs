namespace AstatRadon.Core.Tools;

public sealed record PasswordOptions(int Length = 24, int Count = 1, bool Upper = true, bool Lower = true, bool Digits = true, bool Symbols = true, bool ExcludeAmbiguous = true);
