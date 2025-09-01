using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using BrevilleGames.Models;
using Xunit;

namespace BrevilleGames.Tests;

public class GamesApiTests : IClassFixture<CustomWebAppFactory>
{
    private readonly HttpClient _client;

    public GamesApiTests(CustomWebAppFactory factory)
    {
        _client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task GetAll_returns_seeded_games()
    {
        var games = await _client.GetFromJsonAsync<List<Game>>("/api/games");
        games.Should().NotBeNull();
        games!.Count.Should().BeGreaterThanOrEqualTo(2);
        games.Select(g => g.Title).Should().Contain(new[] { "FIFA 25", "Battlefield 4" });
    }

    [Fact]
    public async Task Post_creates_game_and_returns_201_with_location()
    {
        var newGame = new Game
        {
            Title = "Hades",
            Genre = "Roguelike",
            ReleaseYear = 2020,
            Price = 24.99m,
            InStock = true
        };

        var resp = await _client.PostAsJsonAsync("/api/games", newGame);
        resp.StatusCode.Should().Be(HttpStatusCode.Created);
        resp.Headers.Location.Should().NotBeNull();

        var created = await resp.Content.ReadFromJsonAsync<Game>();
        created.Should().NotBeNull();
        created!.Id.Should().BeGreaterThan(0);
        created.Title.Should().Be("Hades");

        var fetched = await _client.GetFromJsonAsync<Game>($"/api/games/{created.Id}");
        fetched!.Title.Should().Be("Hades");
    }

    [Fact]
    public async Task Put_updates_existing_game_and_returns_204()
    {
        var resp = await _client.PostAsJsonAsync("/api/games", new Game
        {
            Title = "Temp",
            Genre = "RPG",
            ReleaseYear = 2000,
            Price = 10m,
            InStock = false
        });
        var created = await resp.Content.ReadFromJsonAsync<Game>();

        created!.Title = "Temp (Updated)";
        created.Price = 12.50m;

        var put = await _client.PutAsJsonAsync($"/api/games/{created.Id}", created);
        put.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var fetched = await _client.GetFromJsonAsync<Game>($"/api/games/{created.Id}");
        fetched!.Title.Should().Be("Temp (Updated)");
        fetched.Price.Should().Be(12.50m);
    }

    [Fact]
    public async Task Delete_removes_game_and_returns_204_then_404_on_get()
    {
        var resp = await _client.PostAsJsonAsync("/api/games", new Game
        {
            Title = "DeleteMe",
            ReleaseYear = 2019,
            Price = 9.99m,
            InStock = true
        });
        var created = await resp.Content.ReadFromJsonAsync<Game>();

        var del = await _client.DeleteAsync($"/api/games/{created!.Id}");
        del.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var get = await _client.GetAsync($"/api/games/{created.Id}");
        get.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Post_with_invalid_model_returns_400_with_validation_errors()
    {
        var bad = new
        {
            title = "",
            genre = "X",
            releaseYear = 1500,
            price = -5,
            inStock = true
        };

        var resp = await _client.PostAsJsonAsync("/api/games", bad);
        resp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var payload = await resp.Content.ReadAsStringAsync();
        payload.Should().ContainAny("Title", "ReleaseYear", "Price");
    }
}
