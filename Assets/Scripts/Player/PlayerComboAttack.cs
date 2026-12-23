using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ComboStep
{
    public string StateName;
    public float MaxStepTime = 0.8f;
    public float ComboTimingStart = 0.3f;
    public float ComboTimingEnd = 0.7f;
}

public class PlayerComboAttack : MonoBehaviour
{
    [SerializeField] private ComboStep[] steps;

    [SerializeField] private float inputBufferTime = 0.2f;
    Animator anim;

    int currentCombo = -1;
    float comboStartTime;
    bool queuedNextCombo;
    float lastInputTime;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.T))
        {
            lastInputTime = Time.time;
            StartComboAttack();
        }

        if (currentCombo >= 0)
            UpdateCombo();
    }

    void StartComboAttack()
    {
        if (currentCombo < 0)
        {
            StartCombo(0);
            return;
        }

        var step = steps[currentCombo];
        float elapsed = Time.time - comboStartTime;

        bool isInTiming = elapsed >= step.ComboTimingStart && elapsed <= step.ComboTimingEnd;
        bool withInBuffer = Time.time - lastInputTime <= inputBufferTime;

        if(isInTiming && withInBuffer)
            queuedNextCombo = true;
    }

    void StartCombo(int index)
    {
        currentCombo = Mathf.Clamp(index, 0, steps.Length - 1);
        comboStartTime = Time.time;
        queuedNextCombo = false;

        anim.CrossFade(steps[currentCombo].StateName, 0.05f);
    }

    void UpdateCombo()
    {
        var step = steps[currentCombo];
        float elapsed = Time.time - comboStartTime;

        if (queuedNextCombo && elapsed >= step.ComboTimingStart)
        {
            int next = currentCombo + 1;
            if (next < steps.Length)
                StartCombo(next);
            else
                ResetCombo();
            return;
        }

        if(elapsed >= step.MaxStepTime)
            ResetCombo();
    }

    void ResetCombo()
    {
        currentCombo = -1;
        queuedNextCombo = false;
    }
}
