using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Domain.Entities.RecordStamp
{
    public class AuditStamp
    {
        [Required]
        [MaxLength(50)]
        [Column("CreatedBy")]
        public string CreatedBy { get; set; }

        [MaxLength(50)]
        [Column("UpdatedBy")]
        public string? UpdatedBy { get; set; }
    }
}
