// Rag/DocumentIndex.cs
// Colecția vectorială a Bibliotecii: regulamentul + descrierile cărților.

using CommunityToolkit.VectorData.InMemory;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Biblioteca.Data;

public class DocumentIndex
{
    // Strategia de chunking
    public const string ChunkMode = "sectiuni";

    // Configurația aleasă - C1
    public const bool UsePrefixes = false;
    public const string EmbeddingModel = "embeddinggemma";

    private readonly VectorStoreCollection<string, DocumentChunk> _collection;
    private readonly ILogger<DocumentIndex> _log;

    private readonly HashSet<int> _indexedBookIds = new();

    public DocumentIndex(
        IEmbeddingGenerator<string, Embedding<float>> embeddings,
        ILogger<DocumentIndex> log)
    {
        _log = log;

        var store = new InMemoryVectorStore(new()
        {
            EmbeddingGenerator = embeddings
        });

        _collection = store.GetCollection<string, DocumentChunk>("biblioteca");
    }

    public int Count { get; private set; }

    public async Task BuildAsync(
        LibraryContext db,
        string regulamentPath,
        CancellationToken ct = default)
    {
        await _collection.EnsureCollectionExistsAsync(ct);

        // 1. Regulamentul, împărțit în fragmente
        var parts = Chunker.Split(
            await File.ReadAllTextAsync(regulamentPath, ct),
            ChunkMode);

        for (int i = 0; i < parts.Count; i++)
        {
            await _collection.UpsertAsync(new DocumentChunk
            {
                Id = $"regulament-{i + 1:00}",
                Source = "regulament",
                Title = parts[i].Title,
                Text = parts[i].Text,

                Embedding = UsePrefixes
                    ? "search_document: " + parts[i].Text
                    : parts[i].Text

            }, ct);
        }

        // 2. Descrierile cărților din baza de date
        var books = await db.Book.AsNoTracking()
            .Where(b => b.Description != null)
            .Select(b => new
            {
                b.ID,
                b.Title,
                b.Description,

                Author = b.Author == null
                    ? ""
                    : b.Author.FirstName + " " + b.Author.LastName,

                Genre = b.Genre == null
                    ? ""
                    : b.Genre.Name
            })
            .ToListAsync(ct);

        books.RemoveAll(b => string.IsNullOrWhiteSpace(b.Description));

        foreach (var b in books)
        {
            var text = $"{b.Title}, de {b.Author} ({b.Genre}). {b.Description}";

            await _collection.UpsertAsync(new DocumentChunk
            {
                Id = $"carte-{b.ID}",
                Source = "carte",
                Title = $"{b.Title} (ID {b.ID})",
                Text = text,

                Embedding = UsePrefixes
                    ? "search_document: " + text
                    : text

            }, ct);
        }

        lock (_indexedBookIds)
        {
            _indexedBookIds.Clear();

            foreach (var b in books)
            {
                _indexedBookIds.Add(b.ID);
            }

            Count = parts.Count + books.Count;
        }

        _log.LogInformation(
            "RAG: {Parts} fragmente din regulament ({Mode}) + {Books} cărți indexate.",
            parts.Count,
            ChunkMode,
            books.Count);

        _log.LogInformation(
            "Prefixe embeddings: {Prefixes}",
            UsePrefixes ? "ACTIVATE" : "DEZACTIVATE");
    }

    // Căutare semantică

    public async Task<List<DocumentHit>> SearchAsync(
        string query,
        int top,
        string? source,
        CancellationToken ct = default)
    {
        var options = source is null
            ? null
            : new VectorSearchOptions<DocumentChunk>
            {
                Filter = c => c.Source == source
            };

        var hits = new List<DocumentHit>();

        var searchQuery = UsePrefixes
            ? "search_query: " + query
            : query;

        await foreach (var r in _collection.SearchAsync(
            searchQuery, top, options, ct))
        {
            hits.Add(new DocumentHit(
                r.Record.Source,
                r.Record.Title,
                r.Record.Text,
                Math.Round(r.Score ?? 0, 3)));
        }

        return hits;
    }

    // Î9 - A1
    // Indexează sau reindexează o carte după ID.

    public async Task IndexBookAsync(
        LibraryContext db,
        int bookId,
        CancellationToken ct = default)
    {
        var b = await db.Book.AsNoTracking()
            .Where(x => x.ID == bookId)
            .Select(x => new
            {
                x.ID,
                x.Title,
                x.Description,

                Author = x.Author == null
                    ? ""
                    : x.Author.FirstName + " " + x.Author.LastName,

                Genre = x.Genre == null
                    ? ""
                    : x.Genre.Name
            })
            .FirstOrDefaultAsync(ct);

        // Fără descriere = fără fragment în index
        if (b is null || string.IsNullOrWhiteSpace(b.Description))
        {
            await RemoveBookAsync(bookId, ct);
            return;
        }

        var text = $"{b.Title}, de {b.Author} ({b.Genre}). {b.Description}";

        await _collection.UpsertAsync(new DocumentChunk
        {
            Id = $"carte-{b.ID}",
            Source = "carte",
            Title = $"{b.Title} (ID {b.ID})",
            Text = text,

            Embedding = UsePrefixes
                ? "search_document: " + text
                : text

        }, ct);

        // Actualizarea numărului de fragmente
        lock (_indexedBookIds)
        {
            if (_indexedBookIds.Add(bookId))
            {
                Count++;
            }
        }

        _log.LogInformation(
            "Cartea cu ID {BookId} a fost indexată.",
            bookId);
    }

    // Î9 - A1
    // Elimină o carte din index.

    public async Task RemoveBookAsync(
        int bookId,
        CancellationToken ct = default)
    {
        await _collection.DeleteAsync($"carte-{bookId}", ct);

        lock (_indexedBookIds)
        {
            if (_indexedBookIds.Remove(bookId))
            {
                Count--;
            }
        }

        _log.LogInformation(
            "Cartea cu ID {BookId} a fost eliminată din index.",
            bookId);
    }
}
