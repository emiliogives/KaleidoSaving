using System.ComponentModel;
using System.Reflection;

namespace KaleidoSavingPlan.Core.Helpers
{
    internal static class ReadEnumDescription
    {
        public static string GetDescription(this Enum value, params object[] args)
        {
            ArgumentNullException.ThrowIfNull(value);

            if (value.GetType().GetField(value.ToString()) is not FieldInfo fi)
                return value.ToString();

            if (fi.GetCustomAttribute<DescriptionAttribute>() is not DescriptionAttribute attr) 
                return value.ToString();

            return (args?.Length > 0)
                ? string.Format(attr.Description, args)
                : attr.Description;
        }
    }
}
