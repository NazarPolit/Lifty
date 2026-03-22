using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using WorkoutService.Business.DTOs;
using WorkoutService.Data.Models;

namespace WorkoutService.Business.Features.Exercises.Commands
{
    public class CreateExerciseCommand : IRequest<ExerciseDto>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
