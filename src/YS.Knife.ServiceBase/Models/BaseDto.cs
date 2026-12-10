using System.ComponentModel.DataAnnotations;

namespace YS.Knife.Service
{
    //[Obsolete("use CreationAuditedDto")]
    public record BaseDto<TKey> : IdDto<TKey>
    {
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm:ss}")]
        [Display(Name = "创建时间", Order = 99999)]
        public DateTime CreateTime { get; set; }
        [Display(Name = "创建人", Order = 99998)]
        public string CreateUser { get; set; }
    }

    public record CreationAuditedDto<TKey> : IdDto<TKey>
    {
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm:ss}")]
        [Display(Name = "创建时间", Order = 99999)]
        DateTimeOffset CreationTime { get; set; }
        [Display(Name = "创建人", Order = 99998)]
        string Creator { get; set; }
    }
}
