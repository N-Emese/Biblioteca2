using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;

namespace Biblioteca.Controllers
{
    public class AdminController : Controller
    {
        private readonly DocumentIndex _index;
        private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddings;

        public AdminController(
            DocumentIndex index,
            IEmbeddingGenerator<string, Embedding<float>> embeddings)
        {
            _index = index;
            _embeddings = embeddings;
        }

        public async Task<IActionResult> Index()
        {
            var vector = await _embeddings.GenerateVectorAsync(
                "Test dimensiune vector");

            ViewBag.EmbeddingModel = DocumentIndex.EmbeddingModel;
            ViewBag.VectorDimension = vector.Length;
            ViewBag.UsePrefixes = DocumentIndex.UsePrefixes;
            ViewBag.ChunkMode = DocumentIndex.ChunkMode;
            ViewBag.DocumentCount = _index.Count;

            return View();
        }
    }
}