using System.Data.Entity;
using Back_End_libros.Data;

namespace Back_End_libros.App_Start
{
    public class EntityFrameworkConfig
    {
        public static void Register()
        {
            Database.SetInitializer(
                new CreateDatabaseIfNotExists<ApplicationDbContext>()
            );
        }
    }
}