using System.ComponentModel;

namespace Ptc.Wpf;

public class CheckBoxData : INotifyPropertyChanged
{
	public static class PropertyNames
	{
		public const string IsChecked = "IsChecked";
	}

	private bool _isChecked;

	public string Message { get; private set; }

	public bool IsChecked
	{
		get
		{
			return _isChecked;
		}
		set
		{
			if (_isChecked != value)
			{
				_isChecked = value;
				FirePropertyChanged("IsChecked");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public CheckBoxData(string message, bool isChecked)
	{
		Message = message;
		IsChecked = isChecked;
	}

	private void FirePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
