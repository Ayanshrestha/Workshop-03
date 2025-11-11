class NullOperation
{
    public void PerformNullChecks()
    {
        string username = null;
        string result = (username == null) ? "Username is not available" : username;
        Console.WriteLine(result);
        string result2 = username ?? "Ayan Shrestha";
        Console.WriteLine(result2);
    }
}