using System.Text.Json;
using System.Text.Json.Serialization;
using Miko.Components.Reader;

namespace MikoApp.Novel;

public sealed record Chapter(string Id, string Title, string? Text = null);
public sealed record Book(string Id, string Title, string Author, string Category, string Summary, string Cover, Chapter[] Chapters)
{
    public string[] Tags { get; init; } = [];
    public string Score { get; init; } = "";
    public string Info { get; init; } = "";
    public string Updated { get; init; } = "";
    public string Latest { get; init; } = "";
}
public sealed record Visit(Book Book, int Index, DateTime When);
public sealed record Post(string Title, string Body, string Section, DateTime When)
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string? Author { get; init; }
    public string? Image { get; init; }
    public bool Bold { get; init; }
    public bool Italic { get; init; }
    public bool Underline { get; init; }
    public bool Large { get; init; }
}
public sealed record PostReply(string PostId, string Body, DateTime When);
public sealed record SearchResult(Book[] Books, string? Note = null);
public sealed record ReadingDay(DateOnly Date, string BookId, string Title, double Seconds);
public sealed record Review(string BookId, string Title, string Body, DateTime When);
public sealed class Collection
{
    public string Name { get; set; } = "本机读者";
    public string Bio { get; set; } = "";
    public Dictionary<string,string> Contacts { get; init; } = [];
    public List<ReadingDay> Days { get; init; } = [];
    public Dictionary<string,int> Scores { get; init; } = [];
    public HashSet<string> Recommendations { get; init; } = [];
    public List<Review> ChapterReviews { get; init; } = [];
    public List<Review> Reviews { get; init; } = [];
    public List<Book> Shelf { get; init; } = [];
    public List<Visit> History { get; init; } = [];
    public List<PostReply> Replies { get; init; } = [];
    public List<Post> Feedback { get; init; } = [];
    public List<Post> Posts { get; init; } = [];
}
public sealed class Preferences
{
    public bool Demo { get; set; } = true;
    public bool Night { get; set; }
    public int ReaderSize { get; set; } = 20;
    public Collection Offline { get; init; } = new();
    public Collection Online { get; init; } = new();
}

[JsonSerializable(typeof(Preferences))]
[JsonSerializable(typeof(Book[]))]
[JsonSerializable(typeof(Dictionary<string, Book[]>))]
internal partial class LibraryJson : JsonSerializerContext { }

public sealed class Library : IDisposable
{
    private readonly BiliWebsite _site = new();
    private readonly string _path;
    private readonly Book[] _sample;
    private readonly Dictionary<string, Book[]> _ranks;
    private readonly Dictionary<string, Book> _offline;
    private Book? _lastOnline;
    private readonly Preferences _settings;
    public bool Demo => _settings.Demo;
    public int ReaderSize => _settings.ReaderSize;
    public void SetSize(int size) { _settings.ReaderSize = size; Save(); }
    public bool Night => _settings.Night;
    public Collection User => Demo ? _settings.Offline : _settings.Online;

    public Library()
    {
        var dir = Environment.GetEnvironmentVariable("NOVEL_DATA_DIR") ??
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MikoNovel");
        Directory.CreateDirectory(dir);
        _path = Path.Combine(dir, "library.json");
        try { _settings = File.Exists(_path) ? JsonSerializer.Deserialize(File.ReadAllText(_path), LibraryJson.Default.Preferences) ?? new() : new(); }
        catch (JsonException) { _settings = new(); }
        using var stream = typeof(App).Assembly.GetManifestResourceStream("MikoApp.Novel.Assets.books.json")!;
        _sample = JsonSerializer.Deserialize(stream, LibraryJson.Default.BookArray)!;
        using var ranks = typeof(App).Assembly.GetManifestResourceStream("MikoApp.Novel.Assets.ranks.json")!;
        _ranks = JsonSerializer.Deserialize(ranks, LibraryJson.Default.DictionaryStringBookArray)!;
        if (!File.Exists(_path)) _settings.Offline.Shelf.AddRange(_sample.Skip(2).Take(3));
        _offline = _sample.Concat(_ranks.Values.SelectMany(list => list)).DistinctBy(b => b.Id).ToDictionary(b => b.Id);
    }

    public bool Available(string path) => !Demo || _ranks.ContainsKey(path);

    public void SetDemo(bool demo) { _settings.Demo = demo; Save(); }
    public void SetNight(bool night) { _settings.Night = night; Save(); }
    public void Save()
    {
        File.WriteAllText(_path + ".tmp", JsonSerializer.Serialize(_settings, LibraryJson.Default.Preferences));
        File.Move(_path + ".tmp", _path, true);
    }

    public Task<Book[]> Browse(string path, CancellationToken ct) =>
        Demo ? Task.FromResult(path == "/" ? _sample : _ranks[path]) : _site.Browse(path, ct);

    public Task<SearchResult> Search(string query, CancellationToken ct) => Demo
        ? Task.FromResult(new SearchResult(_offline.Values.Where(b => (b.Title + b.Author).Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray()))
        : _site.Search(query, ct);

    public async Task<Book> Detail(string id, CancellationToken ct)
    {
        if (Demo) return _offline.TryGetValue(id, out var book) ? book : throw new InvalidDataException("离线书库中没有此书。");
        if (_lastOnline?.Id == id) return _lastOnline;
        var result = await _site.Detail(id, ct);
        ct.ThrowIfCancellationRequested();
        return _lastOnline = result;
    }

    public void Toggle(Book book)
    {
        if (User.Shelf.RemoveAll(b => b.Id == book.Id) == 0) User.Shelf.Insert(0, book);
        Save();
    }

    public void RecordTime(Book book, DateTime end, TimeSpan elapsed)
    {
        DateTime start = end - elapsed;
        while (start < end)
        {
            var next = start.Date.AddDays(1);
            if (next > end) next = end;
            var date = DateOnly.FromDateTime(start);
            var old = User.Days.FirstOrDefault(d => d.Date == date && d.BookId == book.Id);
            if (old != null) User.Days.Remove(old);
            User.Days.Add(new(date, book.Id, book.Title, (old?.Seconds ?? 0) + (next - start).TotalSeconds));
            start = next;
        }
        Save();
    }

    public void Remember(Book book, int index)
    {
        User.History.RemoveAll(v => v.Book.Id == book.Id);
        User.History.Insert(0, new(book, index, DateTime.Now));
        Save();
    }

    public IReaderSource Open(Book book)
    {
        bool offline = Demo;
        return new DelegateReaderSource(_ => Task.FromResult(new ReaderDocument(book.Title,
            book.Chapters.Select(c => new ReaderEntry(c.Id, c.Title)).ToArray())),
            async (entry, ct) => new ReaderTextContent(entry.Title + "\n\n" + (offline
                ? book.Chapters.First(c => c.Id == entry.Id).Text : await _site.Read(entry.Id, ct))));
    }
    public void Dispose() => _site.Dispose();
}
