using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApiLibrary.Models;

namespace WebApiLibrary.Data
{
    public class WebApiLibraryContext : DbContext
    {
        public WebApiLibraryContext (DbContextOptions<WebApiLibraryContext> options)
            : base(options)
        {
        }

        public DbSet<WebApiLibrary.Models.Book> Book { get; set; } = default!;
    }
}
