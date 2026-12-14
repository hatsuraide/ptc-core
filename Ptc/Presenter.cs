using System;
using System.Diagnostics;

namespace Ptc;

public class Presenter<ModelType, ViewType> : MarshalByRefObject
{
	private ViewType _view;

	private ModelType _model;

	public virtual ViewType View
	{
		[DebuggerStepThrough]
		get
		{
			return _view;
		}
		[DebuggerStepThrough]
		set
		{
			_view = value;
		}
	}

	public virtual ModelType Model
	{
		[DebuggerStepThrough]
		get
		{
			return _model;
		}
		[DebuggerStepThrough]
		set
		{
			_model = value;
		}
	}

	[DebuggerStepThrough]
	public Presenter()
	{
	}

	[DebuggerStepThrough]
	public Presenter(ModelType model, ViewType view)
	{
		_view = view;
		_model = model;
	}
}
