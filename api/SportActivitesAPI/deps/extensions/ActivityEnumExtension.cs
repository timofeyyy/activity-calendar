using System.Reflection;
using System.ComponentModel.DataAnnotations;

public static class EnumExtensions
{
	public static string GetDisplayName(this Enum value)
	{
		var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();

		if (member != null)
		{
			var displayAttr = member
				.GetCustomAttribute<DisplayAttribute>();

			if (displayAttr != null)
				return displayAttr.GetName();
		}

		return value.ToString();
	}
}