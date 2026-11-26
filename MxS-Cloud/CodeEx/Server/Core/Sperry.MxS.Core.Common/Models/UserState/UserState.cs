using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sperry.MxS.Core.Common.Models.UserState
{
    /// <summary>
    /// UserState - Parent table storing global user settings
    /// </summary>
    [Table("UserState")]
    public class UserState
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Email { get; set; }

        /// <summary>
        /// Global settings JSON (theme, home layout, dashboard preferences)
        /// </summary>
        public string StateJson { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public DateTime LastUpdated { get; set; }

        public UserState()
        {
            Id = Guid.NewGuid();
            CreatedDate = DateTime.UtcNow;
            LastUpdated = DateTime.UtcNow;
        }
    }
}
