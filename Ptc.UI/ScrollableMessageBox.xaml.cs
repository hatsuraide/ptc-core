using System.Windows;
using System.Windows.Markup;

namespace Ptc.UI;

public partial class ScrollableMessageBox : Window
{
	public ScrollableMessageBox()
	{
		InitializeComponent();
	}

	public ScrollableMessageBox(string message, string caption)
	{
		InitializeComponent();
		MessageContainer.Text = message;
		Title = caption;
	}

	private void OkButton_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}
}
