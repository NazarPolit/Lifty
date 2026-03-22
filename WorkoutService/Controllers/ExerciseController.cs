using MediatR;
using Microsoft.AspNetCore.Mvc;
using WorkoutService.Business.Features.Exercises.Commands;
using WorkoutService.Business.Features.Exercises.Queries;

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

        [HttpGet]
        public async Task<IActionResult> GetAllExercises()
        {
            var result = await Mediator.Send(new GetAllExercisesQuery());

            return Ok(result);
        }
    }
}
