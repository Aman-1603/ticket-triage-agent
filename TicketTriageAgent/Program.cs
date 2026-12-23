List<string> calls = new List<string>();
calls.Add("Call 001: agent greeted customer");
calls.Add("Call 002: agent did not verify identity");

foreach(var call in calls)
{
    Console.WriteLine(call);
}