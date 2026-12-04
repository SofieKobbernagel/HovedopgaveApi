using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestBlaaBogLib;

namespace HovedopgaveApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlaaBogController : Controller
    {
        private readonly BlaaBogDBContext _dbContext;
        public BlaaBogController(BlaaBogDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("schools")]
        public IActionResult GetAllSchools()
        {
            var schools = _dbContext.Skole
                .Include(s => s.Navn )
                .Include(s => s.Email)
                .Include(s => s.Telefon)
                .Include(s => s.Image)
                .Include(s => s.HjemmesideLink)
                .Include(s => s.City)
                .ToList();
            return Ok(schools);
        }

		[HttpGet("employees")]
		public IActionResult GetSchoolEmployees()
		{
			var employees = _dbContext.Employee
				.Include(e => e.Role)
				.ToList();
			return Ok(employees);
		}

		[HttpGet("secretariat")]
        public IActionResult GetSecretariat()
        {
            var secretary = _dbContext.Sekretariatet
                .Include(s => s.Role)
                .ToList();

            return Ok(secretary);
        }

        [HttpGet("board")]
        public IActionResult GetBoardMembers()
        {
            var boardMembers = _dbContext.BoardMember
                .Include(s => s.Role)
                .ToList();

            return Ok(boardMembers);
        }
    }
}
