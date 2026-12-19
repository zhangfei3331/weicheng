using System;
using System.Runtime.CompilerServices;
using AGV.Database;
using AGV.Geometry;

namespace AGV.State;

[Serializable]
public abstract class StateBaseWithStateType : StateBase, IStateWithStateType, IState, IDatabaseObject, IComparable<IState>
{
	private string _district;

	private StateType _stateType;

	private Posture _posture;

	public string District
	{
		get
		{
			return _district;
		}
		protected set
		{
			if (string.IsNullOrEmpty(value))
			{
				value = "0";
			}
			if (_district != value)
			{
				_district = value;
				MarkDirty();
			}
		}
	}

	public StateType StateType
	{
		get
		{
			return _stateType;
		}
		set
		{
			if (_stateType != value)
			{
				OnStateTypeChanging(_stateType, value);
				_stateType = value;
				MarkDirty();
			}
		}
	}

	public Posture Posture
	{
		get
		{
			return _posture;
		}
		set
		{
			if (!PostureSimilar(_posture, value) || (double.IsNaN(_posture.Theata) && !double.IsNaN(value.Theata)))
			{
				_posture = value;
				MarkDirty();
			}
			else
			{
				_posture = value;
			}
		}
	}

	protected virtual void OnStateTypeChanging(StateType originalStateType, StateType stateType)
	{
	}

	private static bool PostureSimilar(Posture a, Posture b)
	{
		return Math.Abs(a.X - b.X) < 0.01 && Math.Abs(a.Y - b.Y) < 0.01 && Math.Abs(((Radian)(a.Theata - b.Theata)).Value) < 0.02;
	}

	protected StateBaseWithStateType(string id, ObjectType objectType)
		: base(id, objectType, insertNecessary: false)
	{
		_district = "";
	}

	public override int GetHashCode()
	{
		return base.ObjectType.GetHashCode() ^ base.Id.GetHashCode();
	}

	protected static float GetHeight(string heightString)
	{
		if (string.IsNullOrEmpty(heightString))
		{
			return float.NaN;
		}
		return float.Parse(heightString);
	}

	protected static Posture GetPosture(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return new Posture(double.NaN, double.NaN, double.NaN);
		}
		return Posture.Parse(value);
	}

	[SpecialName]
	string IDatabaseObject.get_Id()
	{
		return base.Id;
	}

	[SpecialName]
	bool IDatabaseObject.get_IsDirty()
	{
		return base.IsDirty;
	}

	void IDatabaseObject.MarkDirty()
	{
		MarkDirty();
	}

	void IDatabaseObject.ClearDirty()
	{
		ClearDirty();
	}
}
