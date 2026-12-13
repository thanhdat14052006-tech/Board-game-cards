using UnityEngine;

public abstract class ManHinh
{
    protected NguCanhGiaoDien NguCanh { get; }
    protected BoVeGiaoDien Ve => NguCanh.Ve;
    protected IDieuPhoiManHinh DieuPhoi => NguCanh.DieuPhoi;
    protected Transform Goc { get; private set; }       

    protected abstract string TenManHinh { get; }
    protected virtual bool ToiNen => true;

    protected ManHinh(NguCanhGiaoDien nguCanh)
    {
        NguCanh = nguCanh;
    }

    public virtual void VaoManHinh() => Hien();
    public virtual void RoiManHinh() { }

    public void Hien()
    {
        Goc = DieuPhoi.TaoManHinhMoi(TenManHinh, ToiNen);
        VeNoiDung();
    }

    protected abstract void VeNoiDung();
}
