using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using WorkoutService.Business.DTOs;

namespace WorkoutService.Business.Features.Exercises.Queries
{
    public class GetAllExercisesQuery : IRequest<IEnumerable<ExerciseDto>>
    {
    }
}
