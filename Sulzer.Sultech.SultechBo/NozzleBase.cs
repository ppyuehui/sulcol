using Sulzer.Sultech.Graph;
using Sulzer.Sultech.Interfaces;
using Sulzer.Sultech.SultechFramework;

namespace Sulzer.Sultech.SultechBo
{
	public abstract class NozzleBase : InternalBase, IColumnElement
	{
		private IColumnElement mColumnElementBase;

		protected CValue mNozzleDiameter;

		public CValue NozzleDiameter => mNozzleDiameter;

		private string Name
		{
			get
			{
				return mColumnElementBase.Name;
			}
			set
			{
				mColumnElementBase.Name = value;
			}
		}

		private CValue Position => mColumnElementBase.Position;

		private string Remark
		{
			get
			{
				return mColumnElementBase.Remark;
			}
			set
			{
				mColumnElementBase.Remark = value;
			}
		}

		private short SectionNumber
		{
			get
			{
				return mColumnElementBase.SectionNumber;
			}
			set
			{
				mColumnElementBase.SectionNumber = value;
			}
		}

		private CValue Size => mColumnElementBase.Size;

		public override CSketchInfo SketchInfo => base.SketchInfo;

		private bool Visible
		{
			get
			{
				return mColumnElementBase.Visible;
			}
			set
			{
				mColumnElementBase.Visible = value;
			}
		}

		public abstract bool CalculateNozzleDiameter(CSection aSection, bool aOldCalculation = false);

		protected virtual void SetDefaultValues()
		{
		}

		public override void Deserialize(CXmlSerializer aXmlSerializer)
		{
			ISerializable serializable = mColumnElementBase;
			serializable.Deserialize(aXmlSerializer);
			base.Deserialize(aXmlSerializer);
			serializable = null;
		}

		public override void Serialize(CXmlSerializer aXmlSerializer)
		{
			ISerializable serializable = mColumnElementBase;
			serializable.Serialize(aXmlSerializer);
			base.Serialize(aXmlSerializer);
			serializable = null;
		}

		public NozzleBase()
		{
			mColumnElementBase = new ColumnElement();
			mNozzleDiameter = ValueFactory.CreateDiameterValue(0.0, 0.0, Limit.BIGGEST_DOUBLE_VALUE, "#0", "#0", "Nozzle", "Nozzle");
		}

		protected override void Finalize()
		{
			base.Finalize();
			mNozzleDiameter = null;
			mColumnElementBase = null;
		}
	}
}
