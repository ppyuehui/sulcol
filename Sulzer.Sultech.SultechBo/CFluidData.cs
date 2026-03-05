using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CFluidData : ISerializable
	{
		public delegate void FluidElementAddedEventHandler(CFluidElement aFluidElement, CFluidElement aExistingElement);

		public delegate void FluidelementRemovedEventHandler(string aFluidElementId);

		private Collection mFluidElements;

		private CStringValue mFluidName;

		private CValue mSystemFactor;

		private string mFluidId;

		private FluidElementAddedEventHandler FluidElementAddedEvent;

		private FluidelementRemovedEventHandler FluidelementRemovedEvent;

		public Collection fluidElements => mFluidElements;

		public CValue Systemfactor => mSystemFactor;

		public string FluidId
		{
			get
			{
				return mFluidId;
			}
			set
			{
				mFluidId = value;
			}
		}

		public CStringValue FluidName => mFluidName;

		public CFluidElement Alignment
		{
			get
			{
				if ((int)checked(anAlignment + 1) > mFluidElements.Count)
				{
					return (CFluidElement)mFluidElements[1];
				}
				return (CFluidElement)mFluidElements[(int)checked(anAlignment + 1)];
			}
		}

		public CFluidElement fluidElement => (CFluidElement)mFluidElements[aIndex];

		public event FluidElementAddedEventHandler FluidElementAdded
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				FluidElementAddedEvent = (FluidElementAddedEventHandler)Delegate.Combine(FluidElementAddedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				FluidElementAddedEvent = (FluidElementAddedEventHandler)Delegate.Remove(FluidElementAddedEvent, value);
			}
		}

		public event FluidelementRemovedEventHandler FluidelementRemoved
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				FluidelementRemovedEvent = (FluidelementRemovedEventHandler)Delegate.Combine(FluidelementRemovedEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				FluidelementRemovedEvent = (FluidelementRemovedEventHandler)Delegate.Remove(FluidelementRemovedEvent, value);
			}
		}

		public void Init(string aFluidName, string aFluidId, CSection.eSectionType aSectionType)
		{
			FluidId = aFluidId;
			FluidName.RawValue = aFluidName;
			AddNew();
			AddNew();
		}

		public CFluidData Copy(CSection.eSectionType aSectionType)
		{
			CFluidData cFluidData = new CFluidData();
			string newKey = CProject.KeyProvider.GetNewKey("Fluid_");
			cFluidData.Init(newKey, newKey, aSectionType);
			CFluidData cFluidData2 = cFluidData;
			cFluidData2.Clear();
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mFluidElements.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CFluidElement cFluidElement = (CFluidElement)enumerator.Current;
					cFluidData.Add(cFluidElement.Copy());
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			cFluidData2 = null;
			CFluidData result = cFluidData;
			cFluidData = null;
			return result;
		}

		public CFluidData()
		{
			mFluidElements = new Collection();
			mFluidName = new CStringValue();
			mSystemFactor = ValueFactory.CreateDimensionlessValue(1.0, Limit.GREATER_ZERO, 2.0, "fixed", "fixed");
		}

		public CFluidElement Add(CFluidElement aFluidElement)
		{
			aFluidElement.Description.RawValue = "Load " + Conversions.ToString(checked(mFluidElements.Count + 1));
			mFluidElements.Add(aFluidElement, aFluidElement.id);
			FluidElementAddedEvent?.Invoke(aFluidElement, null);
			return aFluidElement;
		}

		public CFluidElement InsertBefore(CFluidElement aNewFluidElement, CFluidElement aExistingElement)
		{
			aNewFluidElement.Description.RawValue = "Load " + Conversions.ToString(checked(mFluidElements.Count + 1));
			mFluidElements.Add(aNewFluidElement, aNewFluidElement.id, aExistingElement.id);
			FluidElementAddedEvent?.Invoke(aNewFluidElement, aExistingElement);
			return aNewFluidElement;
		}

		public void Remove(string aFluidElementId)
		{
			mFluidElements.Remove(aFluidElementId);
			FluidelementRemovedEvent?.Invoke(aFluidElementId);
		}

		public void Clear()
		{
			while (mFluidElements.Count > 0)
			{
				mFluidElements.Remove(1);
			}
		}

		public CFluidElement AddNew()
		{
			CFluidElement cFluidElement = new CFluidElement();
			string newKey = CProject.KeyProvider.GetNewKey("Load");
			cFluidElement.Init(newKey, "Load " + Conversions.ToString(checked(mFluidElements.Count + 1)));
			Add(cFluidElement);
			CFluidElement result = cFluidElement;
			cFluidElement = null;
			return result;
		}

		public double GetMinRhoL()
		{
			double num = 999999.0;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mFluidElements.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CFluidElement cFluidElement = (CFluidElement)enumerator.Current;
					if (num > cFluidElement.RhoL.SI)
					{
						num = cFluidElement.RhoL.SI;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return num;
		}

		public double GetMaxFlowL()
		{
			double num = 0.0;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mFluidElements.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CFluidElement cFluidElement = (CFluidElement)enumerator.Current;
					num = mdlSupport.Max(num, cFluidElement.FlowL.SI);
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return num;
		}

		public CFluidElement GetFlowMaxLiq()
		{
			CFluidElement result = null;
			IEnumerator enumerator = default(IEnumerator);
			try
			{
				enumerator = mFluidElements.GetEnumerator();
				double sI = default(double);
				while (enumerator.MoveNext())
				{
					CFluidElement cFluidElement = (CFluidElement)enumerator.Current;
					if (sI < cFluidElement.FlowL.SI)
					{
						sI = cFluidElement.FlowL.SI;
						result = cFluidElement;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return result;
		}

		protected override void Finalize()
		{
			mFluidElements = null;
			mFluidName = null;
			mSystemFactor = null;
			base.Finalize();
		}

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			if (((aXmlSerializer.FileVersion < 6200) & (aXmlSerializer.FileVersion > 6000)) | (aXmlSerializer.FileVersion < 2000))
			{
				CBoolValue cBoolValue = new CBoolValue();
				cXmlSerializer.ReadSerializable("OnlyOneLoading", cBoolValue);
				CFluidElement cFluidElement = new CFluidElement();
				CFluidElement cFluidElement2 = new CFluidElement();
				cXmlSerializer.ReadSerializable("Top", cFluidElement);
				mSystemFactor.US = cFluidElement.TmpSystemFactor.US;
				mFluidName.RawValue = Conversions.ToString(cXmlSerializer.ReadField("FluidName"));
				mFluidElements.Add(cFluidElement, cFluidElement.id);
				if (!cBoolValue.RawValue)
				{
					cXmlSerializer.ReadSerializable("Bottom", cFluidElement2);
					mFluidElements.Add(cFluidElement2, cFluidElement2.id);
				}
			}
			else
			{
				cXmlSerializer.ReadCollection("FluidElements", mFluidElements);
				cXmlSerializer.ReadSerializable("FluidName", mFluidName);
				cXmlSerializer.ReadSerializable("SystemFactor", mSystemFactor);
			}
			mFluidId = Conversions.ToString(cXmlSerializer.ReadField("FluidId"));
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
			cXmlSerializer.WriteCollection("FluidElements", mFluidElements);
			cXmlSerializer.WriteSerializable("FluidName", mFluidName);
			cXmlSerializer.WriteSerializable("SystemFactor", mSystemFactor);
			cXmlSerializer.WriteField("FluidId", mFluidId);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}
	}
}
