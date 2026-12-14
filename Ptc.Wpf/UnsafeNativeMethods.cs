using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows.Interop;

namespace Ptc.Wpf;

public class UnsafeNativeMethods
{
	[Flags]
	public enum PopFlags
	{
		TF_POPF_ALL = 1
	}

	[Flags]
	public enum CreateContextFlags
	{

	}

	public enum TsGravity
	{
		TS_GR_BACKWARD,
		TS_GR_FORWARD
	}

	public enum TsShiftDir
	{
		TS_SD_BACKWARD,
		TS_SD_FORWARD
	}

	[Flags]
	public enum SetTextFlags
	{
		TS_ST_CORRECTION = 1
	}

	[Flags]
	public enum InsertEmbeddedFlags
	{
		TS_IE_CORRECTION = 1
	}

	[Flags]
	public enum InsertAtSelectionFlags
	{
		TS_IAS_NOQUERY = 1,
		TS_IAS_QUERYONLY = 2
	}

	[Flags]
	public enum AdviseFlags
	{
		TS_AS_TEXT_CHANGE = 1,
		TS_AS_SEL_CHANGE = 2,
		TS_AS_LAYOUT_CHANGE = 4,
		TS_AS_ATTR_CHANGE = 8,
		TS_AS_STATUS_CHANGE = 0x10
	}

	[Flags]
	public enum LockFlags
	{
		TS_LF_SYNC = 1,
		TS_LF_READ = 2,
		TS_LF_WRITE = 4,
		TS_LF_READWRITE = TS_LF_READ | TS_LF_WRITE
	}

	[Flags]
	public enum DynamicStatusFlags
	{
		TS_SD_READONLY = 1,
		TS_SD_LOADING = 2
	}

	[Flags]
	public enum StaticStatusFlags
	{
		TS_SS_DISJOINTSEL = 1,
		TS_SS_REGIONS = 2,
		TS_SS_TRANSITORY = 4,
		TS_SS_NOHIDDENTEXT = 8
	}

	[Flags]
	public enum AttributeFlags
	{
		TS_ATTR_FIND_BACKWARDS = 1,
		TS_ATTR_FIND_WANT_OFFSET = 2,
		TS_ATTR_FIND_UPDATESTART = 4,
		TS_ATTR_FIND_WANT_VALUE = 8,
		TS_ATTR_FIND_WANT_END = 0x10,
		TS_ATTR_FIND_HIDDEN = 0x20
	}

	[Flags]
	public enum GetPositionFromPointFlags
	{
		GXFPF_ROUND_NEAREST = 1,
		GXFPF_NEAREST = 2
	}

	public enum TsActiveSelEnd
	{
		TS_AE_NONE,
		TS_AE_START,
		TS_AE_END
	}

	public enum TsRunType
	{
		TS_RT_PLAIN,
		TS_RT_HIDDEN,
		TS_RT_OPAQUE
	}

	[Flags]
	public enum OnTextChangeFlags
	{
		TS_TC_CORRECTION = 1
	}

	public enum TsLayoutCode
	{
		TS_LC_CREATE,
		TS_LC_CHANGE,
		TS_LC_DESTROY
	}

	public enum TfGravity
	{
		TF_GR_BACKWARD,
		TF_GR_FORWARD
	}

	public enum TfShiftDir
	{
		TF_SD_BACKWARD,
		TF_SD_FORWARD
	}

	public enum TfAnchor
	{
		TF_ANCHOR_START,
		TF_ANCHOR_END
	}

	public enum TF_DA_COLORTYPE
	{
		TF_CT_NONE,
		TF_CT_SYSCOLOR,
		TF_CT_COLORREF
	}

	public enum TF_DA_LINESTYLE
	{
		TF_LS_NONE,
		TF_LS_SOLID,
		TF_LS_DOT,
		TF_LS_DASH,
		TF_LS_SQUIGGLE
	}

	public enum TF_DA_ATTR_INFO
	{
		TF_ATTR_INPUT = 0,
		TF_ATTR_TARGET_CONVERTED = 1,
		TF_ATTR_CONVERTED = 2,
		TF_ATTR_TARGET_NOTCONVERTED = 3,
		TF_ATTR_INPUT_ERROR = 4,
		TF_ATTR_FIXEDCONVERTED = 5,
		TF_ATTR_OTHER = -1
	}

	[Flags]
	public enum GetRenderingMarkupFlags
	{
		TF_GRM_INCLUDE_PROPERTY = 1
	}

	[Flags]
	public enum FindRenderingMarkupFlags
	{
		TF_FRM_INCLUDE_PROPERTY = 1,
		TF_FRM_BACKWARD = 2,
		TF_FRM_NO_CONTAINED = 4,
		TF_FRM_NO_RANGE = 8
	}

	[Flags]
	public enum ConversionModeFlags
	{
		TF_CONVERSIONMODE_ALPHANUMERIC = 0,
		TF_CONVERSIONMODE_NATIVE = 1,
		TF_CONVERSIONMODE_KATAKANA = 2,
		TF_CONVERSIONMODE_FULLSHAPE = 8,
		TF_CONVERSIONMODE_ROMAN = 0x10,
		TF_CONVERSIONMODE_CHARCODE = 0x20,
		TF_CONVERSIONMODE_NOCONVERSION = 0x100,
		TF_CONVERSIONMODE_EUDC = 0x200,
		TF_CONVERSIONMODE_SYMBOL = 0x400,
		TF_CONVERSIONMODE_FIXED = 0x800
	}

	[Flags]
	public enum SentenceModeFlags
	{
		TF_SENTENCEMODE_NONE = 0,
		TF_SENTENCEMODE_PLAURALCLAUSE = 1,
		TF_SENTENCEMODE_SINGLECONVERT = 2,
		TF_SENTENCEMODE_AUTOMATIC = 4,
		TF_SENTENCEMODE_PHRASEPREDICT = 8,
		TF_SENTENCEMODE_CONVERSATION = 0x10
	}

	public enum TfCandidateResult
	{
		CAND_FINALIZED,
		CAND_SELECTED,
		CAND_CANCELED
	}

	public struct POINT
	{
		public int x;

		public int y;
	}

	public struct RECT
	{
		public int left;

		public int top;

		public int right;

		public int bottom;
	}

	public struct TS_STATUS
	{
		public DynamicStatusFlags dynamicFlags;

		public StaticStatusFlags staticFlags;
	}

	public struct TS_SELECTIONSTYLE
	{
		public TsActiveSelEnd ase;

		[MarshalAs(UnmanagedType.Bool)]
		public bool interimChar;
	}

	public struct TS_SELECTION_ACP
	{
		public int start;

		public int end;

		public TS_SELECTIONSTYLE style;
	}

	public struct TS_RUNINFO
	{
		public int count;

		public TsRunType type;
	}

	public struct TS_TEXTCHANGE
	{
		public int start;

		public int oldEnd;

		public int newEnd;
	}

	public struct TF_PRESERVEDKEY
	{
		public int vKey;

		public int modifiers;
	}

	public struct TF_DA_COLOR
	{
		public TF_DA_COLORTYPE type;

		public int indexOrColorRef;
	}

	public struct TF_DISPLAYATTRIBUTE
	{
		public TF_DA_COLOR crText;

		public TF_DA_COLOR crBk;

		public TF_DA_LINESTYLE lsStyle;

		[MarshalAs(UnmanagedType.Bool)]
		public bool fBoldLine;

		public TF_DA_COLOR crLine;

		public TF_DA_ATTR_INFO bAttr;
	}

	public struct TF_RENDERINGMARKUP
	{
		public ITfRange range;

		public TF_DISPLAYATTRIBUTE tfDisplayAttr;
	}

	public struct TF_LANGUAGEPROFILE
	{
		internal Guid clsid;

		internal short langid;

		internal Guid catid;

		[MarshalAs(UnmanagedType.Bool)]
		internal bool fActive;

		internal Guid guidProfile;
	}

	public struct COMPOSITIONFORM
	{
		public uint dwStyle;

		public POINT ptCurrentPos;

		public RECT rcArea;
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("8f1b8ad8-0b6b-4874-90c5-bd76011e8f7c")]
	[SuppressUnmanagedCodeSecurity]
	internal interface ITfMessagePump
	{
		[SecurityCritical]
		void PeekMessageA(ref MSG msg, int hwnd, int msgFilterMin, int msgFilterMax, int removeMsg, out int result);

		[SecurityCritical]
		void GetMessageA(ref MSG msg, int hwnd, int msgFilterMin, int msgFilterMax, out int result);

		[SecurityCritical]
		void PeekMessageW(ref MSG msg, int hwnd, int msgFilterMin, int msgFilterMax, int removeMsg, out int result);

		[SecurityCritical]
		void GetMessageW(ref MSG msg, int hwnd, int msgFilterMin, int msgFilterMax, out bool result);
	}

	[ComImport]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("e2449660-9542-11d2-bf46-00105a2799b5")]
	public interface ITfProperty
	{
		void GetType(out Guid type);

		[PreserveSig]
		int EnumRanges(int editcookie, out IEnumTfRanges ranges, ITfRange targetRange);

		void GetValue(int editCookie, ITfRange range, out object value);

		void GetContext(out ITfContext context);

		void FindRange(int editCookie, ITfRange inRange, out ITfRange outRange, TfAnchor position);

		void stub_SetValueStore();

		void SetValue(int editCookie, ITfRange range, object value);

		void Clear(int editCookie, ITfRange range);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("aa80e7fd-2021-11d2-93e0-0060b067b86e")]
	public interface ITfContext
	{
		int stub_RequestEditSession();

		void InWriteSession(int clientId, [MarshalAs(UnmanagedType.Bool)] out bool inWriteSession);

		void stub_GetSelection();

		void stub_SetSelection();

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void GetStart(int ec, out ITfRange range);

		void stub_GetEnd();

		void stub_GetActiveView();

		void stub_EnumViews();

		void stub_GetStatus();

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void GetProperty(ref Guid guid, out ITfProperty property);

		void stub_GetAppProperty();

		void stub_TrackProperties();

		void stub_EnumProperties();

		void stub_GetDocumentMgr();

		void stub_CreateRangeBackup();
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("aa80e7f4-2021-11d2-93e0-0060b067b86e")]
	public interface ITfDocumentMgr
	{
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void CreateContext(int clientId, CreateContextFlags flags, [MarshalAs(UnmanagedType.Interface)] object obj, out ITfContext context, out int editCookie);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void Push(ITfContext context);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void Pop(PopFlags flags);

		void GetTop(out ITfContext context);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void GetBase(out ITfContext context);

		void EnumContexts([MarshalAs(UnmanagedType.Interface)] out object enumContexts);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("aa80e808-2021-11d2-93e0-0060b067b86e")]
	public interface IEnumTfDocumentMgrs
	{
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("101d6610-0990-11d3-8df0-00105a2799b5")]
	public interface ITfFunctionProvider
	{
		void GetType(out Guid guid);

		void GetDescription([MarshalAs(UnmanagedType.BStr)] out string desc);

		[PreserveSig]
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		int GetFunction(ref Guid guid, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out object obj);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("db593490-098f-11d3-8df0-00105a2799b5")]
	public interface ITfFunction
	{
		void GetDisplayName([MarshalAs(UnmanagedType.BStr)] out string funcName);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("581f317e-fd9d-443f-b972-ed00467c5d40")]
	public interface ITfCandidateString
	{
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void GetString([MarshalAs(UnmanagedType.BStr)] out string funcName);

		void GetIndex(out int nIndex);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("a3ad50fb-9bdb-49e3-a843-6c76520fbf5d")]
	public interface ITfCandidateList
	{
		void EnumCandidates(out object enumCand);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void GetCandidate(int nIndex, out ITfCandidateString candstring);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void GetCandidateNum(out int nCount);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void SetResult(int nIndex, TfCandidateResult result);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("4cea93c0-0a58-11d3-8df0-00105a2799b5")]
	public interface ITfFnReconversion
	{
		void GetDisplayName([MarshalAs(UnmanagedType.BStr)] out string funcName);

		[PreserveSig]
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		int QueryRange(ITfRange range, out ITfRange newRange, [MarshalAs(UnmanagedType.Bool)] out bool isConvertable);

		[PreserveSig]
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		int GetReconversion(ITfRange range, out ITfCandidateList candList);

		[PreserveSig]
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		int Reconvert(ITfRange range);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("88f567c6-1757-49f8-a1b2-89234c1eeff9")]
	public interface ITfFnConfigure
	{
		void GetDisplayName([MarshalAs(UnmanagedType.BStr)] out string funcName);

		[PreserveSig]
		int Show(nint hwndParent, short langid, ref Guid guidProfile);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("bb95808a-6d8f-4bca-8400-5390b586aedf")]
	public interface ITfFnConfigureRegisterWord
	{
		void GetDisplayName([MarshalAs(UnmanagedType.BStr)] out string funcName);

		[PreserveSig]
		int Show(nint hwndParent, short langid, ref Guid guidProfile, [MarshalAs(UnmanagedType.BStr)] string bstrRegistered);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("e4b24db0-0990-11d3-8df0-00105a2799b5")]
	public interface IEnumTfFunctionProviders
	{
	}

	[ComImport]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("bb08f7a9-607a-4384-8623-056892b64371")]
	public interface ITfCompartment
	{
		[PreserveSig]
		[SecurityCritical]
		int SetValue(int tid, ref object varValue);

		[SecurityCritical]
		void GetValue(out object varValue);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("743abd5f-f26d-48df-8cc5-238492419b64")]
	public interface ITfCompartmentEventSink
	{
		void OnChange(ref Guid rguid);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("7dcf57ac-18ad-438b-824d-979bffb74b7c")]
	public interface ITfCompartmentMgr
	{
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void GetCompartment(ref Guid guid, out ITfCompartment comp);

		void ClearCompartment(int tid, Guid guid);

		void EnumCompartments(out object enumGuid);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("aa80e801-2021-11d2-93e0-0060b067b86e")]
	public interface ITfThreadMgr
	{
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void Activate(out int clientId);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void Deactivate();

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void CreateDocumentMgr(out ITfDocumentMgr docMgr);

		void EnumDocumentMgrs(out IEnumTfDocumentMgrs enumDocMgrs);

		void GetFocus(out ITfDocumentMgr docMgr);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void SetFocus(ITfDocumentMgr docMgr);

		void AssociateFocus(nint hwnd, ITfDocumentMgr newDocMgr, out ITfDocumentMgr prevDocMgr);

		void IsThreadFocus([MarshalAs(UnmanagedType.Bool)] out bool isFocus);

		[PreserveSig]
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		int GetFunctionProvider(ref Guid classId, out ITfFunctionProvider funcProvider);

		void EnumFunctionProviders(out IEnumTfFunctionProviders enumProviders);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void GetGlobalCompartment(out ITfCompartmentMgr compartmentMgr);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("22d44c94-a419-4542-a272-ae26093ececf")]
	public interface ITextStoreACPSink
	{
		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		void OnTextChange(OnTextChangeFlags flags, ref TS_TEXTCHANGE change);

		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		void OnSelectionChange();

		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		void OnLayoutChange(TsLayoutCode lcode, int viewCookie);

		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		void OnStatusChange(DynamicStatusFlags flags);

		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		void OnAttrsChange(int start, int end, int count, Guid[] attributes);

		[PreserveSig]
		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		int OnLockGranted(LockFlags flags);

		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		void OnStartEditTransaction();

		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		void OnEndEditTransaction();
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("c0f1db0c-3a20-405c-a303-96b6010a885f")]
	public interface ITfThreadFocusSink
	{
		void OnSetThreadFocus();

		void OnKillThreadFocus();
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("4ea48a35-60ae-446f-8fd6-e6a8d82459f7")]
	public interface ITfSource
	{
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void AdviseSink(ref Guid riid, [MarshalAs(UnmanagedType.Interface)] object obj, out int cookie);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void UnadviseSink(int cookie);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("aa80e7f0-2021-11d2-93e0-0060b067b86e")]
	public interface ITfKeystrokeMgr
	{
		void AdviseKeyEventSink(int clientId, [MarshalAs(UnmanagedType.Interface)] object obj, [MarshalAs(UnmanagedType.Bool)] bool fForeground);

		void UnadviseKeyEventSink(int clientId);

		void GetForeground(out Guid clsid);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void TestKeyDown(int wParam, int lParam, [MarshalAs(UnmanagedType.Bool)] out bool eaten);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void TestKeyUp(int wParam, int lParam, [MarshalAs(UnmanagedType.Bool)] out bool eaten);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void KeyDown(int wParam, int lParam, [MarshalAs(UnmanagedType.Bool)] out bool eaten);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void KeyUp(int wParam, int lParam, [MarshalAs(UnmanagedType.Bool)] out bool eaten);

		void GetPreservedKey(ITfContext context, ref TF_PRESERVEDKEY key, out Guid guid);

		void IsPreservedKey(ref Guid guid, ref TF_PRESERVEDKEY key, [MarshalAs(UnmanagedType.Bool)] out bool registered);

		void PreserveKey(int clientId, ref Guid guid, ref TF_PRESERVEDKEY key, [In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] char[] desc, int descCount);

		void UnpreserveKey(ref Guid guid, ref TF_PRESERVEDKEY key);

		void SetPreservedKeyDescription(ref Guid guid, [In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] char[] desc, int descCount);

		void GetPreservedKeyDescription(ref Guid guid, [MarshalAs(UnmanagedType.BStr)] out string desc);

		void SimulatePreservedKey(ITfContext context, ref Guid guid, [MarshalAs(UnmanagedType.Bool)] out bool eaten);
	}

	[ComImport]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("aa80e7ff-2021-11d2-93e0-0060b067b86e")]
	public interface ITfRange
	{
		[SecurityCritical]
		void GetText(int ec, int flags, [Out][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] char[] text, int countMax, out int count);

		[SecurityCritical]
		void SetText(int ec, int flags, [In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] char[] text, int count);

		[SecurityCritical]
		void GetFormattedText(int ec, [MarshalAs(UnmanagedType.Interface)] out object data);

		[SecurityCritical]
		void GetEmbedded(int ec, ref Guid guidService, ref Guid iid, [MarshalAs(UnmanagedType.Interface)] out object obj);

		[SecurityCritical]
		void InsertEmbedded(int ec, int flags, [MarshalAs(UnmanagedType.Interface)] object data);

		[SecurityCritical]
		void ShiftStart(int ec, int count, out int result, int ZeroForNow);

		[SecurityCritical]
		void ShiftEnd(int ec, int count, out int result, int ZeroForNow);

		[SecurityCritical]
		void ShiftStartToRange(int ec, ITfRange range, TfAnchor position);

		[SecurityCritical]
		void ShiftEndToRange(int ec, ITfRange range, TfAnchor position);

		[SecurityCritical]
		void ShiftStartRegion(int ec, TfShiftDir dir, [MarshalAs(UnmanagedType.Bool)] out bool noRegion);

		[SecurityCritical]
		void ShiftEndRegion(int ec, TfShiftDir dir, [MarshalAs(UnmanagedType.Bool)] out bool noRegion);

		[SecurityCritical]
		void IsEmpty(int ec, [MarshalAs(UnmanagedType.Bool)] out bool empty);

		[SecurityCritical]
		void Collapse(int ec, TfAnchor position);

		[SecurityCritical]
		void IsEqualStart(int ec, ITfRange with, TfAnchor position, [MarshalAs(UnmanagedType.Bool)] out bool equal);

		[SecurityCritical]
		void IsEqualEnd(int ec, ITfRange with, TfAnchor position, [MarshalAs(UnmanagedType.Bool)] out bool equal);

		[SecurityCritical]
		void CompareStart(int ec, ITfRange with, TfAnchor position, out int result);

		[SecurityCritical]
		void CompareEnd(int ec, ITfRange with, TfAnchor position, out int result);

		[SecurityCritical]
		void AdjustForInsert(int ec, int count, [MarshalAs(UnmanagedType.Bool)] out bool insertOk);

		[SecurityCritical]
		void GetGravity(out TfGravity start, out TfGravity end);

		[SecurityCritical]
		void SetGravity(int ec, TfGravity start, TfGravity end);

		[SecurityCritical]
		void Clone(out ITfRange clone);

		[SecurityCritical]
		void GetContext(out ITfContext context);
	}

	[ComImport]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("057a6296-029b-4154-b79a-0d461d4ea94c")]
	public interface ITfRangeACP
	{
		[SecurityCritical]
		void GetText(int ec, int flags, [Out][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] char[] text, int countMax, out int count);

		[SecurityCritical]
		void SetText(int ec, int flags, [In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] char[] text, int count);

		[SecurityCritical]
		void GetFormattedText(int ec, [MarshalAs(UnmanagedType.Interface)] out object data);

		[SecurityCritical]
		void GetEmbedded(int ec, ref Guid guidService, ref Guid iid, [MarshalAs(UnmanagedType.Interface)] out object obj);

		[SecurityCritical]
		void InsertEmbedded(int ec, int flags, [MarshalAs(UnmanagedType.Interface)] object data);

		[SecurityCritical]
		void ShiftStart(int ec, int count, out int result, int ZeroForNow);

		[SecurityCritical]
		void ShiftEnd(int ec, int count, out int result, int ZeroForNow);

		[SecurityCritical]
		void ShiftStartToRange(int ec, ITfRange range, TfAnchor position);

		[SecurityCritical]
		void ShiftEndToRange(int ec, ITfRange range, TfAnchor position);

		[SecurityCritical]
		void ShiftStartRegion(int ec, TfShiftDir dir, [MarshalAs(UnmanagedType.Bool)] out bool noRegion);

		[SecurityCritical]
		void ShiftEndRegion(int ec, TfShiftDir dir, [MarshalAs(UnmanagedType.Bool)] out bool noRegion);

		[SecurityCritical]
		void IsEmpty(int ec, [MarshalAs(UnmanagedType.Bool)] out bool empty);

		[SecurityCritical]
		void Collapse(int ec, TfAnchor position);

		[SecurityCritical]
		void IsEqualStart(int ec, ITfRange with, TfAnchor position, [MarshalAs(UnmanagedType.Bool)] out bool equal);

		[SecurityCritical]
		void IsEqualEnd(int ec, ITfRange with, TfAnchor position, [MarshalAs(UnmanagedType.Bool)] out bool equal);

		[SecurityCritical]
		void CompareStart(int ec, ITfRange with, TfAnchor position, out int result);

		[SecurityCritical]
		void CompareEnd(int ec, ITfRange with, TfAnchor position, out int result);

		[SecurityCritical]
		void AdjustForInsert(int ec, int count, [MarshalAs(UnmanagedType.Bool)] out bool insertOk);

		[SecurityCritical]
		void GetGravity(out TfGravity start, out TfGravity end);

		[SecurityCritical]
		void SetGravity(int ec, TfGravity start, TfGravity end);

		[SecurityCritical]
		void Clone(out ITfRange clone);

		[SecurityCritical]
		void GetContext(out ITfContext context);

		[SecurityCritical]
		void GetExtent(out int start, out int count);

		[SecurityCritical]
		void SetExtent(int start, int count);
	}

	[ComImport]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("D7540241-F9A1-4364-BEFC-DBCD2C4395B7")]
	public interface ITfCompositionView
	{
		[SecurityCritical]
		void GetOwnerClsid(out Guid clsid);

		[SecurityCritical]
		void GetRange(out ITfRange range);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("5F20AA40-B57A-4F34-96AB-3576F377CC79")]
	public interface ITfContextOwnerCompositionSink
	{
		void OnStartComposition(ITfCompositionView view, [MarshalAs(UnmanagedType.Bool)] out bool ok);

		void OnUpdateComposition(ITfCompositionView view, ITfRange rangeNew);

		void OnEndComposition(ITfCompositionView view);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("D40C8AAE-AC92-4FC7-9A11-0EE0E23AA39B")]
	public interface ITfContextComposition
	{
		void StartComposition(int ecWrite, ITfRange range, [MarshalAs(UnmanagedType.Interface)] object sink, [MarshalAs(UnmanagedType.Interface)] out object composition);

		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		void EnumCompositions([MarshalAs(UnmanagedType.Interface)] out IEnumITfCompositionView enumView);

		void FindComposition(int ecRead, ITfRange testRange, [MarshalAs(UnmanagedType.Interface)] out object enumView);

		void TakeOwnership(int ecWrite, ITfCompositionView view, [MarshalAs(UnmanagedType.Interface)] object sink, [MarshalAs(UnmanagedType.Interface)] out object composition);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("86462810-593B-4916-9764-19C08E9CE110")]
	public interface ITfContextOwnerCompositionServices
	{
		void StartComposition(int ecWrite, ITfRange range, [MarshalAs(UnmanagedType.Interface)] object sink, [MarshalAs(UnmanagedType.Interface)] out object composition);

		void EnumCompositions([MarshalAs(UnmanagedType.Interface)] out object enumView);

		void FindComposition(int ecRead, ITfRange testRange, [MarshalAs(UnmanagedType.Interface)] out object enumView);

		void TakeOwnership(int ecWrite, ITfCompositionView view, [MarshalAs(UnmanagedType.Interface)] object sink, [MarshalAs(UnmanagedType.Interface)] out object composition);

		[PreserveSig]
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		int TerminateComposition(ITfCompositionView view);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("5EFD22BA-7838-46CB-88E2-CADB14124F8F")]
	public interface IEnumITfCompositionView
	{
		void Clone(out IEnumTfRanges ranges);

		[PreserveSig]
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		int Next(int count, [Out][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] ITfCompositionView[] compositionview, out int fetched);

		void Reset();

		[PreserveSig]
		int Skip(int count);
	}

	[ComImport]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("f99d3f40-8e32-11d2-bf46-00105a2799b5")]
	public interface IEnumTfRanges
	{
		[SecurityCritical]
		void Clone(out IEnumTfRanges ranges);

		[PreserveSig]
		[SecurityCritical]
		int Next(int count, [Out][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] ITfRange[] ranges, out int fetched);

		[SecurityCritical]
		void Reset();

		[PreserveSig]
		[SecurityCritical]
		int Skip(int count);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("42d4d099-7c1a-4a89-b836-6c6f22160df0")]
	public interface ITfEditRecord
	{
		void GetSelectionStatus([MarshalAs(UnmanagedType.Bool)] out bool selectionChanged);

		void GetTextAndPropertyUpdates(int flags, ref nint properties, int count, out IEnumTfRanges ranges);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("8127d409-ccd3-4683-967a-b43d5b482bf7")]
	public interface ITfTextEditSink
	{
		void OnEndEdit(ITfContext context, int ecReadOnly, ITfEditRecord editRecord);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("8c03d21b-95a7-4ba0-ae1b-7fce12a72930")]
	public interface IEnumTfRenderingMarkup
	{
		void Clone(out IEnumTfRenderingMarkup clone);

		[PreserveSig]
		int Next(int count, [Out][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] TF_RENDERINGMARKUP[] markup, out int fetched);

		void Reset();

		[PreserveSig]
		int Skip(int count);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("a305b1c0-c776-4523-bda0-7c5a2e0fef10")]
	public interface ITfContextRenderingMarkup
	{
		void GetRenderingMarkup(int editCookie, GetRenderingMarkupFlags flags, ITfRange range, out IEnumTfRenderingMarkup enumMarkup);

		void FindNextRenderingMarkup(int editCookie, FindRenderingMarkupFlags flags, ITfRange queryRange, TfAnchor queryAnchor, out ITfRange foundRange, out TF_RENDERINGMARKUP foundMarkup);
	}

	[ComImport]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("1F02B6C5-7842-4EE6-8A0B-9A24183A95CA")]
	public interface ITfInputProcessorProfiles
	{
		[SecurityCritical]
		void stub_Register();

		[SecurityCritical]
		void stub_Unregister();

		[SecurityCritical]
		void stub_AddLanguageProfile();

		[SecurityCritical]
		void stub_RemoveLanguageProfile();

		[SecurityCritical]
		void stub_EnumInputProcessorInfo();

		[SecurityCritical]
		void stub_GetDefaultLanguageProfile();

		[SecurityCritical]
		void stub_SetDefaultLanguageProfile();

		[SecurityCritical]
		void ActivateLanguageProfile(ref Guid clsid, short langid, ref Guid guidProfile);

		[PreserveSig]
		[SecurityCritical]
		int GetActiveLanguageProfile(ref Guid clsid, out short langid, out Guid profile);

		[SecurityCritical]
		void stub_GetLanguageProfileDescription();

		[SecurityCritical]
		void GetCurrentLanguage(out short langid);

		[PreserveSig]
		[SecurityCritical]
		int ChangeCurrentLanguage(short langid);

		[PreserveSig]
		[SecurityCritical]
		int GetLanguageList(out nint langids, out int count);

		[SecurityCritical]
		void EnumLanguageProfiles(short langid, out IEnumTfLanguageProfiles enumIPP);

		[SecurityCritical]
		void stub_EnableLanguageProfile();

		[SecurityCritical]
		void stub_IsEnabledLanguageProfile();

		[SecurityCritical]
		void stub_EnableLanguageProfileByDefault();

		[SecurityCritical]
		void stub_SubstituteKeyboardLayout();
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("3d61bf11-ac5f-42c8-a4cb-931bcc28c744")]
	public interface IEnumTfLanguageProfiles
	{
		void Clone(out IEnumTfLanguageProfiles enumIPP);

		[PreserveSig]
		int Next(int count, [Out][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] TF_LANGUAGEPROFILE[] profiles, out int fetched);

		void Reset();

		void Skip(int count);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("43c9fe15-f494-4c17-9de2-b8a4ac350aa8")]
	public interface ITfLanguageProfileNotifySink
	{
		void OnLanguageChange(short langid, [MarshalAs(UnmanagedType.Bool)] out bool bAccept);

		void OnLanguageChanged();
	}

	[ComImport]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("8ded7393-5db1-475c-9e71-a39111b0ff67")]
	public interface ITfDisplayAttributeMgr
	{
		[SecurityCritical]
		void OnUpdateInfo();

		[SecurityCritical]
		void stub_EnumDisplayAttributeInfo();

		[SecurityCritical]
		void GetDisplayAttributeInfo(ref Guid guid, out ITfDisplayAttributeInfo info, out Guid clsid);
	}

	[ComImport]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("70528852-2f26-4aea-8c96-215150578932")]
	public interface ITfDisplayAttributeInfo
	{
		[SecurityCritical]
		void stub_GetGUID();

		[SecurityCritical]
		void stub_GetDescription();

		[SecurityCritical]
		void GetAttributeInfo(out TF_DISPLAYATTRIBUTE attr);

		[SecurityCritical]
		void stub_SetAttributeInfo();

		[SecurityCritical]
		void stub_Reset();
	}

	[ComImport]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("c3acefb5-f69d-4905-938f-fcadcf4be830")]
	public interface ITfCategoryMgr
	{
		[SecurityCritical]
		void stub_RegisterCategory();

		[SecurityCritical]
		void stub_UnregisterCategory();

		[SecurityCritical]
		void stub_EnumCategoriesInItem();

		[SecurityCritical]
		void stub_EnumItemsInCategory();

		[SecurityCritical]
		void stub_FindClosestCategory();

		[SecurityCritical]
		void stub_RegisterGUIDDescription();

		[SecurityCritical]
		void stub_UnregisterGUIDDescription();

		[SecurityCritical]
		void stub_GetGUIDDescription();

		[SecurityCritical]
		void stub_RegisterGUIDDWORD();

		[SecurityCritical]
		void stub_UnregisterGUIDDWORD();

		[SecurityCritical]
		void stub_GetGUIDDWORD();

		[SecurityCritical]
		void stub_RegisterGUID();

		[PreserveSig]
		[SecurityCritical]
		int GetGUID(int guidatom, out Guid guid);

		[SecurityCritical]
		void stub_IsEqualTfGuidAtom();
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("aa80e80c-2021-11d2-93e0-0060b067b86e")]
	public interface ITfContextOwner
	{
		void GetACPFromPoint(ref POINT point, GetPositionFromPointFlags flags, out int position);

		void GetTextExt(int start, int end, out RECT rect, [MarshalAs(UnmanagedType.Bool)] out bool clipped);

		void GetScreenExt(out RECT rect);

		void GetStatus(out TS_STATUS status);

		void GetWnd(out nint hwnd);

		void GetValue(ref Guid guidAttribute, out object varValue);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("b23eb630-3e1c-11d3-a745-0050040ab407")]
	public interface ITfContextOwnerServices
	{
		void stub_OnLayoutChange();

		void stub_OnStatusChange();

		void stub_OnAttributeChange();

		void stub_Serialize();

		void stub_Unserialize();

		void stub_ForceLoadProperty();

		void CreateRange(int acpStart, int acpEnd, out ITfRangeACP range);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("a615096f-1c57-4813-8a15-55ee6e5a839c")]
	public interface ITfTransitoryExtensionSink
	{
		void OnTransitoryExtensionUpdated(ITfContext context, int ecReadOnly, ITfRange rangeResult, ITfRange rangeComposition, [MarshalAs(UnmanagedType.Bool)] out bool fDeleteResultRange);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("fde1eaee-6924-4cdf-91e7-da38cff5559d")]
	public interface ITfInputScope
	{
		void GetInputScopes(out nint ppinputscopes, out int count);

		[PreserveSig]
		int GetPhrase(out nint ppbstrPhrases, out int count);

		[PreserveSig]
		int GetRegularExpression([MarshalAs(UnmanagedType.BStr)] out string desc);

		[PreserveSig]
		int GetSRGC([MarshalAs(UnmanagedType.BStr)] out string desc);

		[PreserveSig]
		int GetXML([MarshalAs(UnmanagedType.BStr)] out string desc);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("3bdd78e2-c16e-47fd-b883-ce6facc1a208")]
	public interface ITfMouseTrackerACP
	{
		[PreserveSig]
		int AdviceMouseSink(ITfRangeACP range, ITfMouseSink sink, out int dwCookie);

		[PreserveSig]
		int UnadviceMouseSink(int dwCookie);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("a1adaaa2-3a24-449d-ac96-5183e7f5c217")]
	public interface ITfMouseSink
	{
		[PreserveSig]
		[SecurityCritical]
		[SuppressUnmanagedCodeSecurity]
		int OnMouseEvent(int edge, int quadrant, int btnStatus, [MarshalAs(UnmanagedType.Bool)] out bool eaten);
	}

	public const int TF_CLIENTID_NULL = 0;

	public const char TS_CHAR_EMBEDDED = '￼';

	public const char TS_CHAR_REGION = '\0';

	public const char TS_CHAR_REPLACEMENT = '\ufffd';

	public const int TS_DEFAULT_SELECTION = -1;

	public const int TS_S_ASYNC = 262912;

	public const int TS_E_NOSELECTION = -2147220987;

	public const int TS_E_NOLAYOUT = -2147220986;

	public const int TS_E_INVALIDPOINT = -2147220985;

	public const int TS_E_SYNCHRONOUS = -2147220984;

	public const int TS_E_READONLY = -2147220983;

	public const int TS_E_FORMAT = -2147220982;

	public const int TF_INVALID_COOKIE = -1;

	public const int TF_DICTATION_ON = 1;

	public const int TF_COMMANDING_ON = 8;

	public static readonly Guid IID_ITextStoreACPSink = new Guid(584338580u, 42009, 17730, 162, 114, 174, 38, 9, 62, 206, 207);

	public static readonly Guid IID_ITfThreadFocusSink = new Guid(3237075724u, 14880, 16476, 163, 3, 150, 182, 1, 10, 136, 95);

	public static readonly Guid IID_ITfTextEditSink = new Guid(2166871049u, 52435, 18051, 150, 122, 180, 61, 91, 72, 43, 247);

	public static readonly Guid IID_ITfLanguageProfileNotifySink = new Guid(1137311253u, 62612, 19479, 157, 226, 184, 164, 172, 53, 10, 168);

	public static readonly Guid IID_ITfCompartmentEventSink = new Guid(1950006623u, 62061, 18655, 140, 197, 35, 132, 146, 65, 155, 100);

	public static readonly Guid IID_ITfTransitoryExtensionSink = new Guid(2786396527u, 7255, 18451, 138, 21, 85, 238, 110, 90, 131, 156);

	public static readonly Guid GUID_TFCAT_TIP_KEYBOARD = new Guid(880041059u, 45808, 18308, 139, 103, 94, 18, 200, 112, 26, 49);

	public static readonly Guid GUID_PROP_ATTRIBUTE = new Guid(884233840, 29990, 4562, 161, 71, 0, 16, 90, 39, 153, 181);

	public static readonly Guid GUID_PROP_LANGID = new Guid(847302176u, 32818, 4562, 182, 3, 0, 16, 90, 39, 153, 181);

	public static readonly Guid GUID_PROP_READING = new Guid(1415837632u, 36401, 4562, 191, 70, 0, 16, 90, 39, 153, 181);

	public static readonly Guid GUID_PROP_INPUTSCOPE = new Guid(387177818, 26855, 19035, 154, 246, 89, 42, 89, 92, 119, 141);

	public static readonly Guid GUID_COMPARTMENT_KEYBOARD_DISABLED = new Guid(1906684499, 6481, 18027, 159, 188, 156, 136, 8, 250, 132, 242);

	public static Guid GUID_COMPARTMENT_KEYBOARD_OPENCLOSE = new Guid(1478965933, 443, 16740, 149, 198, 117, 91, 160, 181, 22, 45);

	public static readonly Guid GUID_COMPARTMENT_HANDWRITING_OPENCLOSE = new Guid(4188941419u, 6246, 17249, 175, 114, 122, 163, 9, 72, 137, 14);

	public static readonly Guid GUID_COMPARTMENT_SPEECH_DISABLED = new Guid(1455801863, 1795, 20057, 142, 82, 203, 200, 78, 139, 190, 53);

	public static readonly Guid GUID_COMPARTMENT_SPEECH_OPENCLOSE = new Guid(1414359651u, 58088, 18258, 187, 209, 0, 9, 96, 188, 160, 131);

	public static readonly Guid GUID_COMPARTMENT_SPEECH_GLOBALSTATE = new Guid(710213262, 3336, 17932, 167, 93, 135, 3, 95, 244, 54, 197);

	public static readonly Guid GUID_COMPARTMENT_KEYBOARD_INPUTMODE_CONVERSION = new Guid(3438304728u, 19079, 4567, 166, 226, 0, 6, 91, 132, 67, 92);

	public static readonly Guid GUID_COMPARTMENT_KEYBOARD_INPUTMODE_SENTENCE = new Guid(3438304729u, 19079, 4567, 166, 226, 0, 6, 91, 132, 67, 92);

	public static readonly Guid GUID_COMPARTMENT_TRANSITORYEXTENSION = new Guid(2346928117u, 51104, 4567, 180, 8, 0, 6, 91, 132, 67, 92);

	public static readonly Guid GUID_COMPARTMENT_TRANSITORYEXTENSION_DOCUMENTMANAGER = new Guid(2346928119u, 51104, 4567, 180, 8, 0, 6, 91, 132, 67, 92);

	public static readonly Guid GUID_COMPARTMENT_TRANSITORYEXTENSION_PARENT = new Guid(2346928120u, 51104, 4567, 180, 8, 0, 6, 91, 132, 67, 92);

	public static readonly Guid Clsid_SpeechTip = new Guid(3703402408u, 815, 4563, 181, 177, 0, 192, 79, 195, 36, 161);

	public static readonly Guid Guid_Null = new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

	public static readonly Guid IID_ITfFnCustomSpeechCommand = new Guid(4238787401u, 41263, 17315, 141, 214, 90, 90, 66, 130, 87, 123);

	public static readonly Guid IID_ITfFnReconversion = new Guid("4cea93c0-0a58-11d3-8df0-00105a2799b5");

	public static readonly Guid IID_ITfFnConfigure = new Guid(2297784262u, 5975, 18936, 161, 178, 137, 35, 76, 30, 239, 249);

	public static readonly Guid IID_ITfFnConfigureRegisterWord = new Guid(3147137162u, 28047, 19402, 132, 0, 83, 144, 181, 134, 174, 223);

	public static readonly Guid TSATTRID_Font_FaceName = new Guid(3040259766u, 1339, 20152, 182, 90, 80, 218, 30, 129, 231, 46);

	public static readonly Guid TSATTRID_Font_SizePts = new Guid(3360240386u, 42473, 17773, 175, 4, 128, 5, 228, 19, 15, 3);

	public static readonly Guid TSATTRID_Font_Style_Height = new Guid(2123592823, 4838, 17803, 146, 106, 31, 164, 78, 232, 243, 145);

	public static readonly Guid TSATTRID_Text_VerticalWriting = new Guid(1807384981, 1135, 20137, 179, 17, 151, 253, 102, 196, 39, 75);

	public static readonly Guid TSATTRID_Text_Orientation = new Guid(1806397567u, 34693, 19513, 139, 82, 150, 248, 120, 48, 63, 251);

	public static readonly Guid TSATTRID_Text_ReadOnly = new Guid(2239981079u, 56882, 19197, 165, 15, 162, 219, 17, 14, 110, 77);

	public static readonly Guid GUID_SYSTEM_FUNCTIONPROVIDER = new Guid("9a698bb0-0f21-11d3-8df1-00105a2799b5");

	public const uint CFS_DEFAULT = 0u;

	public const uint CFS_RECT = 1u;

	public const uint CFS_POINT = 2u;

	public const uint CFS_FORCE_POSITION = 32u;

	public const uint WM_IME_COMPOSITION = 271u;

	[DllImport("msctf.dll")]
	[SuppressUnmanagedCodeSecurity]
	[SecurityCritical]
	public static extern int TF_CreateThreadMgr(out ITfThreadMgr threadManager);

	[DllImport("msctf.dll")]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	public static extern int TF_CreateInputProcessorProfiles(out ITfInputProcessorProfiles profiles);

	[DllImport("msctf.dll")]
	[SuppressUnmanagedCodeSecurity]
	[SecurityCritical]
	public static extern int TF_CreateDisplayAttributeMgr(out ITfDisplayAttributeMgr dam);

	[DllImport("msctf.dll")]
	[SuppressUnmanagedCodeSecurity]
	[SecurityCritical]
	public static extern int TF_CreateCategoryMgr(out ITfCategoryMgr catmgr);

	[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
	public static extern int GetKeyboardLayoutList(int size, [Out][MarshalAs(UnmanagedType.LPArray)] nint[] hkls);

	[DllImport("imm32.dll")]
	public static extern nint ImmGetContext(nint hWnd);

	[DllImport("imm32.dll")]
	public static extern int ImmReleaseContext(nint hWnd, nint hIMC);

	[DllImport("imm32.dll")]
	public static extern bool ImmSetCompositionWindow(nint hIMC, ref COMPOSITIONFORM lpCompForm);

	[DllImport("imm32.dll")]
	public static extern bool ImmGetOpenStatus(nint hIMC);
}
