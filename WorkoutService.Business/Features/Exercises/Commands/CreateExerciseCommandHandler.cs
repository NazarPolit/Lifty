using AutoMapper;
using Azure.Core;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using WorkoutService.Business.DTOs;
using WorkoutService.Data.Models;
using WorkoutService.Data.Repositories;

namespace WorkoutService.Business.Features.Exercises.Commands
{
    public class CreateExerciseCommandHandler
        :IRequestHandler<CreateExerciseCommand, ExerciseDto>
    {
        private readonly IExerciseRepository _exerciseRepository;
        private readonly IMapper _mapper;

        public CreateExerciseCommandHandler(
            IExerciseRepository exerciseRepository, 
            IMapper mapper)
        {
            _exerciseRepository = exerciseRepository;
            _mapper = mapper;
        }

        public async Task<ExerciseDto> Handle(
            CreateExerciseCommand request,
            CancellationToken cancellationToken)
        {
            var newExercise = new Exercise
            {
                Name = request.Name,
                Description = request.Description
            };

            await _exerciseRepository.AddExerciseAsync(newExercise);
            await _exerciseRepository.SaveChangesAsync();

            var result = _mapper.Map<ExerciseDto>(newExercise);

            return result;
        }
    }
}
