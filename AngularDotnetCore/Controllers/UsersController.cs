using AngularDotnetCore.Data;
using AngularDotnetCore.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AngularDotnetCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController(DataCollection context) : Controller
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDetails>>> GetUsers()
        {
            var users =await context.Users.ToListAsync();
            if (users==null) return NotFound();
            return users;
        }
        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<UserDetails>>  GetUsers(int id)
        {
            var user =await context.Users.FindAsync(id);
            if (user == null) return NotFound();
            return user;
        }
    }
}
