using FinTrack.Domain.Entities.Auth;
using FinTrack.Domain.Entities.RecordStamp;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Domain.Entities.Account
{
    public class Savings
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [MaxLength(150)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 9999999999999999.99)]
        public decimal TargetAmount { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 9999999999999999.99)]
        public decimal CurrentAmount {  get; set; } = 0;

        [Required]
        [DataType(DataType.Date)]
        public DateTime TargetDate { get; set; }

        [NotMapped]
        public bool IsCompleted => CurrentAmount >= TargetAmount;

        [Required]
        public TimeStamp TimeStamp { get; set; }

        [Required]
        public AuditStamp AuditStamp { get; set; }


        // navigation
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }
    }
}
