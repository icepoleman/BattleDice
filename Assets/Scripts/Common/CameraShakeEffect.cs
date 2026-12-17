using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 從 CFXR CameraShake 拆出的鏡頭震動。掛在物件上呼叫 Play，不依賴 CFXR_Effect。
/// </summary>
public class CameraShakeEffect : MonoBehaviour
{
    public enum ShakeSpace
    {
        Screen,
        World
    }

    public bool useMainCamera = true;
    public List<Camera> cameras = new List<Camera>();
    public float delay;
    public float duration = 1f;
    public ShakeSpace shakeSpace = ShakeSpace.Screen;
    public Vector3 shakeStrength = new Vector3(0.1f, 0.1f, 0.1f);
    public AnimationCurve shakeCurve = AnimationCurve.Linear(0, 1, 1, 0);
    [Range(0f, 0.1f)] public float shakesDelay;
    public float strengthMultiplier = 1f;
    public bool playOnEnable;

    public bool IsShaking { get; private set; }

    readonly Dictionary<Camera, Vector3> camerasPreRenderPosition = new Dictionary<Camera, Vector3>();
    Vector3 shakeVector;
    float delaysTimer;
    float shakeTime;
    bool waitingToShake;

    static bool callbackRegistered;
    static readonly List<CameraShakeEffect> activeShakes = new List<CameraShakeEffect>();

    void OnEnable()
    {
        if (playOnEnable)
            Play();
    }

    void OnDisable()
    {
        StopShake();
    }

    void Update()
    {
        if (!IsShaking && !waitingToShake)
            return;

        shakeTime += Time.deltaTime;
        Animate(shakeTime);
    }

    public void Play()
    {
        StopShake();
        shakeTime = 0f;
        delaysTimer = 0f;
        waitingToShake = true;
        FetchCameras();
    }

    public void StopShake()
    {
        IsShaking = false;
        waitingToShake = false;
        shakeVector = Vector3.zero;
        Unregister(this);
    }

    void Animate(float time)
    {
        float totalDuration = duration + delay;
        if (time < totalDuration)
        {
            if (time < delay)
                return;

            if (!IsShaking)
                BeginShake();

            float delta = Mathf.Clamp01(time / totalDuration);
            if (shakesDelay > 0f)
            {
                delaysTimer += Time.deltaTime;
                if (delaysTimer < shakesDelay)
                    return;

                while (delaysTimer >= shakesDelay)
                    delaysTimer -= shakesDelay;
            }

            Vector3 randomVec = new Vector3(Random.value, Random.value, Random.value);
            Vector3 shakeVec = Vector3.Scale(randomVec, shakeStrength) * (Random.value > 0.5f ? -1f : 1f);
            shakeVector = shakeVec * shakeCurve.Evaluate(delta) * strengthMultiplier;
            return;
        }

        if (IsShaking || waitingToShake)
            StopShake();
    }

    void BeginShake()
    {
        IsShaking = true;
        waitingToShake = false;
        Register(this);
    }

    void FetchCameras()
    {
#if UNITY_EDITOR
        if (!EditorApplication.isPlayingOrWillChangePlaymode)
            return;
#endif
        cameras.RemoveAll(cam => cam == null);
        if (useMainCamera && Camera.main != null && !cameras.Contains(Camera.main))
            cameras.Add(Camera.main);

        camerasPreRenderPosition.Clear();
        foreach (Camera cam in cameras)
        {
            if (cam != null)
                camerasPreRenderPosition[cam] = cam.transform.localPosition;
        }
    }

    void OnPreRenderCamera(Camera cam)
    {
#if UNITY_EDITOR
        if (SceneView.currentDrawingSceneView != null &&
            SceneView.currentDrawingSceneView.camera == cam &&
            !camerasPreRenderPosition.ContainsKey(cam))
        {
            camerasPreRenderPosition.Add(cam, cam.transform.localPosition);
        }
#endif
        if (!IsShaking || !camerasPreRenderPosition.ContainsKey(cam))
            return;

        camerasPreRenderPosition[cam] = cam.transform.localPosition;
        if (Time.timeScale <= 0f)
            return;

        if (shakeSpace == ShakeSpace.Screen)
            cam.transform.localPosition += cam.transform.rotation * shakeVector;
        else
            cam.transform.localPosition += shakeVector;
    }

    void OnPostRenderCamera(Camera cam)
    {
        if (camerasPreRenderPosition.TryGetValue(cam, out Vector3 position))
            cam.transform.localPosition = position;
    }

#if UNITY_2019_1_OR_NEWER
    static void OnPreRenderCameraUrp(ScriptableRenderContext context, Camera cam)
    {
        OnPreRenderCameraStatic(cam);
    }

    static void OnPostRenderCameraUrp(ScriptableRenderContext context, Camera cam)
    {
        OnPostRenderCameraStatic(cam);
    }
#endif

    static void OnPreRenderCameraStatic(Camera cam)
    {
        for (int i = 0; i < activeShakes.Count; i++)
            activeShakes[i].OnPreRenderCamera(cam);
    }

    static void OnPostRenderCameraStatic(Camera cam)
    {
        for (int i = activeShakes.Count - 1; i >= 0; i--)
            activeShakes[i].OnPostRenderCamera(cam);
    }

    static void Register(CameraShakeEffect shake)
    {
        if (!activeShakes.Contains(shake))
            activeShakes.Add(shake);

        if (callbackRegistered)
            return;

#if UNITY_2019_1_OR_NEWER
#if UNITY_2019_3_OR_NEWER
        if (GraphicsSettings.currentRenderPipeline == null)
#else
        if (GraphicsSettings.renderPipelineAsset == null)
#endif
        {
            Camera.onPreRender += OnPreRenderCameraStatic;
            Camera.onPostRender += OnPostRenderCameraStatic;
        }
        else
        {
            RenderPipelineManager.beginCameraRendering += OnPreRenderCameraUrp;
            RenderPipelineManager.endCameraRendering += OnPostRenderCameraUrp;
        }
#else
        Camera.onPreRender += OnPreRenderCameraStatic;
        Camera.onPostRender += OnPostRenderCameraStatic;
#endif
        callbackRegistered = true;
    }

    static void Unregister(CameraShakeEffect shake)
    {
        activeShakes.Remove(shake);
        if (!callbackRegistered || activeShakes.Count > 0)
            return;

#if UNITY_2019_1_OR_NEWER
#if UNITY_2019_3_OR_NEWER
        if (GraphicsSettings.currentRenderPipeline == null)
#else
        if (GraphicsSettings.renderPipelineAsset == null)
#endif
        {
            Camera.onPreRender -= OnPreRenderCameraStatic;
            Camera.onPostRender -= OnPostRenderCameraStatic;
        }
        else
        {
            RenderPipelineManager.beginCameraRendering -= OnPreRenderCameraUrp;
            RenderPipelineManager.endCameraRendering -= OnPostRenderCameraUrp;
        }
#else
        Camera.onPreRender -= OnPreRenderCameraStatic;
        Camera.onPostRender -= OnPostRenderCameraStatic;
#endif
        callbackRegistered = false;
    }
}
