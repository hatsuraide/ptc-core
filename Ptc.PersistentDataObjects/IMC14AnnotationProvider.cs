using System.Collections.Generic;

namespace Ptc.PersistentDataObjects;

public interface IMC14AnnotationProvider
{
	IEnumerable<string> MC14ConversionLossAnnotations { get; }

	List<string> MC14ConversionLossAnnotationsLocal { get; set; }
}
