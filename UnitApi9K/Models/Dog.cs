using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace UnitApi9K.Models
{
    [Index(nameof(MicrochipId),IsUnique = true)]
    public class Dog
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]

        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Breed { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]

        public string MicrochipId { get; set; } = string.Empty;

        [Required]
         //לאכוף זמן עבר
        public DateTime DateOfBirth { get; set; }
        
        [Required]
        [AllowedValues("ExplosiveDetection", "NarcoticsDetection", "Tracking", "Attack", "Search")]
        public string Specialty { get; set; } = string.Empty;

        [AllowedValues("Active", "InTraining", "Retired","")] //לשנות ביצירה אם אין כלום

        public string Status { get; set; } =  "InTraining";


        public int? HandlerId { get; set; }
        public Handler Handler { get; set; } = null!;

        public ICollection<TrainingSession> TrainingSessions = new List<TrainingSession>();

    }
}
