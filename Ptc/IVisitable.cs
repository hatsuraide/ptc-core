namespace Ptc;

public interface IVisitable<T> where T : IVisitor
{
	void Accept(T visitor);
}
