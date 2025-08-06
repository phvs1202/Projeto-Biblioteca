using Biblioteca.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Infrastructure.Data
{
    public class BibliotecaContext : DbContext
    {
        public BibliotecaContext(DbContextOptions<BibliotecaContext> options)
            : base(options)
        {
        }

        public DbSet<Livro> Livros { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Emprestimo> Emprestimos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // LIVROS
            modelBuilder.Entity<Livro>(entity =>
            {
                entity.ToTable("Livros");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Titulo)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.Autor)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.ISBN)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(e => e.QuantidadeTotal)
                      .IsRequired();

                entity.Property(e => e.QuantidadeDisponivel)
                      .IsRequired();

                entity.HasOne(e => e.Categoria)
                      .WithMany()                     // sem navegação inversa em Categoria
                      .HasForeignKey(e => e.CategoriaId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // USUÁRIOS
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nome)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(e => e.Email)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(e => e.Telefone)
                      .HasMaxLength(20);
            });

            // CATEGORIAS
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.ToTable("Categorias");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nome)
                      .IsRequired()
                      .HasMaxLength(100);
            });

            // EMPRÉSTIMOS
            modelBuilder.Entity<Emprestimo>(entity =>
            {
                entity.ToTable("Emprestimos");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.DataEmprestimo)
                      .IsRequired();

                entity.Property(e => e.DataPrevistaDevolucao)
                      .IsRequired();

                entity.Property(e => e.DataDevolucao)
                      .IsRequired(false);

                entity.Property(e => e.Status)
                      .IsRequired();

                entity.HasOne(e => e.Usuario)
                      .WithMany()                     // sem navegação inversa em Usuario
                      .HasForeignKey(e => e.UsuarioId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Livro)
                      .WithMany()                     // sem navegação inversa em Livro
                      .HasForeignKey(e => e.LivroId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
