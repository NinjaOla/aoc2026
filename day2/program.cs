
var train = new Train("roygbv");
var input = await File.ReadAllTextAsync("input.txt");

Console.WriteLine("Moving to o");
train.MoveTo('o');
Console.WriteLine($"Nr of chars moved: {train.NrOfCharsMoved}");
Console.WriteLine("Move to r");
train.MoveTo('r');
Console.WriteLine($"Nr of chars moved: {train.NrOfCharsMoved}");
Console.WriteLine("Moving to y");
train.MoveTo('y');
Console.WriteLine($"Nr of chars moved: {train.NrOfCharsMoved}");

Console.WriteLine("Resetting train");
train.Reset();
Console.WriteLine($"Nr of chars moved after reset: {train.NrOfCharsMoved}");


foreach (var c in input)
{
    Console.WriteLine($"Moving to {c}");
    train.MoveTo(c);
    Console.WriteLine($"Nr of chars moved: {train.NrOfCharsMoved}");
}



class Train
{
    public Train(string pattern)
    {
        tracks = new List<char>(pattern);
        _currentChar = tracks[0];
    }
    private readonly List<char> tracks;

    private char _currentChar;


    public int NrOfCharsMoved { get; private set; } = 0;

    public void Reset()
    {
        _currentChar = tracks[0];
        NrOfCharsMoved = 0;
    }

    public void MoveTo(char targetOfNext)
    {
        int index = tracks.IndexOf(_currentChar);
        while (true)
        {
            NrOfCharsMoved++;
            index++;
            if (index == tracks.Count)
            {
                index = 0;
            }
            if (index == tracks.IndexOf(targetOfNext))
            {
                _currentChar = tracks[index];
                break;
            }
        }
    }
}