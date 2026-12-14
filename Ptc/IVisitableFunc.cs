namespace Ptc;

public interface IVisitableFunc<T, R> where T : IVisitor
{
	R Accept(T visitor);
}
