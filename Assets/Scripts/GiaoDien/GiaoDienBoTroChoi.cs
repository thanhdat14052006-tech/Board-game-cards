using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class GiaoDienBoTroChoi : MonoBehaviour, IDieuPhoiManHinh
{
    private Transform canvas;
    private Transform gocManHinh;
    private NguCanhGiaoDien nguCanh;
    private IReadOnlyList<TroChoi> cacTro;
    private TrinhPhatNhacNen nhacNen;
    private ManHinh manHinhHienTai;
    private Coroutine luotBot;

    public void KhoiTao(CaiDatTroChoi caiDat)
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        nguCanh = new NguCanhGiaoDien(this, new BoVeGiaoDien(font), new CauHinhBan(), caiDat,
            new BoPhatAmThanh(gameObject, caiDat.AmLuong), new System.Random());
        nhacNen = new TrinhPhatNhacNen(gameObject, caiDat.NhacNen, caiDat.AmLuongNhacNen);

        cacTro = new List<TroChoi> { new TroChoiUno(), new TroChoiPoker(), new TroChoiTienLen() };

        var go = new GameObject("Canvas bộ trò chơi", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(transform, false);
        canvas = go.transform;
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1440, 900);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        DatNenSanh();
        VeSanh();
    }

    private void DatNenSanh()
    {
        Image nen = BoVeGiaoDien.VeNen(canvas, "Nền sân khấu", 0, 0, 0, 0, MauSac.Nen);
        BoVeGiaoDien.GianDay(nen.rectTransform);
        Texture2D nenSanh = Resources.Load<Texture2D>("Sanh/Nen");
        if (nenSanh != null)
            BoVeGiaoDien.PhuAnh(nen.transform, "Ánh đèn tím", nenSanh);
    }

    public void VeSanh()
    {
        nguCanh.AmThanh.Dung();
        ChuyenSang(new ManHinhSanh(nguCanh, cacTro));
    }

    public void ChuyenSang(ManHinh manHinhMoi)
    {
        if (manHinhHienTai != null) manHinhHienTai.RoiManHinh();
        DungBot();
        manHinhHienTai = manHinhMoi;
        manHinhMoi.VaoManHinh();
    }

    public Transform TaoManHinhMoi(string ten, bool toiNen)
    {
        if (gocManHinh != null)
        {
            gocManHinh.gameObject.SetActive(false);
            Destroy(gocManHinh.gameObject);
        }
        Image nen = BoVeGiaoDien.VeNen(canvas, ten, 0, 0, 0, 0, toiNen ? MauSac.LopToi : Color.clear);
        BoVeGiaoDien.GianDay(nen.rectTransform);
        gocManHinh = nen.transform;
        return gocManHinh;
    }

    public void HenBot(Action luot, float doTre)
    {
        if (luotBot == null) luotBot = StartCoroutine(ChoBot(luot, doTre));
    }

    public void DungBot()
    {
        if (luotBot == null) return;
        StopCoroutine(luotBot);
        luotBot = null;
    }

    private IEnumerator ChoBot(Action di, float doTre)
    {
        yield return new WaitForSeconds(doTre);
        luotBot = null;
        di();
    }
}
