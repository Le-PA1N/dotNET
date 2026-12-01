using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VolchukRazorGames;
using VolchukRazorGames.Models;


namespace VolchukRazorGames.Pages.Catalog
{
    [AllowAnonymous]
    public class DetailsModel : PageModel
    {
        private readonly VolchukRazorGamesContext _context;
        public DetailsModel(VolchukRazorGamesContext context) => _context = context;


        public Game? Game { get; private set; }


        public async Task<IActionResult> OnGetAsync(int id)
        {
            Game = await _context.Game.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (Game == null) return NotFound();
            return Page();
        }
    }
}
