using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CP4_FIAP.Models;
using Microsoft.EntityFrameworkCore;

namespace CP4_FIAP.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<RM98667_Fornecedor> Fornecedor { get; set; }

        public DbSet<RM98667_Pedido> Pedido { get; set; }

        public DbSet<RM98667_Produto> Produto { get; set; }

    }
}

