using Microsoft.EntityFrameworkCore;

namespace AngularDotnetCore.Data
{
    public class DataSeedHelper
    {
        private readonly DataCollection dbContext;
        public DataSeedHelper(DataCollection dbContext) 
        {
            this.dbContext = dbContext;
        }
        public void InsertData()
        {
           if (!dbContext.Users.Any())
           {
               dbContext.Users.AddRange(
                   new Entities.UserDetails { UserName = "User1" },
                   new Entities.UserDetails { UserName = "User2" },
                   new Entities.UserDetails { UserName = "User3" }
               );  
               dbContext.SaveChanges();
            }
        }
    }
}
