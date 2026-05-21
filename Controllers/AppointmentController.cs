using HospitalManagement.Application.Dtos;
using HospitalManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using System.Security.Claims;

namespace HospitalManagementApi.Controllers
{
    [Route("api/appointments")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {

        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [Authorize(Roles = ("Patient"))]
        [HttpPost]
        public async Task<IActionResult> Create(CreateAppointmentDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) {
                return Unauthorized();
            }
            int userId = int.Parse(userIdClaim.Value);
            await _appointmentService.CreateAppointmentAsync(dto, userId);
            return Ok("Appointment created successfully.");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetMyAppointments()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized();
            }
            int userId = int.Parse(userIdClaim.Value);
            var appointments = await _appointmentService.GetAppointmentsAsync(userId);
            return Ok(appointments);
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("doctor/my")]
        
        public async Task<IActionResult> GetDoctorAppointment()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if(userIdClaim== null)
            {
                return Unauthorized();
            }

            int userId = int.Parse(userIdClaim.Value);
            var result = await _appointmentService.GetDoctorAppointmentAsync(userId);
            return Ok(result);
        }
    }
}
