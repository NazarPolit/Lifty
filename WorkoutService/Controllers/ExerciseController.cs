using MediatR;
using Microsoft.AspNetCore.Mvc;
using WorkoutService.Business.Features.Exercises.Commands;

namespace WorkoutService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExerciseController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> CreateExercise([FromBody] CreateExerciseCommand command)
        {
            var result = await Mediator.Send(command);

            return Ok(result);
        }
    }
}
