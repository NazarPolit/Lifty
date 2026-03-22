using System;
using System.Collections.Generic;
using System.Text;

namespace WorkoutService.Data.Models
{
    public class Muscle
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsFront { get; set; }

        public ICollection<ExerciseMuscle> ExerciseMuscles { get; set; } = new List<ExerciseMuscle>();
    }
}
