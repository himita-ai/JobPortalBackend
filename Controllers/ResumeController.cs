using Job.Models;
using Job.Services.Interface;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Controllers
{
    [ApiController]
    [Route("api/resume")]
    public class ResumeController : ControllerBase
    {
        private readonly IResumeService _service;
        private readonly IWebHostEnvironment _env;
     

        public ResumeController(IResumeService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }
        [HttpPost("upload")]
        public IActionResult UploadResume([FromForm] ResumeUploadDto dto)
        {
            _service.UploadResume(dto, _env.WebRootPath);
            return Ok(new { message = "Resume uploaded successfully" });
        }

        [HttpGet("has-resume/{userId}")]
        public IActionResult HasResume(int userId)
        {
            var result = _service.HasResume(userId);
            return Ok(new { hasResume = result });
        }



    }
}
