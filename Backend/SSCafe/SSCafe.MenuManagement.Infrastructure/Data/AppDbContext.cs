using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SSCafe.MenuManagement.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Menu> Menus { get; set; }
    }
}
