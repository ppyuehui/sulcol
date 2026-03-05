using System;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.Modules;

namespace Sulzer.Sultech.SultechFramework
{
	public class CUnitTypeModel : ISerializable
	{
		public delegate void UnitTypeChangedEventHandler(mdlSulcolGlobals.UnitType aNewUnitType);

		private mdlSulcolGlobals.UnitType mUnitType;

		private UnitTypeChangedEventHandler UnitTypeChangedEvent;

		public mdlSulcolGlobals.UnitType unitType
		{
			get
			{
				return mUnitType;
			}
			set
			{
				mUnitType = value;
				UnitTypeChangedEvent?.Invoke(mUnitType);
			}
		}

		public event UnitTypeChangedEventHandler UnitTypeChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				UnitTypeChangedEvent = (UnitTypeChangedEventHandler)Delegate.Combine(UnitTypeChangedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				UnitTypeChangedEvent = (UnitTypeChangedEventHandler)Delegate.Remove(UnitTypeChangedEvent, value);
			}
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			mUnitType = (mdlSulcolGlobals.UnitType)Conversions.ToInteger(cXmlSerializer.ReadField("UnitType"));
			cXmlSerializer = null;
			UnitTypeChangedEvent?.Invoke(mUnitType);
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
			cXmlSerializer.WriteField("UnitType", mUnitType);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
