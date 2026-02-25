using Microsoft.EntityFrameworkCore;
using Индигра.Models;

namespace Индигра.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<PriceTable> PriceTables { get; set; }
        public DbSet<PriceTableRow> PriceTableRows { get; set; }
        public DbSet<PriceTableColumn> PriceTableColumns { get; set; }
        public DbSet<PriceTableCell> PriceTableCells { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure PriceTable
            modelBuilder.Entity<PriceTable>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TableName).IsRequired().HasMaxLength(100);
                entity.HasMany(e => e.Rows)
                    .WithOne(r => r.Table)
                    .HasForeignKey(r => r.TableId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.Columns)
                    .WithOne(c => c.Table)
                    .HasForeignKey(c => c.TableId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure PriceTableRow
            modelBuilder.Entity<PriceTableRow>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Table)
                    .WithMany(t => t.Rows)
                    .HasForeignKey(e => e.TableId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.Cells)
                    .WithOne(c => c.Row)
                    .HasForeignKey(c => c.RowId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure PriceTableColumn
            modelBuilder.Entity<PriceTableColumn>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Header).IsRequired().HasMaxLength(200);
                entity.HasOne(e => e.Table)
                    .WithMany(t => t.Columns)
                    .HasForeignKey(e => e.TableId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.Cells)
                    .WithOne(c => c.Column)
                    .HasForeignKey(c => c.ColumnId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure PriceTableCell
            modelBuilder.Entity<PriceTableCell>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Row)
                    .WithMany(r => r.Cells)
                    .HasForeignKey(e => e.RowId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Column)
                    .WithMany(c => c.Cells)
                    .HasForeignKey(e => e.ColumnId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Уникальный индекс для комбинации RowId и ColumnId
                entity.HasIndex(e => new { e.RowId, e.ColumnId }).IsUnique();
            });


            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Создаем начальную таблицу прайс-листа
            var priceTable = new PriceTable
            {
                Id = 1,
                TableName = "Цены на бетон и растворы",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            modelBuilder.Entity<PriceTable>().HasData(priceTable);

            // Создаем колонки
            var columns = new[]
            {
                new PriceTableColumn { Id = 1, TableId = 1, Header = "Марка бетона", OrderIndex = 0, ColumnType = "text", Width = 150 },
                new PriceTableColumn { Id = 2, TableId = 1, Header = "Цена за м³", OrderIndex = 1, ColumnType = "currency", Width = 120 },
                new PriceTableColumn { Id = 3, TableId = 1, Header = "Марка раствора", OrderIndex = 2, ColumnType = "text", Width = 150 },
                new PriceTableColumn { Id = 4, TableId = 1, Header = "Цена за м³", OrderIndex = 3, ColumnType = "currency", Width = 120 }
            };

            modelBuilder.Entity<PriceTableColumn>().HasData(columns);

            // Создаем строки
            var rows = new[]
            {
                new PriceTableRow { Id = 1, TableId = 1, OrderIndex = 0 },
                new PriceTableRow { Id = 2, TableId = 1, OrderIndex = 1 },
                new PriceTableRow { Id = 3, TableId = 1, OrderIndex = 2 },
                new PriceTableRow { Id = 4, TableId = 1, OrderIndex = 3 },
                new PriceTableRow { Id = 5, TableId = 1, OrderIndex = 4 },
                new PriceTableRow { Id = 6, TableId = 1, OrderIndex = 5 },
                new PriceTableRow { Id = 7, TableId = 1, OrderIndex = 6 }
            };

            modelBuilder.Entity<PriceTableRow>().HasData(rows);

            // Создаем ячейки с данными
            var cells = new List<PriceTableCell>();
            int cellId = 1;

            var cellData = new[,]
            {
                { "Бетон М100", "215 руб.", "Раствор М50", "215 руб." },
                { "Бетон М150", "225 руб.", "Раствор М75", "225 руб." },
                { "Бетон М200", "235 руб.", "Раствор М100", "235 руб." },
                { "Бетон М250", "245 руб.", "Раствор М150", "245 руб." },
                { "Бетон М300", "255 руб.", "Раствор М200", "255 руб." },
                { "Бетон М350", "265 руб.", "Раствор М250", "265 руб." },
                { "Бетон М400", "275 руб.", "", "" }
            };

            for (int row = 0; row < rows.Length; row++)
            {
                for (int col = 0; col < columns.Length; col++)
                {
                    var value = cellData[row, col];
                    var style = "";
                    
                    if (col == 0 || col == 2) // Первая и третья колонки - жирный шрифт
                        style = "font-weight: bold;";

                    cells.Add(new PriceTableCell
                    {
                        Id = cellId++,
                        RowId = rows[row].Id,
                        ColumnId = columns[col].Id,
                        Value = value,
                        Style = style
                    });
                }
            }

            modelBuilder.Entity<PriceTableCell>().HasData(cells);

        }
    }
}
