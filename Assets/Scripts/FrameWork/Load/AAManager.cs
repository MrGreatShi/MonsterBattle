using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

public class AAManager : SingletonMono<AAManager>
{
    private sealed class AssetInfo
    {
        public AsyncOperationHandle<Object> handle;
        public CancellationTokenSource cts;
        public UniTaskCompletionSource<Object> waiters;
        public int refCount;
    }

    private readonly Dictionary<string, AssetInfo> assetDic =
        new Dictionary<string, AssetInfo>(StringComparer.Ordinal);

    public async UniTask<Object> LoadAssetAsync(string assetName)
    {
        if (string.IsNullOrWhiteSpace(assetName))
        {
            throw new ArgumentException("Asset address cannot be null or empty.", nameof(assetName));
        }

        if (assetDic.TryGetValue(assetName, out AssetInfo info))
        {
            info.refCount++;
            if (info.cts == null)
            {
                return info.handle.Result;
            }

            // 只有首个请求等待 Addressables，后续请求共享它的结果。
            info.waiters ??= new UniTaskCompletionSource<Object>();
            return await info.waiters.Task;
        }

        info = new AssetInfo
        {
            handle = Addressables.LoadAssetAsync<Object>(assetName),
            cts = new CancellationTokenSource(),
            refCount = 1
        };
        assetDic.Add(assetName, info);

        Object asset;
        try
        {
            asset = await info.handle.ToUniTask(cancellationToken: info.cts.Token, cancelImmediately: true);
            if (asset == null)
            {
                throw new InvalidOperationException($"Addressable '{assetName}' returned no asset.");
            }
        }
        catch (Exception ex)
        {
            // 主动取消时 Release 已移除记录并负责释放句柄。加载失败则在此统一清理。
            if (assetDic.TryGetValue(assetName, out AssetInfo current) && ReferenceEquals(current, info))
            {
                assetDic.Remove(assetName);
                if (info.handle.IsValid())
                {
                    Addressables.Release(info.handle);
                }
            }
            info.waiters?.TrySetException(ex);
            throw;
        }
        finally
        {
            info.cts.Dispose();
            info.cts = null;
        }

        info.waiters?.TrySetResult(asset);
        info.waiters = null;
        return asset;
    }

    public bool Release(string assetName)
    {
        if (!assetDic.TryGetValue(assetName, out AssetInfo info))
        {
            return false;
        }

        if (--info.refCount > 0)
        {
            return true;
        }

        // Cancel 会同步恢复等待者，先移除记录，避免重复释放。
        assetDic.Remove(assetName);
        info.cts?.Cancel();
        if (info.handle.IsValid())
        {
            Addressables.Release(info.handle);
        }
        return true;
    }
}
