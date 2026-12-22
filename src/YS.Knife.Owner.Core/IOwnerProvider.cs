namespace YS.Knife.Owner
{
    public interface IOwnerProvider
    {
        Task<string[]> GetOwners<T>();
        Task<string> GetMainOwner<T>();
    }
}
