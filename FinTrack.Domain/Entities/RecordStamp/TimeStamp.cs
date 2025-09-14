using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Domain.Entities.RecordStamp
{
    public class TimeStamp
    {
        [DataType(DataType.Date)]
        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; } 

        [DataType(DataType.Date)]
        [Column("UpdatedDate")]
        public DateTime? UpdatedDate { get; set; }
    }
}
