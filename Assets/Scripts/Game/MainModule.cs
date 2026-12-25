using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class MainModule : MonoBehaviour
{
    void Start()
    {
        UIManager.Instance.Show("MainWindow");
    }
}
