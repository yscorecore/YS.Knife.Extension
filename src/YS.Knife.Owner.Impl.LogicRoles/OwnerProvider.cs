using YS.Knife.LogicRoles;

namespace YS.Knife.Owner.Impl.LogicRoles
{
    [Service]
    [AutoConstructor]
    public partial class OwnerProvider : IOwnerProvider
    {
        private readonly IEnumerable<ILogicRoleProvider> logicRoleProviders;

        private readonly OwnerOptions options;

        public async Task<string> GetMainOwner<T>()
        {
            var all = await GetOwners<T>();
            return all.LastOrDefault() ?? string.Empty;
        }

        public async Task<string[]> GetOwners<T>()
        {
            var providerNames = options.LogicRoleNamesForType.TryGetValue(typeof(T), out var names) ? names : options.DefaultLogicRoleNames;
            var all = await logicRoleProviders.GetAllRoles(providerNames);
            return all.ToArray();
        }
    }
}
