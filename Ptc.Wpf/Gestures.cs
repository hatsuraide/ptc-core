using System.Windows.Input;

namespace Ptc.Wpf;

public static class Gestures
{
	public static readonly KeyGesture Space = new KeyGesture((Key)18);

	public static readonly KeyGesture LeftArrow = new KeyGesture((Key)23);

	public static readonly KeyGesture RightArrow = new KeyGesture((Key)25);

	public static readonly KeyGesture UpArrow = new KeyGesture((Key)24);

	public static readonly KeyGesture DownArrow = new KeyGesture((Key)26);

	public static readonly KeyGesture Escape = new KeyGesture((Key)13);

	public static readonly KeyGesture Home = new KeyGesture((Key)22);

	public static readonly KeyGesture End = new KeyGesture((Key)21);

	public static readonly KeyGesture Enter = new KeyGesture((Key)6);

	public static readonly KeyGesture Tab = new KeyGesture((Key)3);

	public static readonly KeyGesture Delete = new KeyGesture((Key)32);

	public static readonly KeyGesture Insert = new KeyGesture((Key)31);

	public static readonly KeyGesture Backspace = new KeyGesture((Key)2);

	public static readonly KeyGesture F1 = new KeyGesture((Key)90);

	public static readonly KeyGesture F2 = new KeyGesture((Key)91);

	public static readonly KeyGesture F3 = new KeyGesture((Key)92);

	public static readonly KeyGesture F4 = new KeyGesture((Key)93);

	public static readonly KeyGesture F5 = new KeyGesture((Key)94);

	public static readonly KeyGesture F6 = new KeyGesture((Key)95);

	public static readonly KeyGesture F7 = new KeyGesture((Key)96);

	public static readonly KeyGesture F8 = new KeyGesture((Key)97);

	public static readonly KeyGesture F9 = new KeyGesture((Key)98);

	public static readonly KeyGesture F10 = new KeyGesture((Key)99);

	public static readonly KeyGesture F11 = new KeyGesture((Key)100);

	public static readonly KeyGesture F12 = new KeyGesture((Key)101);

	public static readonly KeyGesture PageUp = new KeyGesture((Key)19);

	public static readonly KeyGesture PageDown = new KeyGesture((Key)20);

	public static readonly KeyGesture ShiftLeft = new KeyGesture((Key)23, (ModifierKeys)4);

	public static readonly KeyGesture ShiftRight = new KeyGesture((Key)25, (ModifierKeys)4);

	public static readonly KeyGesture ShiftHome = new KeyGesture((Key)22, (ModifierKeys)4);

	public static readonly KeyGesture ShiftEnd = new KeyGesture((Key)21, (ModifierKeys)4);

	public static readonly KeyGesture ShiftUp = new KeyGesture((Key)24, (ModifierKeys)4);

	public static readonly KeyGesture ShiftDown = new KeyGesture((Key)26, (ModifierKeys)4);

	public static readonly KeyGesture ShiftSpace = new KeyGesture((Key)18, (ModifierKeys)4);

	public static readonly KeyGesture ShiftEnter = new KeyGesture((Key)6, (ModifierKeys)4);

	public static readonly KeyGesture ShiftTab = new KeyGesture((Key)3, (ModifierKeys)4);

	public static readonly KeyGesture ShiftDelete = new KeyGesture((Key)32, (ModifierKeys)4);

	public static readonly KeyGesture ShiftBackspace = new KeyGesture((Key)2, (ModifierKeys)4);

	public static readonly KeyGesture ShiftInsert = new KeyGesture((Key)31, (ModifierKeys)4);

	public static readonly KeyGesture CtrlLeft = new KeyGesture((Key)23, (ModifierKeys)2);

	public static readonly KeyGesture CtrlRight = new KeyGesture((Key)25, (ModifierKeys)2);

	public static readonly KeyGesture CtrlDown = new KeyGesture((Key)26, (ModifierKeys)2);

	public static readonly KeyGesture CtrlUp = new KeyGesture((Key)24, (ModifierKeys)2);

	public static readonly KeyGesture CtrlSpace = new KeyGesture((Key)18, (ModifierKeys)2);

	public static readonly KeyGesture CtrlMinus = new KeyGesture((Key)143, (ModifierKeys)2);

	public static readonly KeyGesture CtrlPlus = new KeyGesture((Key)141, (ModifierKeys)2);

	public static readonly KeyGesture CtrlEnter = new KeyGesture((Key)6, (ModifierKeys)2);

	public static readonly KeyGesture CtrlInsert = new KeyGesture((Key)31, (ModifierKeys)2);

	public static readonly KeyGesture CtrlPeriod = new KeyGesture((Key)144, (ModifierKeys)2);

	public static readonly KeyGesture Ctrl0 = new KeyGesture((Key)34, (ModifierKeys)2);

	public static readonly KeyGesture Ctrl1 = new KeyGesture((Key)35, (ModifierKeys)2);

	public static readonly KeyGesture Ctrl2 = new KeyGesture((Key)36, (ModifierKeys)2);

	public static readonly KeyGesture Ctrl3 = new KeyGesture((Key)37, (ModifierKeys)2);

	public static readonly KeyGesture Ctrl4 = new KeyGesture((Key)38, (ModifierKeys)2);

	public static readonly KeyGesture Ctrl5 = new KeyGesture((Key)39, (ModifierKeys)2);

	public static readonly KeyGesture Ctrl6 = new KeyGesture((Key)40, (ModifierKeys)2);

	public static readonly KeyGesture Ctrl7 = new KeyGesture((Key)41, (ModifierKeys)2);

	public static readonly KeyGesture Ctrl8 = new KeyGesture((Key)42, (ModifierKeys)2);

	public static readonly KeyGesture Ctrl9 = new KeyGesture((Key)43, (ModifierKeys)2);

	public static readonly KeyGesture CtrlA = new KeyGesture((Key)44, (ModifierKeys)2);

	public static readonly KeyGesture CtrlB = new KeyGesture((Key)45, (ModifierKeys)2);

	public static readonly KeyGesture CtrlC = new KeyGesture((Key)46, (ModifierKeys)2);

	public static readonly KeyGesture CtrlD = new KeyGesture((Key)47, (ModifierKeys)2);

	public static readonly KeyGesture CtrlE = new KeyGesture((Key)48, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF = new KeyGesture((Key)49, (ModifierKeys)2);

	public static readonly KeyGesture CtrlG = new KeyGesture((Key)50, (ModifierKeys)2);

	public static readonly KeyGesture CtrlH = new KeyGesture((Key)51, (ModifierKeys)2);

	public static readonly KeyGesture CtrlI = new KeyGesture((Key)52, (ModifierKeys)2);

	public static readonly KeyGesture CtrlJ = new KeyGesture((Key)53, (ModifierKeys)2);

	public static readonly KeyGesture CtrlK = new KeyGesture((Key)54, (ModifierKeys)2);

	public static readonly KeyGesture CtrlL = new KeyGesture((Key)55, (ModifierKeys)2);

	public static readonly KeyGesture CtrlM = new KeyGesture((Key)56, (ModifierKeys)2);

	public static readonly KeyGesture CtrlN = new KeyGesture((Key)57, (ModifierKeys)2);

	public static readonly KeyGesture CtrlO = new KeyGesture((Key)58, (ModifierKeys)2);

	public static readonly KeyGesture CtrlP = new KeyGesture((Key)59, (ModifierKeys)2);

	public static readonly KeyGesture CtrlQ = new KeyGesture((Key)60, (ModifierKeys)2);

	public static readonly KeyGesture CtrlR = new KeyGesture((Key)61, (ModifierKeys)2);

	public static readonly KeyGesture CtrlS = new KeyGesture((Key)62, (ModifierKeys)2);

	public static readonly KeyGesture CtrlT = new KeyGesture((Key)63, (ModifierKeys)2);

	public static readonly KeyGesture CtrlU = new KeyGesture((Key)64, (ModifierKeys)2);

	public static readonly KeyGesture CtrlV = new KeyGesture((Key)65, (ModifierKeys)2);

	public static readonly KeyGesture CtrlW = new KeyGesture((Key)66, (ModifierKeys)2);

	public static readonly KeyGesture CtrlX = new KeyGesture((Key)67, (ModifierKeys)2);

	public static readonly KeyGesture CtrlY = new KeyGesture((Key)68, (ModifierKeys)2);

	public static readonly KeyGesture CtrlZ = new KeyGesture((Key)69, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF1 = new KeyGesture((Key)90, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF2 = new KeyGesture((Key)91, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF3 = new KeyGesture((Key)92, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF4 = new KeyGesture((Key)93, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF5 = new KeyGesture((Key)94, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF6 = new KeyGesture((Key)95, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF7 = new KeyGesture((Key)96, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF8 = new KeyGesture((Key)97, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF9 = new KeyGesture((Key)98, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF10 = new KeyGesture((Key)99, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF11 = new KeyGesture((Key)100, (ModifierKeys)2);

	public static readonly KeyGesture CtrlF12 = new KeyGesture((Key)101, (ModifierKeys)2);

	public static readonly KeyGesture CtrlNumpadMinus = new KeyGesture((Key)87, (ModifierKeys)2);

	public static readonly KeyGesture CtrlNumpadPlus = new KeyGesture((Key)85, (ModifierKeys)2);

	public static readonly KeyGesture AltBack = new KeyGesture((Key)2, (ModifierKeys)1);

	public static readonly KeyGesture AltInsert = new KeyGesture((Key)31, (ModifierKeys)1);

	public static readonly KeyGesture CtrlAltG = new KeyGesture((Key)50, (ModifierKeys)3);

	public static readonly KeyGesture CtrlShiftLeft = new KeyGesture((Key)23, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftRight = new KeyGesture((Key)25, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftSpace = new KeyGesture((Key)18, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftP = new KeyGesture((Key)59, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftZ = new KeyGesture((Key)69, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShift2 = new KeyGesture((Key)36, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftT = new KeyGesture((Key)63, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftM = new KeyGesture((Key)56, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftF = new KeyGesture((Key)49, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftComma = new KeyGesture((Key)142, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftPeriod = new KeyGesture((Key)144, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftW = new KeyGesture((Key)66, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftE = new KeyGesture((Key)48, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftO = new KeyGesture((Key)58, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftA = new KeyGesture((Key)44, (ModifierKeys)6);

	public static readonly KeyGesture CtrlShiftEnter = new KeyGesture((Key)6, (ModifierKeys)6);

	public static readonly KeyGesture CtrlOpenParen = new KeyGesture((Key)43, (ModifierKeys)6);

	public static readonly KeyGesture CtrlCloseParen = new KeyGesture((Key)34, (ModifierKeys)6);

	public static readonly KeyGesture AltOpenParen = new KeyGesture((Key)43, (ModifierKeys)5);

	public static readonly KeyGesture AltCloseParen = new KeyGesture((Key)34, (ModifierKeys)5);

	public static readonly KeyGesture CtrlAltD = new KeyGesture((Key)47, (ModifierKeys)3);

	public static readonly KeyGesture CtrlAltX = new KeyGesture((Key)67, (ModifierKeys)3);

	public static readonly KeyGesture CtrlAltF1 = new KeyGesture((Key)90, (ModifierKeys)3);

	public static readonly KeyGesture CtrlAltShiftQ = new KeyGesture((Key)60, (ModifierKeys)7);

	public static readonly KeyGesture CtrlAltShiftP = new KeyGesture((Key)59, (ModifierKeys)7);

	public static readonly KeyGesture CtrlAltShiftW = new KeyGesture((Key)66, (ModifierKeys)7);
}
