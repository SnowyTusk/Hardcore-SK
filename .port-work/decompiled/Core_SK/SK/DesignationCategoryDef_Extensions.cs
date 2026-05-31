using System.Collections.Generic;
using System.Reflection;
using Verse;

namespace SK;

public static class DesignationCategoryDef_Extensions
{
	public static FieldInfo _resolvedDesignatorsField = typeof(DesignationCategoryDef).GetField("resolvedDesignators", BindingFlags.Instance | BindingFlags.NonPublic);

	public static List<Designator> _resolvedDesignators(this DesignationCategoryDef category)
	{
		return _resolvedDesignatorsField.GetValue(category) as List<Designator>;
	}
}


