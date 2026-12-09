using System.Text.Json;
using Miko.Components.Reader;

namespace MikoApp.Manga;

public sealed record Comic(string Id, string Title, string Cover, string Banner, string Author,
    string Category, string Description, string Latest, bool Completed = false);
public sealed record Chapter(string Id, string Title);
public sealed record Reading(Comic Comic, Chapter Chapter, int Index);
public sealed record ComicDetail(Comic Comic, Chapter[] Chapters);

public sealed class MangaLibrary
{
    private const string SampleId = "manhua-yaoguaiyuwo";
    private static readonly Chapter SampleChapter = new("m1865939", "番外3");
    private readonly MangaWebsite _website = new();
    private readonly string _directory = Environment.GetEnvironmentVariable("MIKO_MANGA_DATA")
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Miko", "Manga");
    private readonly UserState _state;
    public Comic[] Catalog { get; } = ReadJson<Comic>("catalog.json");
    public IEnumerable<Comic> CategorySpotlight => CategoryIds
        .Select(id => Catalog.FirstOrDefault(comic => comic.Id == id)).OfType<Comic>();
    private static readonly string[] CategoryIds = ReadJson<string>("category.json");
    public bool Demo => _state.Demo;
    public bool Vertical => _state.Vertical;
    public bool RightToLeft => _state.RightToLeft;
    public bool Dark => _state.Dark;
    public string Name => _state.Name;
    public bool SignedInToday => _state.CheckIn == DateOnly.FromDateTime(DateTime.Now);
    public int Points => _state.Points;
    public IEnumerable<Comic> Favorites => Current.Favorites;
    public IEnumerable<Reading> History => Current.History;
    public IEnumerable<Reading> Downloads => Current.Downloads;
    private ShelfState Current => Demo ? _state.Offline : _state.Online;
    private string StatePath => Path.Combine(_directory, "profile.json");

    public MangaLibrary()
    {
        try { _state = JsonSerializer.Deserialize<UserState>(File.ReadAllText(StatePath)) ?? new(); }
        catch (Exception ex) when (ex is IOException or JsonException) { _state = new(); }
    }

    public Task<Comic[]> Browse(string page, CancellationToken ct)
        => Demo ? Task.FromResult(Catalog) : _website.Browse(page, ct);

    public Task<Comic[]> Search(string query, CancellationToken ct) => Demo
        ? Task.FromResult(Catalog.Where(c => (c.Title + c.Author + c.Category).Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray())
        : _website.Browse("/search?title=" + Uri.EscapeDataString(query) + "&language=1", ct);

    public Task<ComicDetail> Detail(string id, CancellationToken ct)
    {
        if (!Demo) return _website.Detail(id, ct);
        var comic = Catalog.FirstOrDefault(c => c.Id == id) ?? throw new InvalidOperationException("作品不存在");
        return Task.FromResult(new ComicDetail(comic, id == SampleId ? [SampleChapter] : []));
    }

    public async Task<IReaderSource> Open(Comic comic, Chapter chapter, CancellationToken ct)
    {
        if (Demo)
        {
            if (comic.Id != SampleId || chapter != SampleChapter) throw new InvalidOperationException("该作品暂无离线试读");
            return Source(comic, chapter, 3, (page, _) => Task.FromResult(ReadAsset($"page-{page}.jpg")));
        }
        var directory = DownloadPath(chapter);
        if (Current.Downloads.Any(item => item.Chapter.Id == chapter.Id) && Directory.Exists(directory))
        {
            return Source(comic, chapter, Directory.GetFiles(directory, "*.jpg").Length,
                (page, token) => File.ReadAllBytesAsync(Path.Combine(directory, $"{page}.jpg"), token));
        }
        var remote = await _website.Open(chapter, ct);
        return Source(comic, chapter, remote.Count, remote.Read);
    }

    public async Task Download(Comic comic, Chapter chapter, CancellationToken ct)
    {
        var shelf = Current;
        var source = await Open(comic, chapter, ct);
        var document = await source.GetDocumentAsync(ct);
        if (!Demo)
        {
            var directory = DownloadPath(chapter);
            Directory.CreateDirectory(directory);
            foreach (var entry in document.Entries)
            {
                var image = (ReaderImageContent)await source.ReadAsync(entry, ct);
                await File.WriteAllBytesAsync(Path.Combine(directory, entry.Id + ".jpg"), image.Data.ToArray(), ct);
            }
        }
        shelf.Downloads.RemoveAll(item => item.Chapter.Id == chapter.Id);
        shelf.Downloads.Insert(0, new Reading(comic, chapter, 0));
        Save();
    }

    public void ToggleFavorite(Comic comic)
    {
        if (Current.Favorites.RemoveAll(c => c.Id == comic.Id) == 0) Current.Favorites.Insert(0, comic);
        Save();
    }

    public void Remember(Comic comic, Chapter chapter, int index)
    {
        Current.History.RemoveAll(r => r.Comic.Id == comic.Id);
        Current.History.Insert(0, new Reading(comic, chapter, index));
        Save();
    }

    public void SetDemo(bool value) { _state.Demo = value; Save(); }
    public void SetVertical(bool value) { _state.Vertical = value; Save(); }
    public void SetRightToLeft(bool value) { _state.RightToLeft = value; Save(); }
    public void SetDark(bool value) { _state.Dark = value; Save(); }
    public void SetName(string value) { _state.Name = value.Trim(); Save(); }
    public void ClearHistory() { Current.History.Clear(); Save(); }
    public void CheckIn()
    {
        if (SignedInToday) return;
        _state.CheckIn = DateOnly.FromDateTime(DateTime.Now);
        _state.Points += 10;
        Save();
    }

    private string DownloadPath(Chapter chapter) => Path.Combine(_directory, "downloads", chapter.Id);
    private void Save()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(StatePath + ".tmp", JsonSerializer.Serialize(_state));
        File.Move(StatePath + ".tmp", StatePath, true);
    }

    private static IReaderSource Source(Comic comic, Chapter chapter, int count, Func<int, CancellationToken, Task<byte[]>> read)
    {
        var document = new ReaderDocument($"{comic.Title} · {chapter.Title}",
            Enumerable.Range(1, count).Select(i => new ReaderEntry(i.ToString(), $"第 {i} 页")).ToArray());
        return new DelegateReaderSource(_ => Task.FromResult(document),
            async (entry, ct) => new ReaderImageContent(await read(int.Parse(entry.Id), ct)));
    }

    private static T[] ReadJson<T>(string filename)
    {
        using var stream = Asset(filename);
        return JsonSerializer.Deserialize<T[]>(stream) ?? [];
    }

    private static Stream Asset(string filename) => typeof(MangaLibrary).Assembly
        .GetManifestResourceStream($"MikoApp.Manga.Assets.{filename}") ?? throw new FileNotFoundException(filename);

    private static byte[] ReadAsset(string filename)
    {
        using var source = Asset(filename);
        using var buffer = new MemoryStream();
        source.CopyTo(buffer);
        return buffer.ToArray();
    }

    private sealed class UserState
    {
        public bool Demo { get; set; } = true;
        public bool Vertical { get; set; }
        public bool RightToLeft { get; set; }
        public bool Dark { get; set; } = true;
        public string Name { get; set; } = "";
        public DateOnly CheckIn { get; set; }
        public int Points { get; set; }
        public ShelfState Offline { get; set; } = new();
        public ShelfState Online { get; set; } = new();
    }

    private sealed class ShelfState
    {
        public List<Comic> Favorites { get; set; } = [];
        public List<Reading> History { get; set; } = [];
        public List<Reading> Downloads { get; set; } = [];
    }
}
