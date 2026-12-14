using System.ComponentModel;
using System.Windows.Input;

namespace Ptc.Wpf;

[TypeConverter(typeof(EditorGestureConverter))]
public class EditorGesture
{
	public readonly string CharsPressed;

	public readonly Key KeyPressed;

	public readonly KeyGesture KeyGesture;

	public EditorGesture(string charsPressed)
	{
		CharsPressed = charsPressed;
	}

	public EditorGesture(Key keyPressed)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		KeyPressed = keyPressed;
	}

	public EditorGesture(KeyGesture keyGesture)
	{
		KeyGesture = keyGesture;
	}

	public bool Matches(KeyEventArgs args)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (KeyGesture != null && KeyGesture.Matches(null, args))
		{
			return true;
		}
		if (KeyPressed == args.Key)
		{
			return true;
		}
		return false;
	}

	public bool Matches(string charsPressed)
	{
		if (!string.IsNullOrEmpty(charsPressed))
		{
			return CharsPressed == charsPressed;
		}
		return false;
	}

	public override string ToString()
	{
		string text = new EditorGestureConverter().ConvertTo(this, typeof(string)) as string;
		if (!DebugTools.AssertNotNull(text, null).Passed)
		{
			return string.Empty;
		}
		return text;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (this == obj)
		{
			return true;
		}
		if (obj.GetType() == typeof(EditorGesture))
		{
			return Equals((EditorGesture)obj);
		}
		return false;
	}

	public bool Equals(EditorGesture other)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if ((object)other == null)
		{
			return false;
		}
		if ((object)this == other)
		{
			return true;
		}
		if (object.Equals(other.CharsPressed, CharsPressed) && object.Equals(other.KeyPressed, KeyPressed))
		{
			return object.Equals(other.KeyGesture, KeyGesture);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return (((((CharsPressed != null) ? CharsPressed.GetHashCode() : 0) * 397) ^ ((object)KeyPressed/*cast due to constrained. prefix*/).GetHashCode()) * 397) ^ ((KeyGesture != null) ? KeyGesture.GetHashCode() : 0);
	}

	public static bool operator ==(EditorGesture left, EditorGesture right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(EditorGesture left, EditorGesture right)
	{
		return !(left == right);
	}
}
