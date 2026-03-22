using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using WorkoutService.Business.DTOs;
using WorkoutService.Data.Repositories;

namespace WorkoutService.Business.Features.Exercises.Queries
{
    public class GetAllExercisesQueryHandler 
        : IRequestHandler<GetAllExercisesQuery, IEnumerable<ExerciseDto>>
    {
        private readonly IExerciseRepository _exerciseRepository;
        private readonly IMapper _mapper;

        public GetAllExercisesQueryHandler(
            IExerciseRepository exerciseRepository,
            IMapper mapper)
        {
            _exerciseRepository = exerciseRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ExerciseDto>> Handle(
            GetAllExercisesQuery request, 
            CancellationToken cancellationToken)
        {
            var exercises = await _exerciseRepository.GetAllExercisesAsync();

            return _mapper.Map<IEnumerable<ExerciseDto>>(exercises);
        }
    }
}
