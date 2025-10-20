using AutoInsight.DashboardAPI.Models;
using AutoInsight.DashboardAPI.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutoInsight.DashboardAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll() => Ok(DashboardRepository.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var dash = DashboardRepository.GetById(id);
            if (dash == null) return NotFound();
            return Ok(dash);
        }

        [HttpPost]
        public IActionResult Create(Dashboard dashboard)
        {
            var created = DashboardRepository.Add(dashboard);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Dashboard dashboard)
        {
            if (id != dashboard.Id) return BadRequest();
            DashboardRepository.Update(dashboard);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            DashboardRepository.Delete(id);
            return NoContent();
        }
    }
}
