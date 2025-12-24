using bt;
using System.Data.Entity;

namespace bt
{
    public class SchoolContext : DbContext
    {
        public SchoolContext() : base("name=SchoolDB") { }

        public DbSet<Student> Students { get; set; }
    }
}
