using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using WorkoutService.Business.DTOs;
using WorkoutService.Data.Models;

namespace WorkoutService.Business.Mappings
{
    public class ExerciseProfile : Profile
    {
        public ExerciseProfile()
        {
            CreateMap<Exercise, ExerciseDto>();
        }
    }
}
