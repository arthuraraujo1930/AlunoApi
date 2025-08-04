using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AlunoApi.Models;

namespace AlunoApi.Data
{
    public class AlunoApiContext : DbContext
    {
        public AlunoApiContext (DbContextOptions<AlunoApiContext> options)
            : base(options)
        {
        }

        public DbSet<AlunoApi.Models.Aluno> Aluno { get; set; } = default!;
    }
}
