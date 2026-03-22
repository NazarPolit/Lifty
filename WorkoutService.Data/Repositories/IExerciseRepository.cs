using System;
using System.Collections.Generic;
using System.Text;
using WorkoutService.Data.Models;

namespace WorkoutService.Data.Repositories
{
    public interface IExerciseRepository
    {
        Task<IEnumerable<Exercise>> GetAllExercisesAsync();
        Task<Exercise?> GetExerciseByIdAsync(Guid id);
        Task AddExerciseAsync(Exercise exercise);
        Task SaveChangesAsync();
    }
}
