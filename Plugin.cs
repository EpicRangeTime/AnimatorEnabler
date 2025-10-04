using System.Collections;
using BepInEx;
using UnityEngine;

namespace AnimatorEnabler;

[BepInPlugin("com.epicrangetime.animatorenabler", "EpicRangeTime-Animator Enabler", "1.0.0")]

public class AnimatorWatcherPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        Logger.LogInfo("Animator Enabler loaded!");

        // Add our watcher component to persist in the game
        GameObject enablerObj = new GameObject("AnimatorEnablerHost");
        DontDestroyOnLoad(enablerObj);
        enablerObj.AddComponent<AnimatorEnabler>();
    }
}
public class AnimatorEnabler : MonoBehaviour
{
    public Animator? targetAnimator; // Assign your animator here
    public float checkInterval = 0.5f; // seconds

    private void Start()
    {
        if (targetAnimator != null)
        {
            StartCoroutine(CheckAnimatorRoutine());
        }
    }

    private IEnumerator CheckAnimatorRoutine()
    {
        while (true)
        {
            if (targetAnimator == null) continue;
            if (!targetAnimator.enabled)
            {
                targetAnimator.enabled = true;
                Debug.Log("Animator was off — turned back on!");
            }
            yield return new WaitForSeconds(checkInterval);
        }
    }
}