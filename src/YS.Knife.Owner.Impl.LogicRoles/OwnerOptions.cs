using Microsoft.Extensions.Options;

namespace YS.Knife.Owner.Impl.LogicRoles
{
    [Options]
    public class OwnerOptions
    {
        public string[] DefaultLogicRoleNames { get; set; } = new string[0];
        public Dictionary<Type, string[]> LogicRoleNamesForType { get; } = new Dictionary<Type, string[]>();
    }
    public static class OwnerOptionsExtensions
    {
        public static OwnerOptions SetLogicRoleNames<T>(this OwnerOptions option, params string[] logicRoleNames)
        {
            option.LogicRoleNamesForType[typeof(T)] = logicRoleNames;
            return option;
        }
        public static OwnerOptions SetDefaultLogicRoleNames(this OwnerOptions option, params string[] logicRoleNames)
        {
            option.DefaultLogicRoleNames = logicRoleNames;
            return option;
        }
    }
}
