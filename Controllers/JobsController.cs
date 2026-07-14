namespace JobApi.Controllers;

using Microsoft.AspNetCore.Mvc;
using JobApi.Models;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetJbos()
    {
        var jobs = new List<Job>
        {
            new Job {JobId =1, JobTitile="Frontend Developer", JobSkill="Html, css"},
            new Job {JobId =2, JobTitile="React Developer", JobSkill="React, Html, css"},
            new Job {JobId =3, JobTitile="Dot ner Developer", JobSkill=".net, Html, css"},
            new Job {JobId =4, JobTitile="Angular Developer", JobSkill="Angular, Html,a css"}

        };
        return Ok(jobs);

    }
}