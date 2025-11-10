var client = new HttpClient();
const string resultsUrl = "https://election-results-01.kingcounty.gov/webresults.csv";

bool keepRunning;
do
{
    Console.Clear();
    Console.WriteLine("Fetching new results...");
    var response = await client.GetAsync(resultsUrl);
    var responseString = await response.Content.ReadAsStringAsync();
    var lines = responseString.Split(Environment.NewLine);
    var mayorLines = lines.Where(s => s.Contains("City of Seattle") && s.Contains("Mayor"));

    var cols = lines[0].Split(',');
    var result = new List<VoteResultRow>();
    foreach (var line in mayorLines)
    {
        var row = new VoteResultRow();
        for (var colIndex = 0; colIndex < cols.Length; colIndex++)
        {
            var col = cols[colIndex];
            var val = line.Split(',')[colIndex];
            switch (col)
            {
                case "Ballot Response":
                    row.Candidate = val;
                    break;
                case "Votes":
                    row.Votes = int.Parse(val);
                    break;
                case "Percent of Votes":
                    row.VotePercent = decimal.Parse(val);
                    break;
            }
        }

        result.Add(row);
    }

    Console.Clear();
    Console.Title = "City of Seattle Mayoral Results 2025";
    Console.WriteLine("City of Seattle Mayoral Results 2025");
    Console.WriteLine(resultsUrl);
    
    Console.WriteLine();
    var mostVoted = result.OrderByDescending(r => r.VotePercent).First();
    var defaultConsoleColor = Console.ForegroundColor;
    Console.WriteLine($"{"Candidate",15}\t\t{"Votes",6}\t{"Percentage",10}\t{"VoteDiff",8}\t{"PointDiff",9}");
    foreach (var r in result.OrderByDescending(r => r.Votes))
    {
        var pointDiff = r.VotePercent - mostVoted.VotePercent;
        var voteDiff = r.Votes - mostVoted.Votes;
        Console.ForegroundColor = r == mostVoted 
            ? ConsoleColor.Green
            : defaultConsoleColor;
        Console.WriteLine($"{r}\t{voteDiff,8}\t{pointDiff,9}");
    }
    Console.WriteLine();

    var lastModifiedUtc = response.Content.Headers.LastModified!.Value;
    var currentTimeUtc = DateTime.Now.ToUniversalTime();
    Console.WriteLine($"Updated {lastModifiedUtc:R}.");
    Console.WriteLine($"Fetched {currentTimeUtc:R}.");
    Console.WriteLine("Press any key to refresh or q to quit.");
    var input = Console.ReadKey();
    keepRunning = input.Key != ConsoleKey.Q;
} while (keepRunning);

internal record VoteResultRow
{
    public string? Candidate { get; set; }
    public int Votes { get; set; }
    public decimal VotePercent { get; set; }

    public override string ToString()
    {
        return $"{Candidate,15}:\t{Votes,6}\t{VotePercent,10:00.00}";
    }
}