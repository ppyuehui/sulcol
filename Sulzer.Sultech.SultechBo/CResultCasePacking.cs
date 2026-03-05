using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public class CResultCasePacking : ISerializable
	{
		private CFluidResultElement mTop;

		private CFluidResultElement mBottom;

		private CValue mAverageHoldup;

		private CValue mPressureDifference;

		public CFluidResultElement Alignment
		{
			get
			{
				CFluidResultElement result = null;
				switch (anAlignment)
				{
				case CSection.eAlignment.eaTop:
					result = Top;
					break;
				case CSection.eAlignment.eaBottom:
					result = Bottom;
					break;
				}
				return result;
			}
			set
			{
				switch (anAlignment)
				{
				case CSection.eAlignment.eaTop:
					Top = value;
					break;
				case CSection.eAlignment.eaBottom:
					Bottom = value;
					break;
				}
			}
		}

		private CFluidResultElement Bottom
		{
			get
			{
				return mBottom;
			}
			set
			{
				mBottom = value;
			}
		}

		private CFluidResultElement Top
		{
			get
			{
				return mTop;
			}
			set
			{
				mTop = value;
			}
		}

		public CValue PressureDrop => mPressureDifference;

		public CValue AverageHoldup => mAverageHoldup;

		public void Deserialize(CXmlSerializer aXmlSerializer)
		{
			CXmlSerializer cXmlSerializer = aXmlSerializer;
			cXmlSerializer.XMLSerializer_Open(this);
			cXmlSerializer.ReadSerializable("Top", mTop);
			cXmlSerializer.ReadSerializable("Bottom", mBottom);
			cXmlSerializer.ReadSerializable("AverageHoldup", mAverageHoldup);
			cXmlSerializer.ReadSerializable("PressureDifference", mPressureDifference);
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
			cXmlSerializer.WriteSerializable("Top", mTop);
			cXmlSerializer.WriteSerializable("Bottom", mBottom);
			cXmlSerializer.WriteSerializable("AverageHoldup", mAverageHoldup);
			cXmlSerializer.WriteSerializable("PressureDifference", mPressureDifference);
			cXmlSerializer = null;
		}

		void ISerializable.Serialize(CXmlSerializer aXmlSerializer)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Serialize
			this.Serialize(aXmlSerializer);
		}

		private void ClassInitialize()
		{
			mAverageHoldup = ValueFactory.CreatePercentValue(0.0, Limit.GREATER_ZERO, 100.0, "#0.0", "#0.0", "Holdup__", "Holdup__");
			mPressureDifference = ValueFactory.CreatePressureValue(0.0, Limit.GREATER_ZERO, Limit.BIGGEST_DOUBLE_VALUE, "#0.00", "#0.00", "Dp section__", "Dp section__");
			mTop = new CFluidResultElement();
			mBottom = new CFluidResultElement();
		}

		public CResultCasePacking()
		{
			ClassInitialize();
		}

		private void ClassTerminate()
		{
			mAverageHoldup = null;
			mPressureDifference = null;
			mTop = null;
			mBottom = null;
		}

		protected override void Finalize()
		{
			ClassTerminate();
			base.Finalize();
		}
	}
}
