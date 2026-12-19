using System;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;
using Q3mq8YKQpIp3u0fq7F;

namespace AGV.Database;

public class DbParameter
{
	public const string ParameterNamePrefix = ":";

	private decimal? rCbwPDWdB;

	private string I3SvBJ1Gr;

	private DateTime? LxVaRrMTa;

	private byte[] DDHKPP43x;

	[CompilerGenerated]
	private string ecgFDepWj;

	[CompilerGenerated]
	private ParameterDirection sAdCgX1lQ;

	[CompilerGenerated]
	private DbParameterType TldhYmWQD;

	public string ParameterName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ecgFDepWj;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			ecgFDepWj = value;
		}
	}

	public ParameterDirection Direction
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return sAdCgX1lQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			sAdCgX1lQ = value;
		}
	}

	public bool IsNull
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Value == null;
		}
	}

	public DbParameterType DbType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TldhYmWQD;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			TldhYmWQD = value;
		}
	}

	public object Value
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return DbType switch
			{
				DbParameterType.Binary => DDHKPP43x, 
				DbParameterType.DateTime => LxVaRrMTa, 
				DbParameterType.String => I3SvBJ1Gr, 
				DbParameterType.Numberic => rCbwPDWdB, 
				_ => throw new NotSupportedException(), 
			};
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (value == null)
			{
				rCbwPDWdB = null;
				I3SvBJ1Gr = null;
				LxVaRrMTa = null;
				DDHKPP43x = null;
				return;
			}
			switch (DbType)
			{
			case DbParameterType.Binary:
				if (value.GetType() == typeof(byte[]))
				{
					DDHKPP43x = (byte[])value;
					return;
				}
				break;
			case DbParameterType.DateTime:
				if (value.GetType() == typeof(DateTime))
				{
					LxVaRrMTa = (DateTime)value;
					return;
				}
				if (value.GetType() == typeof(DateTime?))
				{
					LxVaRrMTa = (DateTime?)value;
					return;
				}
				break;
			case DbParameterType.String:
				if (value.GetType() == typeof(string))
				{
					I3SvBJ1Gr = (string)value;
					return;
				}
				break;
			case DbParameterType.Numberic:
				if (value is IConvertible convertible)
				{
					rCbwPDWdB = convertible.ToDecimal(CultureInfo.InvariantCulture);
					return;
				}
				break;
			}
			throw new ArgumentException("Invalid value", "value");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DbParameter(string parameterName, object value)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		this._002Ector(parameterName, mJLpWu2X1(value));
		Value = value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static DbParameterType mJLpWu2X1(object P_0)
	{
		Type type = P_0.GetType();
		if (type == typeof(string))
		{
			return DbParameterType.String;
		}
		if (type == typeof(byte[]))
		{
			return DbParameterType.Binary;
		}
		if (type == typeof(DateTime) || type == typeof(DateTime?))
		{
			return DbParameterType.DateTime;
		}
		if (P_0 is IConvertible)
		{
			return DbParameterType.Numberic;
		}
		throw new ArgumentException("Invalid value", "value");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DbParameter(string parameterName, DbParameterType dbType, ParameterDirection direction = ParameterDirection.Input)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		base._002Ector();
		DbType = dbType;
		if (!parameterName.StartsWith(":"))
		{
			parameterName = ":" + parameterName;
		}
		ParameterName = parameterName;
		Direction = direction;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal JObject Wmns60WAa()
	{
		JObject jObject = new JObject();
		jObject.Add("Name", ParameterName);
		if (Direction != ParameterDirection.Input)
		{
			jObject.Add("Direction", 1);
		}
		switch (DbType)
		{
		case DbParameterType.Binary:
			if (DDHKPP43x != null)
			{
				jObject.Add("Binary", BitConverter.ToString(DDHKPP43x));
			}
			break;
		case DbParameterType.DateTime:
			if (LxVaRrMTa.HasValue)
			{
				jObject.Add("DateTime", LxVaRrMTa.Value);
			}
			break;
		case DbParameterType.String:
			jObject.Add("String", I3SvBJ1Gr);
			break;
		case DbParameterType.Numberic:
			if (rCbwPDWdB.HasValue)
			{
				jObject.Add("Numberic", rCbwPDWdB.ToString());
			}
			break;
		}
		return jObject;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return Wmns60WAa().ToString();
	}
}
