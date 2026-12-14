namespace Ptc;

public class AssertionResult
{
	public static readonly AssertionResult PassedResult = new AssertionResult(passed: true);

	public static readonly AssertionResult FailedResult = new AssertionResult(passed: false);

	private readonly bool _passed;

	public bool Passed => _passed;

	public bool Failed => !_passed;

	public static AssertionResult Get(bool passed)
	{
		if (!passed)
		{
			return FailedResult;
		}
		return PassedResult;
	}

	private AssertionResult(bool passed)
	{
		_passed = passed;
	}

	public static implicit operator AssertionE(AssertionResult result)
	{
		if (!result.Passed)
		{
			return AssertionE.Failed;
		}
		return AssertionE.Passed;
	}

	public static bool operator ==(AssertionResult lhs, AssertionResult rhs)
	{
		if (lhs != null && rhs != null)
		{
			return lhs.Passed == rhs.Passed;
		}
		return false;
	}

	public static bool operator !=(AssertionResult lhs, AssertionResult rhs)
	{
		return !(lhs == rhs);
	}

	public override bool Equals(object obj)
	{
		return this == (AssertionResult)obj;
	}

	public override int GetHashCode()
	{
		return _passed.GetHashCode();
	}
}
