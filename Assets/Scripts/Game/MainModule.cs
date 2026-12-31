using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class MainModule : MonoBehaviour
{
    async void Start()
    {
        // 支持直接从主场景进入 Play Mode。
        await EquipmentGrowthSettings.LoadAsync();
        if (this == null) return;
        UIManager.Instance.Show("MainWindow");
    }
}
