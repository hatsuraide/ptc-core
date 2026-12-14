namespace Ptc.Serialization;

public interface IShouldValidate
{
	bool ShouldValidateOnWrite { get; }

	bool ShouldValidateOnRead { get; }
}
