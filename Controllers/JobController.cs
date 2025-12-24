using Job.Models;
using Job.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.Controllers
{
    [ApiController]
    [Route("api/jobs")]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _service;
        private readonly IJobApplicationService _jobservice;

        public JobsController(IJobService service, IJobApplicationService jobservice)
        {
            _service = service;
            _jobservice=jobservice;
        }

        [HttpGet ("GetJobs")]
        public IActionResult GetJobs()
        {
            return Ok(_service.GetJobs());
        }

        [HttpPost]
        public IActionResult CreateJob(JobCreateDto dto)
        {
            _service.CreateJob(dto);
            return Ok("Job created");
        }
        [HttpPost("apply")]
        public IActionResult Apply(int jobId, int jobSeekerId)
        {
            _jobservice.ApplyJob(jobId, jobSeekerId);
            return Ok(new { message = "Job applied successfully" });
        }

        [HttpGet("applied/{jobSeekerId}")]
        public IActionResult AppliedJobs(int jobSeekerId)
        {
            return Ok(_jobservice.GetAppliedJobs(jobSeekerId));
        }
    }
}
