using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WorkoutService.Data.Context;
using WorkoutService.Data.Models;

namespace WorkoutService.Data.Repositories
{
    public class ExerciseRepository : IExerciseRepository
    {
        private readonly WorkoutDbContext _context;

        public ExerciseRepository(WorkoutDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Exercise>> GetAllExercisesAsync()
        {
            return await _context.Exercises
                .Include(e => e.ExerciseMuscles)
                .ThenInclude(em => em.Muscle)
                .ToListAsync();
        }

        public async Task<Exercise?> GetExerciseByIdAsync(Guid id)
        {
            return await _context.Exercises
                .Include(e => e.ExerciseMuscles)
                .ThenInclude(em => em.Muscle)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task AddExerciseAsync(Exercise exercise)
        {
            await _context.Exercises.AddAsync(exercise);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
