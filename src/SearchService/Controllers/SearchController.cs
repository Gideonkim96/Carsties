using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Entities;
using SearchService.Models;
using SearchService.PequestHelpers;

namespace SearchService.Controllers
{
    [ApiController]
    [Route("api/search")]
    public class SearchController : ControllerBase

    {
        [HttpGet]
        public async Task<ActionResult<List<Items>>> SearchItems([FromQuery] SearchParams searchParams)
        {
            var query = DB.PagedSearch<Items, Items>();
            if (!string.IsNullOrEmpty(searchParams.SearchTerm))
            {
                query.Match(Search.Full, searchParams.SearchTerm).SortByTextScore();
            }
            query = searchParams.OrderBy switch
            {
                "make" => query.Sort(x => x.Ascending(y => y.Make)),
                "new" => query.Sort(x => x.Descending(y => y.CreatedTime)),
                "year" => query.Sort(x => x.Ascending(y => y.Year)),
                _ => query.Sort(x => x.Ascending(y => y.AuctionEndTime)),
            };

            query = searchParams.FilterBy switch
            {
                "finished" => query.Match(x => x.AuctionEndTime < DateTime.UtcNow),
                "ending" => query.Match(x => x.AuctionEndTime >= DateTime.UtcNow.AddHours(1)
                && x.AuctionEndTime <= DateTime.UtcNow),
                _ => query.Match(x => x.AuctionEndTime >= DateTime.UtcNow),
            };

            if (!string.IsNullOrEmpty(searchParams.Seller))
            {
                query.Match(x => x.Seller == searchParams.Seller);
            }
            if (!string.IsNullOrEmpty(searchParams.Winner))
            {
                query.Match(x => x.Winner == searchParams.Winner);
            }

            query.PageNumber(searchParams.PageNumber);
            query.PageSize(searchParams.PageSize);
            var results = await query.ExecuteAsync();

            return Ok(new
            {
                results = results.Results,
                pageCount = results.PageCount,
                totalCount = results.TotalCount,
            });
        }
    }
}