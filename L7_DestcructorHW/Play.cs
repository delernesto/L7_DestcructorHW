internal class Play : IDisposable
{
    private string _name;
    private string _play_author;
    private int _publishing_year;
    private int _genre;

    public Play(string name, string play_author, int publishing_year, int genre)
    {
        _name = name;
        _play_author = play_author;
        _publishing_year = publishing_year;
        _genre = genre;

        System.Console.WriteLine($"Constructor called: {_name}, {_publishing_year}, {_play_author}, {_genre} ");
    }
    ~Play()
    {
        System.Console.WriteLine($"Destructor called: {_name}, {_publishing_year}, {_play_author}, {_genre}");
    }
    public void Dispose()
    {
        System.Console.WriteLine($"Disposing resources for: {_name}, {_publishing_year}, {_play_author}, {_genre}");
       
    }

}