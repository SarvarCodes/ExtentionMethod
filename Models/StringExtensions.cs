static class StringExtensions
{
    public static bool IsBlank(this string value) // buw yoki null
    {
        return string.IsNullOrWhiteSpace(value);
    }

    public static string RemoveSpaces(this string value)
    {
        return value.Replace(" ", ""); // buwliqqa tekwiradi
    }

    public static string ToInitials(this string value)
    {
        string[] words = value.Split(' ');

        string result = "";

        foreach (string word in words)
        {
            if (word != "")
            {
                result += word[0];
            }
        }

        return result;
    }
}