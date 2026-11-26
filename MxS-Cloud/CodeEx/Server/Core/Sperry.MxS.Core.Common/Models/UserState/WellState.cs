using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sperry.MxS.Core.Common.Models.UserState
{
    /// <summary>
    /// WellState - Child table storing well-specific user settings
    /// </summary>
    [Table("WellState")]
    public class WellState
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        [Required]
        public Guid UserStateId { get; set; }

        [Required]
        public Guid WellId { get; set; }

        /// <summary>
        /// Well-specific settings JSON (runs, charts, surveys, uncertainty)
        /// </summary>
        public string StateJson { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public DateTime LastUpdated { get; set; }

        [ForeignKey("UserStateId")]
        public virtual UserState UserState { get; set; }

        public WellState()
        {
            Id = Guid.NewGuid();
            CreatedDate = DateTime.UtcNow;
            LastUpdated = DateTime.UtcNow;
        }
    }
}
