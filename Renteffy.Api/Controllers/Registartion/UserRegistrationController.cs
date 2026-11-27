using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Renteffy.Application.DTOs.Registration.Request;
using Renteffy.Application.Interfaces.Authentication;
using Renteffy.Application.Interfaces.Registration;
using Renteffy.Shared.Response;
using Renteffy.Shared.Security;

namespace Renteffy.Api.Controllers.Registartion
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRegistrationController : ControllerBase
    {
        private readonly IUserRegistrationAapplication _userRegistrationAapplication;
        private readonly IUserAuthApplication _service;
        public UserRegistrationController(IUserRegistrationAapplication userRegistrationAapplication, IUserAuthApplication service)
        {
            _userRegistrationAapplication = userRegistrationAapplication;
            _service = service;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("UserRegister")]
        public async Task<ActionResult<ApiResponse<string>>> Register(UserRegistrationRequest request)
        {
            var result = await _userRegistrationAapplication.RegisterUserAsync(request);

            if (result == 1)
            {
                // Automatically login after successful registration
                var loginRequest = new LoginRequestDto
                {
                    UserId = request.Email,
                    Password = request.Password,
                    ClientType =request.ClientType
                };

                var loginResult = await _service.LoginAsync(loginRequest);

                if (loginResult == null)
                {
                    return Ok(new
                    {
                        Success = true,
                        Message = "User registered successfully, but automatic login failed. Please login manually."
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "User registered and logged in successfully.",
                    Data = loginResult
                });
            }
            else if (result == 2)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Already MobileNumber Existed."
                });
            }
            else if (result == 3)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Required field missing."
                });
            }
            else if (result == 0)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Already Registered."
                });
            }
            else
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Registration failed"
                });
            }

            //if (result == 1)
            //{
            //    return Ok(new ApiResponse<string> { Success = true, Message = "User registered successfully" });
            //}
            //else if (result == 2)
            //{
            //    return BadRequest(new ApiResponse<string> { Success = false, Message = "Already MobileNumber Existed." });
            //}
            //else if (result == 3)
            //{
            //    return BadRequest(new ApiResponse<string> { Success = false, Message = "Required field missing." });
            //}
            //else if (result == 0)
            //{
            //    return BadRequest(new ApiResponse<string> { Success = false, Message = "Already Registered." });
            //}
            //else
            //{
            //    return BadRequest(new ApiResponse<string> { Success = false, Message = "Registration failed" });
            //}
        }
    }
}
