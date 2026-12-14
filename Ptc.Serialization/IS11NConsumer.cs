namespace Ptc.Serialization;

public interface IS11NConsumer : IHasS11NProvider
{
	new IS11NProvider S11NProvider { get; set; }
}
