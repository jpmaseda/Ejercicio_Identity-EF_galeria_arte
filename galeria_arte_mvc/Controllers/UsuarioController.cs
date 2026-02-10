using galeria_arte_mvc.Data;
using galeria_arte_mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

namespace galeria_arte_mvc.Controllers
{
    [Authorize (Roles = Roles.Admin)]
    public class UsuarioController : Controller
    {
        private readonly GaleriaDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public UsuarioController(GaleriaDbContext context, RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var adminId = await _context.Roles.Where(r => r.Name == "admin")
                .Select(r => r.Id)
                .SingleOrDefaultAsync();

            var usuarios = await _context.Users
                .Select(u => new UsuarioVM
                {
                    Id = u.Id,
                    Email = u.Email,
                    EsAdmin = _context.UserRoles.Any(ur => ur.RoleId == adminId && ur.UserId == u.Id)
                })
                .ToListAsync();

            return View(usuarios);
        }

        public async Task<IActionResult> PermisoAdmin(UsuarioVM vm)
        {
            var usuario = await _context.Users.FindAsync(vm.Id);
            if (usuario == null)
                return NotFound();

            var admins = await _userManager.GetUsersInRoleAsync("Admin");

            bool esUltimoAdmin = admins.Count == 1 && admins.Any(a => a.Id == vm.Id);

            if (esUltimoAdmin)
            {
                TempData["Error"] =
                    "No podés quitar el rol de administrador porque tiene que quedar al menos uno.";
                return RedirectToAction(nameof(Index));
            }

            if (!await _roleManager.RoleExistsAsync("Admin"))
                await _roleManager.CreateAsync(new IdentityRole("Admin"));

            if (vm.EsAdmin)
                await _userManager.RemoveFromRoleAsync(usuario, "Admin");
            else
                await _userManager.AddToRoleAsync(usuario, "Admin");

            return RedirectToAction(nameof(Index));
        }

    }
}
