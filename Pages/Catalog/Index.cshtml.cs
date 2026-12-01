using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VolchukRazorGames;
using VolchukRazorGames.Models;


namespace VolchukRazorGames.Pages.Catalog
{
    [AllowAnonymous] // публічна сторінка
    public class IndexModel : PageModel
    {
        private readonly VolchukRazorGamesContext _context;
        public IndexModel(VolchukRazorGamesContext context) => _context = context;


        public IList<Game> Games { get; private set; } = new List<Game>();


        // Пошук за назвою (опційно)
        [Microsoft.AspNetCore.Mvc.BindProperty(SupportsGet = true)]
        public string? q { get; set; }


        public async Task OnGetAsync()
        {
            var query = _context.Game.AsNoTracking();


            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(m => m.Title.Contains(q));
            }


            Games = await query
                .OrderBy(m => m.Title)
                .ToListAsync();
        }
    }
}
