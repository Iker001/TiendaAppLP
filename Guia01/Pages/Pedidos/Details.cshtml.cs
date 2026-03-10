using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Guia01.entidades;

namespace Guia01.Pages.Pedidos
{
    public class DetailsModel : PageModel
    {
        private readonly Guia01.entidades.AppDbContext _context;

        public DetailsModel(Guia01.entidades.AppDbContext context)
        {
            _context = context;
        }

        public Pedido Pedido { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos.FirstOrDefaultAsync(m => m.Id == id);

            if (pedido is not null)
            {
                Pedido = pedido;

                return Page();
            }

            return NotFound();
        }
    }
}
