using Microsoft.EntityFrameworkCore;

namespace mvcfull11.Models
{
    public partial class dbEntities : Microsoft.EntityFrameworkCore.DbContext
    {
        public dbEntities()
        {

        }
        public dbEntities(DbContextOptions<dbEntities> options) : base(options)
        {

        }
    }
}
