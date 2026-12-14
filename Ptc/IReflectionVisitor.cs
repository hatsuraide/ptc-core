namespace Ptc;

public interface IReflectionVisitor : IVisitor
{
	void Visit(object visitable);
}
