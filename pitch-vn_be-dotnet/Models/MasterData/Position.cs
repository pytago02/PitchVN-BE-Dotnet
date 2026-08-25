using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace pitch_vn_be_dotnet.Models.MasterData
{
    [Table("positions")]
    public class Position : BaseMasterData
    {
        [Column("group_id")]
        public Guid GroupId { get; set; }
    }
}
