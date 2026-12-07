
using Microsoft.AspNetCore.Mvc;
using JobsApi.Models;

namespace JobsApi.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController : ControllerBase
{
    private static List<Job> Jobs = new()
    {
        new Job
        {
            Id = 1,
            Title = "Senior React Developer",
            Type = "Full-Time",
            Description = "Frontend developer with React experience.",
            Location = "Boston, MA",
            Salary = "$70K - $80K",
            Company = new Company
            {
                Id = 1,
                Name = "NewTek Solutions",
                Description = "Technology company.",
                ContactEmail = "contact@teksolutions.com",
                ContactPhone = "555-555-5555"
            }
        },
        new Job
        {
            Id = 2,
            Title = "Front-End Engineer",
            Type = "Full-Time",
            Description = "Developer specialized in frontend.",
            Location = "Miami, FL",
            Salary = "$70K - $80K",
            Company = new Company
            {
                Id = 2,
                Name = "Veneer Solutions",
                Description = "Creative agency.",
                ContactEmail = "contact@loremipsum.com",
                ContactPhone = "555-555-5555"
            }
        },
        new Job
        {
            Id = 3,
            Title = "React.js Developer",
            Type = "Part-Time",
            Description = "React developer for web applications.",
            Location = "Brooklyn, NY",
            Salary = "$60K - $70K",
            Company = new Company
            {
                Id = 3,
                Name = "Dolor Cloud",
                Description = "Digital solutions company.",
                ContactEmail = "contact@dolorsitamet.com",
                ContactPhone = "555-555-5555"
            }
        }
    };

    // Validar los datos de un empleo
    private List<string> ValidateJob(Job job)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(job.Title))
            errors.Add("El título es obligatorio.");

        if (string.IsNullOrWhiteSpace(job.Type))
            errors.Add("El tipo de empleo es obligatorio.");

        if (string.IsNullOrWhiteSpace(job.Location))
            errors.Add("La ubicación es obligatoria.");

        if (string.IsNullOrWhiteSpace(job.Salary))
            errors.Add("El salario es obligatorio.");

        if (job.Company == null)
        {
            errors.Add("La empresa es obligatoria.");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(job.Company.Name))
                errors.Add("El nombre de la empresa es obligatorio.");

            if (string.IsNullOrWhiteSpace(job.Company.ContactEmail) ||
                !job.Company.ContactEmail.Contains("@") ||
                !job.Company.ContactEmail.Contains("."))
            {
                errors.Add("El correo de contacto no es válido.");
            }
        }

        return errors;
    }

    // GET: api/jobs?page=1&limit=10
    [HttpGet]
    public IActionResult GetAll(int page = 1, int limit = 10)
    {
        if (page < 1)
            return BadRequest(new { message = "La página debe ser mayor que 0." });

        if (limit < 1 || limit > 50)
            return BadRequest(new { message = "El límite debe estar entre 1 y 50." });

        var total = Jobs.Count;

        var jobs = Jobs
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToList();

        return Ok(new
        {
            data = jobs,
            page,
            limit,
            total,
            totalPages = (int)Math.Ceiling(total / (double)limit)
        });
    }

    // GET: api/jobs/1
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var job = Jobs.FirstOrDefault(j => j.Id == id);

        if (job == null)
            return NotFound(new { message = "Empleo no encontrado." });

        return Ok(job);
    }

    // POST: api/jobs
    [HttpPost]
    public IActionResult Create(Job job)
    {
        var errors = ValidateJob(job);

        if (errors.Count > 0)
            return BadRequest(new { errors });

        job.Id = Jobs.Count == 0 ? 1 : Jobs.Max(j => j.Id) + 1;

        Jobs.Add(job);

        return CreatedAtAction(
            nameof(GetById),
            new { id = job.Id },
            job
        );
    }

    // PUT: api/jobs/1
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Job updatedJob)
    {
        var job = Jobs.FirstOrDefault(j => j.Id == id);

        if (job == null)
            return NotFound(new { message = "Empleo no encontrado." });

        var errors = ValidateJob(updatedJob);

        if (errors.Count > 0)
            return BadRequest(new { errors });

        job.Title = updatedJob.Title;
        job.Type = updatedJob.Type;
        job.Description = updatedJob.Description;
        job.Location = updatedJob.Location;
        job.Salary = updatedJob.Salary;
        job.Company = updatedJob.Company;

        return Ok(job);
    }

    // DELETE: api/jobs/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var job = Jobs.FirstOrDefault(j => j.Id == id);

        if (job == null)
            return NotFound(new { message = "Empleo no encontrado." });

        Jobs.Remove(job);

        return NoContent();
    }
}
