using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;

namespace Sulzer.Sultech.SultechFramework
{
	public class CKeyProvider : ISerializable
	{
		private Collection mCounters;

		public CKeyProvider()
		{
			mCounters = new Collection();
		}

		public void Reset()
		{
			mCounters = new Collection();
		}

		public void ResetCounter(string aPrefix)
		{
			if (mCounters.Contains(aPrefix))
			{
				NewLateBinding.LateSetComplex(mCounters[aPrefix], null, "Value", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			}
		}

		public string GetNewKey(string aPrefix)
		{
			if (!mCounters.Contains(aPrefix))
			{
				CInteger cInteger = new CInteger();
				cInteger.Value = 1;
				cInteger.Key = aPrefix;
				mCounters.Add(cInteger, aPrefix);
			}
			else
			{
				NewLateBinding.LateSetComplex(mCounters[aPrefix], null, "Value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(mCounters[aPrefix], null, "Value", new object[0], null, null, null), 1) }, null, null, OptimisticSet: false, RValueBase: true);
			}
			return Conversions.ToString(Operators.ConcatenateObject(aPrefix, NewLateBinding.LateGet(mCounters[aPrefix], null, "Value", new object[0], null, null, null)));
		}

		protected override void Finalize()
		{
			mCounters = null;
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			short num = default(short);
			if (((aXmlSerializer.FileVersion < 6200) & (aXmlSerializer.FileVersion > 6000)) | (aXmlSerializer.FileVersion < 2000))
			{
				num = Conversions.ToShort(NewLateBinding.LateGet(mCounters["Load"], null, "Value", new object[0], null, null, null));
			}
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadCollection("Counters", mCounters);
			if ((((aXmlSerializer.FileVersion < 6200) & (aXmlSerializer.FileVersion > 6000)) | (aXmlSerializer.FileVersion < 2000)) && num > 0)
			{
				if (mCounters.Contains("Load"))
				{
					NewLateBinding.LateSetComplex(mCounters["Load"], null, "Value", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.ConditionalCompareObjectGreater(num, NewLateBinding.LateGet(mCounters["Load"], null, "Value", new object[0], null, null, null), TextCompare: false), num, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(mCounters["Load"], null, "Value", new object[0], null, null, null)))) }, null, null, OptimisticSet: false, RValueBase: true);
				}
				else
				{
					CInteger cInteger = new CInteger();
					cInteger.Value = num;
					cInteger.Key = "Load";
					mCounters.Add(cInteger, "Load");
				}
			}
			cXmlSerializer = null;
		}

		void ISerializable.Deserialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Deserialize
			this.Deserialize(aXmlSerializer);
		}

		public void Serialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.WriteCollection("Counters", mCounters);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
