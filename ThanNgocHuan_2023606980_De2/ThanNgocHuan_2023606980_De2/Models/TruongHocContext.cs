using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace ThanNgocHuan_2023606980_De2.Models
{
    public partial class TruongHocContext : DbContext
    {
        public TruongHocContext()
            : base("name=TruongHocContext")
        {
        }

        public virtual DbSet<lophoc> lophocs { get; set; }
        public virtual DbSet<sinhvien> sinhviens { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
