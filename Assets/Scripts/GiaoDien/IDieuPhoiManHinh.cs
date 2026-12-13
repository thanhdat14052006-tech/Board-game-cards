using System;
using UnityEngine;

public interface IDieuPhoiManHinh
{
    Transform TaoManHinhMoi(string ten, bool toiNen);   
    void ChuyenSang(ManHinh manHinhMoi);                
    void VeSanh();                                      
    void HenBot(Action luotBot, float doTre);           
    void DungBot();                                      
}
