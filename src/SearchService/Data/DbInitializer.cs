using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Entities;
using SearchService.Models;

namespace SearchService.Data
{
    public class DbInitializer
    {
        public static async Task InitDb(WebApplication app)
        {
            // Database initialization logic here
            await DB.InitAsync("SearchDB", MongoClientSettings
            .FromConnectionString(
                app.Configuration.GetConnectionString("MongoDBConnection")));

            await DB.Index<SearchService.Models.Items>()
                .Key(item => item.Make, KeyType.Text)
                .Key(item => item.Model, KeyType.Text)
                .Key(item => item.Year, KeyType.Text)
                .Key(item => item.Color, KeyType.Text)
                .Key(item => item.Mileage, KeyType.Text)
                .CreateAsync();

            var count = await DB.CountAsync<Items>();
            using var scope = app.Services.CreateScope();
            var httpClient = scope.ServiceProvider.GetRequiredService<Services.AuctionSvcHttpClient>();
            var items = await httpClient.GetItemsForSearchDb();

            if (count == 0 && items != null && items.Count > 0)
            {
                await DB.SaveAsync(items);
            }
        }
    }
}