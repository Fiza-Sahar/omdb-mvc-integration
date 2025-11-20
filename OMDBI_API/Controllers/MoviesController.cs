using Microsoft.AspNetCore.Mvc;
using OmdbDemo.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace OmdbDemo.Controllers
{
    public class MoviesController : Controller
    {
        // GET: /Movies/Index?q=batman
        public async Task<IActionResult> Index(string q)
        {
            // Pass query to view so search box can show it
            ViewBag.Query = q ?? "";

            // If no search query, show empty view
            if (string.IsNullOrWhiteSpace(q))
            {
                return View(model: null);
            }

            string apiKey = "458b555b"; // <-- aapki OMDb API key
            string url = $"http://www.omdbapi.com/?apikey={apiKey}&s={System.Uri.EscapeDataString(q)}";

            using var client = new HttpClient();
            string json;

            try
            {
                json = await client.GetStringAsync(url);
            }
            catch
            {
                ViewBag.Error = "Unable to call API. Check internet or URL.";
                return View(model: null);
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            OmdbResponse result;

            try
            {
                result = JsonSerializer.Deserialize<OmdbResponse>(json, options);
            }
            catch
            {
                ViewBag.Error = "Invalid response from API.";
                return View(model: null);
            }

            if (result == null || result.Search == null)
            {
                ViewBag.Error = result?.Error ?? "No results found.";
                return View(model: null);
            }

            return View(result.Search); // pass List<OmdbSearchResult> to view
        }
        // GET: /Movies/Details?id=tt0372784
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return RedirectToAction("Index");

            string apiKey = "458b555b";
            string url = $"http://www.omdbapi.com/?apikey={apiKey}&i={id}&plot=full";

            using var client = new HttpClient();
            string json;
            try
            {
                json = await client.GetStringAsync(url);
            }
            catch
            {
                ViewBag.Error = "Unable to call API. Check internet or URL.";
                return View(model: null);
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var movie = JsonSerializer.Deserialize<OmdbMovieDetails>(json, options);

            if (movie == null || movie.Title == null)
            {
                ViewBag.Error = "Movie details not found.";
                return View(model: null);
            }

            return View(movie); // pass detailed movie model
        }

    }
}
