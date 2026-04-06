using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Windows.Data;

namespace CGPG;

public class EnumToStringConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (targetType != typeof(string))
            return null;
        
        if (value == null)
            return "(none)";
        
        var type = value.GetType();
        if (!type.IsEnum)
            return "(invalid)";
        
        var name = Enum.GetName(type, value);
        if (name == null)
            return "(unknown)";

        var member = type.GetMember(name).FirstOrDefault();
        if (member == null)
            return "(unknown)";

        var attrib = member.GetCustomAttribute<DisplayAttribute>();
        return attrib?.Name ?? name;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}