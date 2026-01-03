using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data
{
    public partial class DBContext : DbContext
    {
        public DBContext(DbContextOptions<DBContext> options)
        : base(options)
        {
        }

        public virtual DbSet<STAnnualExports> STAnnualExports { get; set; }

        public virtual DbSet<STBasicStockDUGI_Lists> STBasicStockDUGI_Lists { get; set; }

        public virtual DbSet<STBasicStockDUs> STBasicStockDUs { get; set; }

        public virtual DbSet<STBasicStocks> STBasicStocks { get; set; }

        public virtual DbSet<STBreakdownLists> STBreakdownLists { get; set; }

        public virtual DbSet<STBreakdownSheetFileNames> STBreakdownSheetFileNames { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<STAnnualExports>(entity =>
            {
                entity.HasKey(e => e.ID).HasName("PK__STAnnual__3214EC27A6B457F9");

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.AmtCMT).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.BillOfLoading).HasMaxLength(100);
                entity.Property(e => e.Brand).HasMaxLength(100);
                entity.Property(e => e.CMT).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.Carrier).HasMaxLength(100);
                entity.Property(e => e.Color).HasMaxLength(100);
                entity.Property(e => e.Container).HasMaxLength(100);
                entity.Property(e => e.CostMat).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.CostMatFreight).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.CostProductFreight).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.DateBL).HasColumnType("datetime");
                entity.Property(e => e.DateDue).HasColumnType("datetime");
                entity.Property(e => e.Destination).HasMaxLength(255);
                entity.Property(e => e.ETD_CTG).HasColumnType("datetime");
                entity.Property(e => e.FOB).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.Factory).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.Invoice).HasMaxLength(100);
                entity.Property(e => e.LayoutBalEff).HasColumnType("decimal(18, 4)");
                entity.Property(e => e.MU).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.ProdOrder).HasMaxLength(100);
                entity.Property(e => e.PurchaseOrder).HasMaxLength(100);
                entity.Property(e => e.QtyPCS).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.QtyPackingCTN).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.Range).HasMaxLength(100);
                entity.Property(e => e.SAM).HasColumnType("decimal(18, 4)");
                entity.Property(e => e.SKUCode).HasMaxLength(255);
                entity.Property(e => e.SpecialWorkTime).HasColumnType("decimal(18, 4)");
                entity.Property(e => e.StyleCD).HasMaxLength(100);
                entity.Property(e => e.StyleName).HasMaxLength(255);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.Version).HasMaxLength(50);
                entity.Property(e => e.Week).HasMaxLength(20);
                entity.Property(e => e.Year).HasMaxLength(10);
            });

            modelBuilder.Entity<STBasicStockDUGI_Lists>(entity =>
            {
                entity.HasKey(e => e.BasicStockDUGINo).HasName("PK__STBasicS__2AE78BB93E69F9F6");

                entity.Property(e => e.BasicStockDUID).HasMaxLength(100);
                entity.Property(e => e.CreatedOn).HasColumnType("datetime");
                entity.Property(e => e.DateDUGI).HasColumnType("datetime");
                entity.Property(e => e.ProdInstCD).HasMaxLength(100);
                entity.Property(e => e.QtyDUGI).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.RCD).HasMaxLength(100);
                entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
            });

            modelBuilder.Entity<STBasicStockDUs>(entity =>
            {
                entity.HasKey(e => e.ID).HasName("PK__STBasicS__3214EC27AED6EA61");

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.BasicStockDUID).HasMaxLength(100);
                entity.Property(e => e.CloseMonth).HasMaxLength(10);
                entity.Property(e => e.CloseYear).HasMaxLength(10);
                entity.Property(e => e.CreatedOn).HasColumnType("datetime");
                entity.Property(e => e.IssuedMonth).HasMaxLength(10);
                entity.Property(e => e.IssuedYear).HasMaxLength(10);
                entity.Property(e => e.MatCD).HasMaxLength(100);
                entity.Property(e => e.Qty).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.StartMonth).HasMaxLength(10);
                entity.Property(e => e.StartYear).HasMaxLength(10);
                entity.Property(e => e.Unit).HasMaxLength(50);
                entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
            });

            modelBuilder.Entity<STBasicStocks>(entity =>
            {
                entity.HasKey(e => e.ID).HasName("PK__STBasicS__3214EC27C1A96A30");

                entity.Property(e => e.BasicStockCD).HasMaxLength(100);
                entity.Property(e => e.CloseMonth).HasMaxLength(10);
                entity.Property(e => e.CloseYear).HasMaxLength(10);
                entity.Property(e => e.CreatedOn).HasColumnType("datetime");
                entity.Property(e => e.MatCD).HasMaxLength(100);
                entity.Property(e => e.Qty).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.StartMonth).HasMaxLength(10);
                entity.Property(e => e.StartYear).HasMaxLength(10);
                entity.Property(e => e.Unit).HasMaxLength(50);
                entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
            });

            modelBuilder.Entity<STBreakdownLists>(entity =>
            {
                entity.HasKey(e => e.BreakdownNo).HasName("PK__STBreakd__B4C850ABDF7668C0");

                entity.Property(e => e.OperationSeq).HasMaxLength(100);
                entity.Property(e => e.PartsName).HasMaxLength(255);
                entity.Property(e => e.RealSAM).HasColumnType("decimal(18, 4)");
                entity.Property(e => e.SAM).HasColumnType("decimal(18, 4)");
                entity.Property(e => e.TypeOfMachine).HasMaxLength(100);
            });

            modelBuilder.Entity<STBreakdownSheetFileNames>(entity =>
            {
                entity.HasKey(e => e.ID).HasName("PK__STBreakd__3214EC27245BFF2B");

                entity.Property(e => e.FileName).HasMaxLength(255);
                entity.Property(e => e.StyleName).HasMaxLength(255);
                entity.Property(e => e.Year).HasMaxLength(10);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}