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
    public class IndexModel : PageModel
    {
        private readonly Guia01.entidades.AppDbContext _context;

        public IndexModel(Guia01.entidades.AppDbContext context)
        {
            _context = context;
        }

        public IList<Pedido> Pedido { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Pedido = await _context.Pedidos.ToListAsync();
        }
    }
}
