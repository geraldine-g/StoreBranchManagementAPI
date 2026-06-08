using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StoreManagementAPI1.Models;
using StoreManagementAppService;
using StoreManagementDataService;
using StoreManagementModels;

namespace StoreManagementAPI1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly BranchAppService _appService;

        public BranchController()
        {
            _appService = new BranchAppService(new BranchDBData());
        }

        //GET: api/branches
        [HttpGet]
        public ActionResult<IEnumerable<Branch>> GetAllBranches()
        {
            var branches = _appService.GetBranches();
            return Ok(branches);
        }

        //GET: api/branches/:id
        [HttpGet("{id:guid}")]
        public ActionResult<Branch> GetBranchById(Guid id)
        {
            var branch = _appService.GetBranches()
                .FirstOrDefault(b => b.BranchId == id);

            if (branch == null)
                return NotFound();

            return Ok(branch);
        }

        //POST: api/branches
        [HttpPost]
        public IActionResult CreateBranch([FromBody] BranchViewModel branch)
        {
            if (branch == null)
                return BadRequest("Branch data is required.");

            var newBranch = new Branch
            {
                BranchId = Guid.NewGuid(),
                BranchName = branch.BranchName,
                BranchLocation = branch.BranchLocation
            };

            _appService.AddBranch(newBranch);

            return CreatedAtAction(
                nameof(GetBranchById),
                new { id = newBranch.BranchId },
                newBranch);
        }

        //PATCH: api/branches/:id
        [HttpPatch("{id:guid}")]
        public IActionResult UpdateBranch(Guid id, [FromBody] BranchViewModel branch)
        {
            if (branch == null)
                return BadRequest("Branch data is required.");

            var existing = _appService.GetBranches()
                .FirstOrDefault(b => b.BranchId == id);

            if (existing == null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(branch.BranchName))
                existing.BranchName = branch.BranchName;

            if (!string.IsNullOrWhiteSpace(branch.BranchLocation))
                existing.BranchLocation = branch.BranchLocation;

            _appService.UpdateBranch(existing);

            return NoContent();
        }

        //DELETE: api/branches/:id
        [HttpDelete("{id:guid}")]
        public IActionResult DeleteBranch(Guid id)
        {
            var existing = _appService.GetBranches()
                .FirstOrDefault(b => b.BranchId == id);

            if (existing == null)
                return NotFound();

            _appService.RemoveBranch(id);

            return NoContent();
        }
    }
}
