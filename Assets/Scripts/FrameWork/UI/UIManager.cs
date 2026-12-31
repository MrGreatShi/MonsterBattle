using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public class UIManager : SingletonMono<UIManager>
{
    private readonly Dictionary<string, WindowBase> windowDic = new Dictionary<string, WindowBase>();
    public enum UILayer
    {
        Bottom,
        Middle,
        Top,
        System
    }
    private readonly Dictionary<UILayer, RectTransform> layerDic = new Dictionary<UILayer, RectTransform>();
    private readonly ResourceAcqHandler<GameObject> handler = new ResourceAcqHandler<GameObject>();
    [SerializeField] private Transform UIRoot;
    void Start()
    {
        EnsureLayers();
    }
    private void EnsureLayers()
    {
        if(UIRoot == null)
        {
            UIRoot = new GameObject("UIRoot").transform;
            UIRoot.SetParent(null);
            UIRoot.localPosition = Vector3.zero;
            UIRoot.localScale = Vector3.one;
        }
        DontDestroyOnLoad(UIRoot.gameObject);
        foreach(UILayer layer in Enum.GetValues(typeof(UILayer)))
        {
            GameObject layerObject = new GameObject(layer.ToString());
            Canvas canvas = layerObject.AddComponent<Canvas>();
            layerObject.AddComponent<GraphicRaycaster>();
            RectTransform layerTransform = layerObject.GetComponent<RectTransform>();
            layerTransform.SetParent(UIRoot);
            layerTransform.localPosition = Vector3.zero;
            layerTransform.localScale = Vector3.one;            
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = (int)layer;
            layerDic[layer] = layerTransform;
        }
    }

    public void Show(string key, object args = null, bool useAnimation = true)
    {
        if (windowDic.TryGetValue(key, out WindowBase window))
        {
            if (window != null)
            {
                if (!window.IsVisible)
                {
                    
                    window.Show(args, useAnimation);
                    window.transform.SetAsLastSibling();
                }
                return;
            }

            // 实例被外部销毁时，先清理旧引用。
            Close(key);
        }

        LoadWindowAsync(key, args, useAnimation).Forget();
    }

    private async UniTask LoadWindowAsync(string key, object args, bool useAnimation)
    {
        GameObject prefab = await handler.LoadAsync(key);
        // 同一加载完成时可能唤醒多个 Show 请求，只创建一个窗口。
        if (prefab == null || (windowDic.TryGetValue(key, out var existing) && existing != null))
        {
            return;
        }

        WindowBase window = null;
        try
        {
            if (!prefab.TryGetComponent(out WindowBase template))
            {
                Debug.LogError($"[UIManager] Window prefab '{key}' does not have a WindowBase component.");
                handler.Release(key);
                return;
            }
            var windowObject = Instantiate(prefab);
            window = windowObject.GetComponent<WindowBase>();
            windowObject.transform.SetParent(layerDic[window.Layer], false);
            windowDic[key] = window;
            Debug.Log($"[UIManager] Window '{key}' loaded and instantiated successfully.");
        }
        catch(Exception e)
        {
            Debug.LogError($"[UIManager] Failed to instantiate window '{key}': {e.Message}");
            if (window != null)
            {
                Destroy(window.gameObject);
            }
            handler.Release(key, afterDestroy: window != null);
            throw e;
        }

        window.Show(args, useAnimation);
        window.transform.SetAsLastSibling();
    }

    public void Hide(string key, bool useAnimation = true)
    {
        if (windowDic.TryGetValue(key, out WindowBase window) && window != null && window.IsVisible)
        {
            if(window.DestroyOnHide)
            {
                Close(key);
                return;
            }
            window.Hide(useAnimation);
        }
    }

    public bool Close(string key)
    {
        if (!windowDic.TryGetValue(key, out WindowBase window))
        {
            return handler.Release(key);
        }

        windowDic.Remove(key);
        if (window != null)
        {
            Destroy(window.gameObject);
        }
        handler.Release(key, afterDestroy: window != null);
        return true;
    }
    public void CloseAll()
    {
        foreach (var key in new List<string>(windowDic.Keys))
        {
            Close(key);
        }
    }

    internal bool IsWindowVisible(string key) =>
        windowDic.TryGetValue(key, out WindowBase window) && window != null && window.IsVisible;
}
