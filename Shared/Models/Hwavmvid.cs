using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Oqtane.Models;

namespace Mihcelle.Module.Hwavmvid.Models
{
    [Table("MihcelleHwavmvid")]
    public class Hwavmvid : ModelBase
    {
        [Key]
        public int HwavmvidId { get; set; }
        public int ModuleId { get; set; }
        public string Name { get; set; }
    }
}
