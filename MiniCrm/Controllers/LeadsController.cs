using Microsoft.AspNetCore.Mvc;
using MiniCrm.Data;
using MiniCrm.Models;
using System.Text.RegularExpressions;

namespace MiniCrm.Controllers
{
    [ApiController]
    [Route("api/leads")]
    public class LeadsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LeadsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetLeads()
        {
            var leads = _context.Leads.ToList();
            return Ok(leads);
        }

        [HttpPost]
        public IActionResult AddLead([FromBody] Lead newlead)
        {
            if (string.IsNullOrWhiteSpace(newlead.Name))
            {
                return BadRequest("Name is required.");
            }

            if (!string.IsNullOrWhiteSpace(newlead.Phone))
            {
                if (newlead.Phone.Length > 10)
                {
                    return BadRequest("Phone number must be a maximum of 10 digits.");
                }

                if (!Regex.IsMatch(newlead.Phone, @"^\d{1,10}$"))
                {
                    return BadRequest("Phone number must contain digits only.");
                }
            }

            if (string.IsNullOrWhiteSpace(newlead.Status))
            {
                newlead.Status = "Active";
            }

            _context.Leads.Add(newlead);
            _context.SaveChanges();
            return Ok(newlead);
        }

        [HttpGet("{id}")]
        public IActionResult GetLeadById(int id)
        {
            var lead = _context.Leads.FirstOrDefault(l => l.Id == id);

            if (lead == null)
            {
                return NotFound("Lead Not Found");
            }
            return Ok(lead);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateLead(int id, Lead updatedLead)
        {
            var lead = _context.Leads.FirstOrDefault(l => l.Id == id);
            if (lead == null)
            {
                return NotFound("Lead Not Found");
            }
            lead.Name = updatedLead.Name;
            lead.Phone = updatedLead.Phone;
            lead.Status = updatedLead.Status;

            _context.SaveChanges();

            return Ok(lead);
        }

        [HttpDelete("{id}")]
        public IActionResult deleteLead(int id)
        {
            var lead = _context.Leads.FirstOrDefault(l => l.Id == id);
            if (lead == null)
            {
                return NotFound("Lead Not Found");
            }
            _context.Remove(lead);
            _context.SaveChanges();

            return Ok("Lead Deleted Successfully");
        }
    }
}
