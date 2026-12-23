using System.ComponentModel.DataAnnotations;
using YS.Knife.Service;

namespace YS.Knife.FileManager
{
    public interface ICloudFileManagerService : IDeleteApi<Guid>, ICreateApi<CreateFileDto<Guid>, Guid>
    {
        Task Rename(RenameFileDto<Guid> renameFileDto, CancellationToken cancellationToken = default);

        Task Move(MoveFileDto<Guid> moveFileDto, CancellationToken cancellationToken = default);

        Task<Guid[]> CreateFolder(CreateFolderDto<Guid>[] dtos, CancellationToken token = default);
    }
    public class CreateFileDto<T>
        where T : struct
    {
        [Required]
        [StringLength(128, MinimumLength = 1)]
        [RegularExpression(@"^[^\x00-\x1F\x7F<>:""/\\|?*\u0000-\u001F]+$", ErrorMessage = "文件名称不符合要求")]
        public string Name { get; set; }
        public string Key { get; set; }
        public string Url { get; set; }
        public long Size { get; set; }
        public T? ParentId { get; set; }
    }
    public class CreateFolderDto<T>
        where T : struct
    {
        [Required]
        [StringLength(128, MinimumLength = 1)]
        [RegularExpression(@"^[^\x00-\x1F\x7F<>:""/\\|?*\u0000-\u001F]+$", ErrorMessage = "目录名称不符合要求")]
        public string Name { get; set; }

        public T? ParentId { get; set; }
    }

    public class RenameFileDto<T>
    {
        public T Id { get; set; }
        [Required]
        [StringLength(128, MinimumLength = 1)]
        [RegularExpression(@"^[^\x00-\x1F\x7F<>:""/\\|?*\u0000-\u001F]+$", ErrorMessage = "名称不符合要求")]
        public string Name { get; set; }
    }
    public class MoveFileDto<T>
        where T : struct
    {
        public T Id { get; set; }
        public T? ParentId { get; set; }
    }
    public record FileDto<T> : BaseDto<T>
        where T : struct
    {
        [Display(Name = "名称", Order = 1)]
        public string Name { get; set; }
        [ScaffoldColumn(false)]
        public string Key { get; set; }
        [ScaffoldColumn(false)]
        public string Url { get; set; }
        [Display(Name = "文件大小", Order = 1)]
        public long Size { get; set; }
        [Display(Name = "所有者", Order = 1)]
        public string Owner { get; set; }
        [Display(Name = "后缀", Order = 1)]
        public string Extension { get; set; }
        [ScaffoldColumn(false)]
        public T? ParentId { get; set; }
        [Display(Name = "是否文件夹", Order = 1)]
        public bool IsFolder { get; set; }
    }
}
