using UnityEngine;
using Cysharp.Threading.Tasks;

public abstract class WindowBase : MonoBehaviour
{
    public abstract string windowName { get; }
    [SerializeField] private UIManager.UILayer layer = UIManager.UILayer.Middle;
    public UIManager.UILayer Layer => layer;
    [SerializeField] private bool useShowAnimation = false;
    [SerializeField] private bool useHideAnimation = false;
    [SerializeField] private bool destroyOnHide = false;
    [SerializeField] private bool useStack = true;
    public bool UseStack => useStack;
    public bool DestroyOnHide => destroyOnHide;
    private bool isVisible = false;
    public bool IsVisible => isVisible;
    private bool interactive = true;
    void Awake()
    {
        OnCreate();
    }
    public async void Show(object args = null, bool useAnimation = true)
    {
        if(IsVisible)
        {
            return;
        }
        gameObject.SetActive(true);
        if (useAnimation && useShowAnimation)
        {
            if (!interactive) return;
            interactive = false;
            await ShowAnimationTask(args);
            interactive = true;
        }
        isVisible = true;
        OnShow(args);
    }
    public async void Hide(bool useAnimation = true)
    {       
        if(!IsVisible)
        {
            return;
        }
        if (useAnimation && useHideAnimation)
        {
            if (!interactive) return;
            interactive = false;
            await HideAnimationTask();
            interactive = true;
        }
        OnHide();
        isVisible = false;
        gameObject.SetActive(false); 
    }
    public void Destroy()
    {
        Destroy(gameObject);
    }

    protected virtual async UniTask ShowAnimationTask(object args = null)
    {
        await UniTask.Yield();
    }
    protected virtual async UniTask HideAnimationTask()
    {
        await UniTask.Yield();
    }
    protected virtual void OnCreate(){Debug.Log($"[{windowName}] Create");}
    protected virtual void OnShow(object args = null){Debug.Log($"[{windowName}] Show");}
    protected virtual void OnHide(){Debug.Log($"[{windowName}] Hide");}
    protected virtual void OnDestroy(){Debug.Log($"[{windowName}] Destroy");}
}
