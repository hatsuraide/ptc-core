using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using Point = System.Windows.Point;
using Size = System.Windows.Size;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using Ptc.License;
using Ptc.Serialization;
using Ptc.Services;
using Ptc.Xml;

namespace Ptc.Wpf;

public static class WpfUtils
{
	public const int NumOfMeaningfulDigitsInDip = 5;

	public const double LayoutEpsilon = 1E-05;

	public const double DipsPerInch = 96.0;

	public const double DipsPerCm = 37.79527559055118;

	public const double PointsPerInch = 72.0;

	public const double HimetricPerCm = 1000.0;

	public const double OneScrollLineSize = 16.0;

	public static readonly int MouseWheelScrollDelta = 120;

	public static readonly int MouseScrollDeltaForTouchPad = 40;

	public static readonly Size SizeInfinity = new Size(double.PositiveInfinity, double.PositiveInfinity);

	private static bool? _eastAsianLanguagesInstalled;

	public const string ApplicationAcademicNameResourceKey = "Application.AcademicNameAndVersion";

	public const string ApplicationExpressNameResourceKey = "Application.ExpressVersionName";

	public const string WaitToPrintoutReadyKey = "WaitToPrintoutReadyQuestionMessage";

	public static bool EastAsianLanguagesInstalled
	{
		get
		{
			if (!_eastAsianLanguagesInstalled.HasValue)
			{
				string[] eastAsianLanguages = new string[3] { "zh", "ja", "ko" };
				_eastAsianLanguagesInstalled = InputLanguageManager.Current.AvailableInputLanguages.OfType<CultureInfo>().Any((CultureInfo ci) => eastAsianLanguages.Contains(ci.TwoLetterISOLanguageName));
			}
			return _eastAsianLanguagesInstalled.Value;
		}
	}

	public static string ApplicationName
	{
		get
		{
			if (Ptc.License.LicenseManager.Instance != null)
			{
				if (ApplicationVariant.IsEngNbPlus == true)
				{
					return "Creo+ Engineering Notebook";
				}
				if (ApplicationVariant.IsEngNb == true)
				{
					return "Creo Engineering Notebook";
				}
			}
			return string.Join(" ", "PTC Mathcad", XmlWorksheetData.AppVersionName);
		}
	}

	public static string ProductName
	{
		get
		{
			if (Ptc.License.LicenseManager.Instance != null)
			{
				if (ApplicationVariant.IsEngNbPlus == true)
				{
					return "Creo+ Engineering Notebook";
				}
				if (ApplicationVariant.IsEngNb == true)
				{
					return "Creo Engineering Notebook";
				}
			}
			return "PTC Mathcad";
		}
	}

	public static string ApplicationFullName
	{
		get
		{
			if (Ptc.License.LicenseManager.Instance == null)
			{
				return ApplicationName;
			}
			return GetApplicationFullName(Ptc.License.LicenseManager.Instance.LicenseType, System.Windows.Application.Current.MainWindow);
		}
	}

	public static PreemptiveCommandBinding AddPreemptiveCommandBinding(UIElement element, ICommand command, ExecutedRoutedEventHandler executed, CanExecuteRoutedEventHandler canExecute, bool bindingMarksEventAsHandled)
	{
		PreemptiveCommandBinding preemptiveCommandBinding = new PreemptiveCommandBinding(element, command, executed, canExecute, bindingMarksEventAsHandled);
		preemptiveCommandBinding.Add();
		return preemptiveCommandBinding;
	}

	public static string DumpLogicalTree(object root)
	{
		return string.Join(Environment.NewLine, DumpLogicalTreeLines(root));
	}

	public static IList<string> DumpLogicalTreeLines(object root)
	{
		if (root == null)
		{
			return new List<string>();
		}
		List<string> tree = new List<string> { root.GetType().Name };
		if (!(root is DependencyObject))
		{
			return tree;
		}
		foreach (object child in LogicalTreeHelper.GetChildren((DependencyObject)((root is DependencyObject) ? root : null)))
		{
			DumpLogicalTree(child).Each((char line) =>
			{
				tree.Add("  " + line);
			});
		}
		return tree;
	}

	public static IInputElement GetFocusedElementInSameScope(this UIElement element)
	{
		return FocusManager.GetFocusedElement(FocusManager.GetFocusScope((DependencyObject)(object)element));
	}

	public static bool IsLogicalFocusWithin(this UIElement element)
	{
		if (DebugTools.AssertNotNull(element, null).Failed)
		{
			return false;
		}
		try
		{
			IInputElement focusedElementInSameScope = element.GetFocusedElementInSameScope();
			DependencyObject val = (DependencyObject)((focusedElementInSameScope is DependencyObject) ? focusedElementInSameScope : null);
			return val != null && element.IsAncestorOf(val);
		}
		catch
		{
			return false;
		}
	}

	public static T GetFocusedAncestorOfTypeElement<T>(UIElement subElement, bool includeLogical = false) where T : DependencyObject
	{
		IInputElement focusedElementInSameScope = subElement.GetFocusedElementInSameScope();
		return ((DependencyObject)((focusedElementInSameScope is DependencyObject) ? focusedElementInSameScope : null)).TryFindVisualAncestor<T>(includeLogical);
	}

	public static void ExecuteCommandIfFocusedElementIsDescendantOf<T>(T ancestorElement, RoutedCommand command) where T : UIElement
	{
		if (GetFocusedAncestorOfTypeElement<T>(ancestorElement, includeLogical: true) == ancestorElement)
		{
			command.Execute(null, null);
		}
	}

	public static GeneralTransform GroupTransformsAsFrozen(params GeneralTransform[] children)
	{
		GeneralTransform generalTransform = ((!children.All((GeneralTransform child) => child is Transform)) ? ((GeneralTransform)new GeneralTransformGroup
		{
			Children = new GeneralTransformCollection(children)
		}) : ((GeneralTransform)new TransformGroup
		{
			Children = new TransformCollection(children.Cast<Transform>())
		}));
		((Freezable)generalTransform).Freeze();
		return generalTransform;
	}

	public static object TryFindFirstAncestorIncludingSelfLimited<T>(DependencyObject child, IList<Type> types, bool includeLogical = false) where T : class
	{
		if (child == null)
		{
			return null;
		}
		Type type = ((object)child).GetType();
		Type[] interfaces = type.GetInterfaces();
		foreach (Type type3 in types)
		{
			Type type2 = type3;
			if (interfaces.Any((Type @interface) => @interface == type2) || type == type2)
			{
				return child;
			}
		}
		if (child is T)
		{
			return null;
		}
		return TryFindFirstAncestorIncludingSelfLimited<T>(GetParentObject(child, includeLogical), types, includeLogical);
	}

	public static T TryFindAncestorIncludingSelfUntilGivenAncestorIsReached<T>(this DependencyObject child, DependencyObject topParent, bool includeLogical = false) where T : class
	{
		if (child == null)
		{
			return null;
		}
		if (child is T result)
		{
			return result;
		}
		if (topParent == child)
		{
			return null;
		}
		return child.TryFindVisualAncestorUntilGivenAncestorIsReached<T>(topParent, includeLogical);
	}

	public static T TryFindVisualAncestorUntilGivenAncestorIsReached<T>(this DependencyObject child, DependencyObject topParent, bool includeLogical = false) where T : class
	{
		return GetParentObject(child, includeLogical).TryFindAncestorIncludingSelfUntilGivenAncestorIsReached<T>(topParent, includeLogical);
	}

	public static T1 TryFindAncestorIncludingSelfLimited<T1, T2>(this DependencyObject child, bool includeLogical = false) where T1 : class where T2 : class
	{
		if (child == null)
		{
			return null;
		}
		if (child is T1 result)
		{
			return result;
		}
		if (child is T2)
		{
			return null;
		}
		return child.TryFindVisualAncestorLimited<T1, T2>(includeLogical);
	}

	public static T1 TryFindVisualAncestorLimited<T1, T2>(this DependencyObject child, bool includeLogical = false) where T1 : class where T2 : class
	{
		return GetParentObject(child, includeLogical).TryFindAncestorIncludingSelfLimited<T1, T2>(includeLogical);
	}

	public static T TryFindAncestorIncludingSelf<T>(this DependencyObject child, bool includeLogical = false) where T : class
	{
		if (child == null)
		{
			return null;
		}
		if (child is T result)
		{
			return result;
		}
		return child.TryFindVisualAncestor<T>(includeLogical);
	}

	public static T TryFindVisualAncestor<T>(this DependencyObject child, bool includeLogical = false) where T : class
	{
		return GetParentObject(child, includeLogical).TryFindAncestorIncludingSelf<T>(includeLogical);
	}

	public static DependencyObject TryFindVisualAncestorByString(string ObjectName, DependencyObject child)
	{
		DependencyObject val = child;
		while (val != null)
		{
			val = VisualTreeHelper.GetParent(val);
			if (((object)val)?.GetType().Name == ObjectName)
			{
				return val;
			}
		}
		return null;
	}

	public static DependencyObject GetParentObject(DependencyObject child, bool includeLogical = false)
	{
		if (child == null)
		{
			return null;
		}
		if (child is ContentElement contentElement)
		{
			DependencyObject parent = ContentOperations.GetParent(contentElement);
			if (parent != null)
			{
				return parent;
			}
			if (!(contentElement is FrameworkContentElement frameworkContentElement))
			{
				return null;
			}
			return frameworkContentElement.Parent;
		}
		try
		{
			DependencyObject parent2 = VisualTreeHelper.GetParent(child);
			if ((parent2 == null) & includeLogical)
			{
				parent2 = LogicalTreeHelper.GetParent(child);
			}
			return parent2;
		}
		catch
		{
			return null;
		}
	}

	public static T FindLogicalAncestorIncludingSelf<T>(DependencyObject currentObject) where T : DependencyObject
	{
		if (currentObject == null)
		{
			return default;
		}
		T val = (T)(object)((currentObject is T) ? currentObject : null);
		if (val != null)
		{
			return val;
		}
		return FindLogicalAncestor<T>(currentObject);
	}

	public static T FindLogicalAncestor<T>(DependencyObject child) where T : DependencyObject
	{
		return FindLogicalAncestorIncludingSelf<T>(LogicalTreeHelper.GetParent(child));
	}

	public static T FindVisualDescendantIncludingSelf<T>(DependencyObject currentObject) where T : DependencyObject
	{
		if (currentObject == null)
		{
			return default;
		}
		T val = (T)(object)((currentObject is T) ? currentObject : null);
		if (val != null)
		{
			return val;
		}
		return FindVisualDescendant<T>(currentObject);
	}

	public static T FindVisualDescendant<T>(DependencyObject parent) where T : DependencyObject
	{
		if (parent == null)
		{
			return default;
		}
		int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(parent, i);
			T val = (T)(object)((child is T) ? child : null);
			if (val != null)
			{
				return val;
			}
			T val2 = FindVisualDescendant<T>(child);
			if (val2 != null)
			{
				return val2;
			}
		}
		return default;
	}

	public static void QueueBackgroundTask(System.Windows.Forms.MethodInvoker work)
	{
		ExecuteTask(work, async: true);
	}

	public static void ExecuteTask(System.Windows.Forms.MethodInvoker work, bool async)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		DispatcherFrame nestedFrame = new DispatcherFrame();
		Dispatcher.CurrentDispatcher.BeginInvoke((DispatcherPriority)4, (Delegate)(DispatcherOperationCallback)delegate
		{
			work();
			nestedFrame.Continue = false;
			return (object)null;
		}, (object)nestedFrame);
		if (!async)
		{
			Dispatcher.PushFrame(nestedFrame);
		}
	}

	public static double InchesToDips(double inches)
	{
		return inches * 96.0;
	}

	public static double DipsToInches(double dips)
	{
		return dips / 96.0;
	}

	public static double CmToDips(double cm)
	{
		return cm * 37.79527559055118;
	}

	public static double DipsToCm(double dips)
	{
		return dips / 37.79527559055118;
	}

	public static int DipsToHimetric(double dips)
	{
		return (Math.Round(dips, 5) / 37.79527559055118 * 1000.0).IntRound();
	}

	public static double HimetricToDips(int himetric)
	{
		return (double)himetric / 1000.0 * 37.79527559055118;
	}

	public static double PointsToDips(double points)
	{
		return points / 72.0 * 96.0;
	}

	public static double DipsToPoints(double dips)
	{
		return dips / 96.0 * 72.0;
	}

	public static double DistancePointToPoint(Point pt1, Point pt2)
	{
		return Math.Sqrt(Math.Pow(pt1.X - pt2.X, 2.0) + Math.Pow(pt1.Y - pt2.Y, 2.0));
	}

	public static FrameworkElement GetClosestAncestor(FrameworkElement ancestor, FrameworkElement descendant)
	{
		while (descendant != null && (object)descendant.Parent != ancestor)
		{
			descendant = (FrameworkElement)(object)descendant.Parent;
		}
		return descendant;
	}

	public static System.Drawing.Color WpfToGdi(System.Windows.Media.Color color)
	{
		return System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B);
	}

	public static System.Windows.Media.Color GdiToWpf(System.Drawing.Color color)
	{
		return System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B);
	}

	public static System.Windows.Media.Color WpfColorFromName(string name)
	{
		return (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(name);
	}

	public static System.Windows.Media.Brush CreateSolidWpfBrush(System.Drawing.Color color)
	{
		return new SolidColorBrush(GdiToWpf(color));
	}

	public static uint WpfColorToRgb(System.Windows.Media.Color color)
	{
		return (uint)((color.R << 16) | (color.G << 8) | color.B);
	}

	public static System.Windows.Media.Brush ChangeBrushColor(System.Windows.Media.Brush oldBrush, System.Drawing.Color newColor)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(GdiToWpf(newColor));
		if (oldBrush != null)
		{
			solidColorBrush.Opacity = oldBrush.Opacity;
		}
		return solidColorBrush;
	}

	public static void BindToSetting(object source, DependencyObject bindingTarget, DependencyProperty targetProperty, string settingName)
	{
		System.Windows.Data.Binding binding = new System.Windows.Data.Binding(settingName)
		{
			Source = source,
			Mode = BindingMode.OneWay
		};
		BindingOperations.SetBinding(bindingTarget, targetProperty, binding);
	}

	public static void Blink(IEnumerable<UIElement> elements, int period)
	{
		DoubleAnimation opacityAnimation = null;
		if (period != 0)
		{
			opacityAnimation = new DoubleAnimation
			{
				From = 1.0,
				To = 0.0,
				AccelerationRatio = 1.0,
				AutoReverse = true,
				RepeatBehavior = RepeatBehavior.Forever,
				Duration = new Duration(new TimeSpan(0, 0, 0, 0, period / 2))
			};
		}
		if (DebugTools.DevAssert(elements.IsNotEmpty(), null).Passed)
		{
			elements.Each((UIElement element) =>
			{
				element.BeginAnimation(UIElement.OpacityProperty, opacityAnimation);
			});
		}
	}

	public static void Blink(UIElement element, int period)
	{
		Blink(element.Yield(), period);
	}

	public static bool IsAncestorOf(DependencyObject possibleAncestor, DependencyObject element)
	{
		try
		{
			while (element != possibleAncestor && element != null)
			{
				element = VisualTreeHelper.GetParent(element);
			}
			return element != null;
		}
		catch
		{
			return false;
		}
	}

	public static void Stall(int milliseconds)
	{
		Stall(milliseconds, (DispatcherPriority)9);
	}

	public static void Stall(int milliseconds, DispatcherPriority priorityOfEventsToProcess)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TimeSpan timeSpan = new TimeSpan(0, 0, 0, 0, milliseconds);
		DateTime now = DateTime.Now;
		while (DateTime.Now.Subtract(now) < timeSpan)
		{
			DoEvents(Dispatcher.CurrentDispatcher, priorityOfEventsToProcess);
		}
	}

	public static void SetPropertyAndNotify<T>(ref T property, T value, INotifyPropertyChanged propertyOwner, PropertyChangedEventHandler propertyChanged, string propertyName)
	{
		if (!object.Equals(property, value))
		{
			property = value;
			propertyChanged?.Invoke(propertyOwner, new PropertyChangedEventArgs(propertyName));
		}
	}

	public static void DoEvents()
	{
		DoEvents(Dispatcher.CurrentDispatcher, (DispatcherPriority)4);
	}

	public static void DoEvents(Dispatcher dispatcher, DispatcherPriority priority)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		DebugTools.LogData($"WpfUtils.DoEvents({priority}): Enter");
		if (dispatcher.Thread != Thread.CurrentThread)
		{
			Delegate0 @delegate = () =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				DoEvents(dispatcher, priority);
			};
			dispatcher.Invoke((DispatcherPriority)10, (Delegate)@delegate);
		}
		else if (dispatcher.CheckAccess())
		{
			Func<bool> func = () => true;
			dispatcher.BeginInvoke(priority, (Delegate)func).Wait();
		}
	}

	public static bool WaitForIdle(Thread thread)
	{
		return WaitForIdle(thread, TimeSpan.FromMilliseconds(-1.0));
	}

	public static bool WaitForIdle(Thread thread, TimeSpan timeout)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		DebugTools.LogData("WpfUtils.WaitForIdle: Enter");
		Dispatcher val = Dispatcher.FromThread(thread);
		DelegateFunction0<bool> delegateFunction = () => true;
		bool flag = DebugTools.AssertNotNull(val, null).Passed;
		if (flag)
		{
			if (val.CheckAccess() || timeout.TotalMilliseconds < 0.0)
			{
				val.Invoke((DispatcherPriority)2, (Delegate)delegateFunction);
			}
			else
			{
				flag = (int)val.BeginInvoke((DispatcherPriority)2, (Delegate)delegateFunction).Wait(timeout) == 2;
			}
		}
		return flag;
	}

	public static void ForceRendering(UIElement pageVisual, Size sz)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		pageVisual.Measure(sz);
		pageVisual.Arrange(new Rect(new Point(0.0, 0.0), sz));
		pageVisual.UpdateLayout();
	}

	public static void TextRangeCopy(System.Windows.Documents.TextRange source, System.Windows.Documents.TextRange destination, string dataFormat)
	{
		using MemoryStream memoryStream = new MemoryStream();
		source.Save(memoryStream, dataFormat, preserveTextElements: true);
		memoryStream.Flush();
		memoryStream.Seek(0L, SeekOrigin.Begin);
		destination.LoadWithCustomContext(memoryStream, export: true);
	}

	public static bool HasLocalValue(this DependencyObject obj, DependencyProperty dp)
	{
		if (obj != null)
		{
			return !DependencyProperty.UnsetValue.Equals(obj.ReadLocalValue(dp));
		}
		return false;
	}

	public static bool IsSignificantMouseMove(Point initialMousePosition, Point currentPosition)
	{
		if (!(Math.Abs(currentPosition.X - initialMousePosition.X) >= SystemParameters.MinimumHorizontalDragDistance))
		{
			return Math.Abs(currentPosition.Y - initialMousePosition.Y) >= SystemParameters.MinimumVerticalDragDistance;
		}
		return true;
	}

	public static bool IsSignificantMouseMove(Vector offset)
	{
		if (!(offset.Length >= SystemParameters.MinimumHorizontalDragDistance))
		{
			return offset.Length >= SystemParameters.MinimumVerticalDragDistance;
		}
		return true;
	}

	public static bool PropertyValueIsNullOrUnset(UIElement obj, DependencyProperty dp)
	{
		if (((DependencyObject)obj).ReadLocalValue(dp) != null)
		{
			return ((DependencyObject)obj).ReadLocalValue(dp).Equals(DependencyProperty.UnsetValue);
		}
		return true;
	}

	public static Uri CombineRelativeUris(Uri baseUri, Uri rel)
	{
		DebugTools.DevAssert(!baseUri.IsAbsoluteUri, null);
		return new Uri(new Uri(new Uri(new Uri("http://invalid", UriKind.Absolute), baseUri), rel).PathAndQuery, UriKind.Relative);
	}

	private static DependencyObject GetParentDependencyObject(DependencyObject d)
	{
		if (!(d is Visual) && !(d is Visual3D))
		{
			return null;
		}
		return VisualTreeHelper.GetParent(d);
	}

	public static DependencyObject GetVisualParent(this Visual visual)
	{
		return VisualTreeHelper.GetParent((DependencyObject)(object)visual);
	}

	public static T GetParent<T>(DependencyObject d) where T : class
	{
		DependencyObject parentDependencyObject = GetParentDependencyObject(d);
		while (parentDependencyObject != null && !(parentDependencyObject is T))
		{
			parentDependencyObject = GetParentDependencyObject(parentDependencyObject);
		}
		return parentDependencyObject as T;
	}

	public static DependencyObject FindParentInGroup(DependencyObject element, IEnumerable<DependencyObject> group)
	{
		while (element != null)
		{
			try
			{
				element = VisualTreeHelper.GetParent(element);
				if (group.Contains(element))
				{
					break;
				}
			}
			catch
			{
				element = null;
				break;
			}
		}
		return element;
	}

	public static object GetDefaultValueFromAttribute(object component, string propertyName)
	{
		return ((DefaultValueAttribute)TypeDescriptor.GetProperties(component)[propertyName].Attributes[typeof(DefaultValueAttribute)]).Value;
	}

	public static void ExecuteOnLoad(FrameworkElement element, Action action, bool condition = false)
	{
		RoutedEventHandler handler = null;
		handler = delegate
		{
			action();
			element.Loaded -= handler;
		};
		if (element.IsLoaded | condition)
		{
			action();
		}
		else
		{
			element.Loaded += handler;
		}
	}

	public static void ExecuteOnLayoutUpdated(UIElement element, Action action)
	{
		EventHandler handler = null;
		handler = delegate
		{
			if (element.IsMeasureValid && element.IsArrangeValid)
			{
				action();
				element.LayoutUpdated -= handler;
			}
		};
		if (element.IsMeasureValid && element.IsArrangeValid)
		{
			action();
		}
		else
		{
			element.LayoutUpdated += handler;
		}
	}

	public static IList<Adorner> GetAdornersOfDescendants(UIElement element)
	{
		IList<Adorner> list = new List<Adorner>();
		GetAdornersOfDescendants(element, list);
		return list;
	}

	public static bool AtLeastOneChildSatisfyPassedCondition<T>(DependencyObject parent, Predicate<T> condition, out T satisfiesCondition) where T : class
	{
		if (parent is T val && condition(val))
		{
			satisfiesCondition = val;
			return true;
		}
		int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
		for (int i = 0; i < childrenCount; i++)
		{
			if (AtLeastOneChildSatisfyPassedCondition(VisualTreeHelper.GetChild(parent, i), condition, out satisfiesCondition))
			{
				return true;
			}
		}
		satisfiesCondition = null;
		return false;
	}

	public static T GetNamedDescendant<T>(DependencyObject obj, string nameToFind, bool shouldAssert = true) where T : FrameworkElement
	{
		if (DebugTools.DevAssert(obj != null && nameToFind.IsNotEmpty(), null).Failed)
		{
			return null;
		}
		bool flag = AtLeastOneChildSatisfyPassedCondition(obj, (T element) => element?.Name == nameToFind, out var satisfiesCondition);
		if (shouldAssert && !flag)
		{
			DebugTools.FailAssertion(null, Array.Empty<object>());
		}
		return satisfiesCondition;
	}

	public static List<T> GetDescendantsOfType<T>(DependencyObject obj, bool recurseAllLevels = false, bool includingSelf = false) where T : class
	{
		if (DebugTools.AssertNotNull(obj, null).Failed)
		{
			return null;
		}
		List<T> list = new List<T>();
		T val = null;
		if (includingSelf)
		{
			val = obj as T;
			if (val != null)
			{
				list.Add(val);
			}
		}
		if ((val == null) | recurseAllLevels)
		{
			GetDescendantsOfType(obj, list, recurseAllLevels);
		}
		return list;
	}

	private static void GetDescendantsOfType<T>(DependencyObject obj, ICollection<T> descendantsList, bool recurseAllLevels = false) where T : class
	{
		if (DebugTools.DevAssert(descendantsList != null && obj != null, null).Failed)
		{
			return;
		}
		int childrenCount = VisualTreeHelper.GetChildrenCount(obj);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(obj, i);
			T val = child as T;
			if (val != null)
			{
				descendantsList.Add(val);
			}
			if ((val == null) | recurseAllLevels)
			{
				GetDescendantsOfType(child, descendantsList);
			}
		}
	}

	private static void GetAdornersOfDescendants(UIElement element, ICollection<Adorner> adorners)
	{
		if (element != null)
		{
			int childrenCount = VisualTreeHelper.GetChildrenCount((DependencyObject)(object)element);
			for (int i = 0; i < childrenCount; i++)
			{
				GetAdornersOfDescendants(VisualTreeHelper.GetChild((DependencyObject)(object)element, i) as UIElement, adorners);
			}
			AdornerLayer.GetAdornerLayer(element)?.GetAdorners(element)?.Each(adorners.Add);
		}
	}

	public static bool ShouldSuspendInputMethod()
	{
		if (SystemInfo.OsBeforeXp())
		{
			return EastAsianLanguagesInstalled;
		}
		return false;
	}

	public static void DoWork(Action work)
	{
		Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
		try
		{
			work();
		}
		finally
		{
			Mouse.OverrideCursor = null;
		}
	}

	public static IEnumerable<DependencyObject> GetVisualChildren(this DependencyObject dependencyObject)
	{
		int childrenCount = VisualTreeHelper.GetChildrenCount(dependencyObject);
		for (int index = 0; index < childrenCount; index++)
		{
			yield return VisualTreeHelper.GetChild(dependencyObject, index);
		}
	}

	public static IEnumerable<T> GetVisualDescendantsBreadthFirstOfType<T>(this DependencyObject dependencyObject)
	{
		Queue<DependencyObject> descendants = new Queue<DependencyObject>(dependencyObject.GetVisualChildren());
		while (descendants.IsNotEmpty())
		{
			DependencyObject descendant = descendants.Dequeue();
			if (descendant is T)
			{
				yield return (T)(object)((descendant is T) ? descendant : null);
			}
			descendant.GetVisualChildren().Each(descendants.Enqueue);
		}
	}

	public static string GetApplicationFullName(LicenseType licenseType, FrameworkElement resourcesElement)
	{
		if (resourcesElement == null)
		{
			return null;
		}
		string appVersionName = XmlWorksheetData.AppVersionName;
		if (Ptc.License.LicenseManager.Instance != null)
		{
			if (ApplicationVariant.IsEngNbPlus == true)
			{
				return "Creo+ Engineering Notebook";
			}
			if (ApplicationVariant.IsEngNb == true)
			{
				return "Creo Engineering Notebook";
			}
		}
		string result;
		switch (licenseType)
		{
		case LicenseType.NoLicense:
		case LicenseType.Trial:
		{
			string text2 = resourcesElement.TryFindResource("Application.ExpressVersionName") as string;
			result = string.Join(" ", "PTC Mathcad", text2, appVersionName);
			break;
		}
		case LicenseType.EducationSub:
		case LicenseType.EducationTerm:
		case LicenseType.Education:
		{
			string text = resourcesElement.TryFindResource("Application.AcademicNameAndVersion") as string;
			result = string.Join(" ", "PTC Mathcad", appVersionName, text);
			break;
		}
		case LicenseType.CommercialSub:
		case LicenseType.CommercialTerm:
		case LicenseType.Commercial:
			result = string.Join(" ", "PTC Mathcad", appVersionName);
			break;
		default:
			result = string.Join(" ", "PTC Mathcad", appVersionName);
			DebugTools.FailAssertion(licenseType.ToString());
			break;
		}
		return result;
	}

	public static void SetMostRecentInputDeviceToKeyboardDevice()
	{
		FieldInfo fieldInfo = typeof(InputManager).GetMember("_mostRecentInputDevice", MemberTypes.Field, BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic)[0] as FieldInfo;
		if (fieldInfo != null)
		{
			fieldInfo.SetValue(InputManager.Current, InputManager.Current.PrimaryKeyboardDevice);
		}
	}

	public static void ClearValuePreserveBinding(FrameworkElement element, DependencyProperty dependencyProperty, object defaultValue)
	{
		if (BindingOperations.IsDataBound((DependencyObject)(object)element, dependencyProperty))
		{
			((DependencyObject)element).SetValue(dependencyProperty, defaultValue);
		}
		else
		{
			((DependencyObject)element).ClearValue(dependencyProperty);
		}
	}

	public static bool? IsLoaded(DependencyObject depObj)
	{
		if (!(depObj is FrameworkElement frameworkElement))
		{
			if (!(depObj is FrameworkContentElement frameworkContentElement))
			{
				if (depObj is IFrameworkInputElement frameworkInputElement)
				{
					DebugTools.FailAssertion(frameworkInputElement.GetType().Name);
				}
				return null;
			}
			return frameworkContentElement.IsLoaded;
		}
		return frameworkElement.IsLoaded;
	}

	public static bool? IsVisibleValid(DependencyObject depObj)
	{
		if (!(depObj is FrameworkElement frameworkElement))
		{
			if (!(depObj is FrameworkContentElement))
			{
				if (depObj is IFrameworkInputElement frameworkInputElement)
				{
					DebugTools.FailAssertion(frameworkInputElement.GetType().Name);
				}
				return null;
			}
			return true;
		}
		return !frameworkElement.IsVisible || (frameworkElement.IsMeasureValid && frameworkElement.IsArrangeValid);
	}

	public static bool IsVisualTreeFullyUpdated(UIElement root, out bool isTreeFullyLoaded)
	{
		Queue<DependencyObject> queue = new Queue<DependencyObject>();
		queue.Enqueue((DependencyObject)(object)root);
		bool flag = true;
		while (queue.IsNotEmpty() && IsLoaded(queue.Peek()) != false)
		{
			DependencyObject val = queue.Dequeue();
			flag = flag && IsVisibleValid(val) != false;
			for (int i = 0; i < VisualTreeHelper.GetChildrenCount(val); i++)
			{
				queue.Enqueue(VisualTreeHelper.GetChild(val, i));
			}
		}
		isTreeFullyLoaded = queue.IsNullOrEmpty();
		return isTreeFullyLoaded & flag;
	}

	public static void CreateVisualTreeForPrinting(Popup popup, long maxUpdateLayoutTimeMsec)
	{
		DebugTools.LogData("WpfUtils.CreateVisualTreeForPrinting: Enter");
		DebugTools.DevAssert(!popup.IsOpen, null);
		DoEvents(Dispatcher.CurrentDispatcher, (DispatcherPriority)8);
		popup.IsOpen = true;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		string text = (popup.Child as FrameworkElement)?.TryFindResource("WaitToPrintoutReadyQuestionMessage") as string;
		if (DebugTools.AssertNotNull(text, "WaitToPrintoutReadyQuestionMessage").Failed)
		{
			text = "WaitToPrintoutReadyQuestionMessage";
		}
		int totalLoadingAttempts;
		int nLoadingAttempts;
		int attemptNumber = (totalLoadingAttempts = (nLoadingAttempts = 1));
		bool isTreeFullyLoaded;
		while (!IsVisualTreeFullyUpdated(popup.Child, out isTreeFullyLoaded) && IsWaitingForPrintoutReady(stopwatch, in maxUpdateLayoutTimeMsec, in isTreeFullyLoaded, in attemptNumber, ref nLoadingAttempts, ref totalLoadingAttempts, text))
		{
			if (!isTreeFullyLoaded && nLoadingAttempts <= 2)
			{
				nLoadingAttempts++;
				popup.Width = ((popup.Width == 0.0) ? 1 : 0);
			}
			popup.UpdateLayout();
			attemptNumber++;
		}
		if (stopwatch.IsRunning)
		{
			stopwatch.Stop();
		}
		DebugTools.DevAssert(totalLoadingAttempts <= 2, null);
	}

	private static bool IsWaitingForPrintoutReady(Stopwatch stopwatch, in long maxUpdateLayoutTimeMsec, in bool isTreeLoaded, in int attemptNumber, ref int nLoadingAttempts, ref int totalLoadingAttempts, string message)
	{
		if (!isTreeLoaded)
		{
			totalLoadingAttempts++;
		}
		if (attemptNumber <= 4)
		{
			return true;
		}
		bool? flag = null;
		if (stopwatch.ElapsedMilliseconds > maxUpdateLayoutTimeMsec)
		{
			stopwatch.Reset();
			flag = DisplayQuestionMessage(message) == MessageBoxResult.Yes;
			if (flag == true)
			{
				nLoadingAttempts = 1;
				stopwatch.Start();
			}
		}
		return flag ?? true;
	}

	private static MessageBoxResult DisplayQuestionMessage(string message)
	{
		return AppServiceRegistry.GetService<IMessageBoxManager>().ShowCriticalQuestionMessage(System.Windows.Application.Current.MainWindow, message, ApplicationFullName, MessageBoxButton.YesNo);
	}

	static WpfUtils()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
	}
}
