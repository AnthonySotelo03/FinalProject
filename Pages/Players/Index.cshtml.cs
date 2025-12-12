using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FinalProject.Models;

namespace FinalProject.Pages.Players


{
    public class IndexModel : PageModel
    {
        private readonly FinalProject.Models.AppDbContext _context;

        public IndexModel(FinalProject.Models.AppDbContext context)
        {
            _context = context;
        }

        public IList<Player> Player { get;set; } = default!;

        //Pagination support
        [BindProperty(SupportsGet = true)]
        public int PageNum {get; set;} = 1;
        public int PageSize {get; set;} = 10;
        public int TotalPages {get; set;}

        // Sorting support
        [BindProperty(SupportsGet = true)]
        public string CurrentSort {get; set;} = string.Empty;

        // Search support
        [BindProperty(SupportsGet = true)]
        public string CurrentSearch {get; set;} = string.Empty;

        public async Task OnGetAsync()
        {
            Player = await _context.Players.ToListAsync();

            TotalPages = (int)Math.Ceiling(_context.Players.Count() / (double)PageSize);
    
            Player = await _context.Players.Include(p => p.PlayerStats   !).ThenInclude(ps => ps.Stats)
            .Skip((PageNum-1)*PageSize).Take(PageSize).ToListAsync(); 


            var query = _context.Players.Include(p => p.PlayerStats!).ThenInclude(ps => ps.Stats).Select(p => p);

            if (!string.IsNullOrEmpty(CurrentSearch))
{
            query = query.Where(p => p.FullName.ToUpper().Contains(CurrentSearch.ToUpper()));
}

            switch (CurrentSort)
            {
                case "first_asc":
                    query = query.OrderBy(p => p.FullName);
                    break;
                case "first_desc":
                    query = query.OrderByDescending(p => p.FullName);
                    break;
            }

            TotalPages = (int)Math.Ceiling(query.Count() / (double)PageSize);

            Player = await query.Skip((PageNum-1)*PageSize).Take(PageSize).ToListAsync();
        }
    }
}
