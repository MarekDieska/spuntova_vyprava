using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Splits the hazards of an arena into stages. The next stage is activated after all hazards of the current one have hit the boss.
public class BossHazardGroup : MonoBehaviour
{
    // One stage of the fight and the hazards that belong to it.
    [Serializable]
    public class HazardStage
    {
        public bool includePreviousStage = true;
        public BossHazard[] hazards;
    }

    [Header("References")]
    [SerializeField] private BossBase boss;
    [SerializeField] private HazardStage[] stages;

    [Header("Stage Transition")]
    [SerializeField] private float stageTransitionDelay = 1.25f;

    private readonly HashSet<BossHazard> uniqueHazards = new HashSet<BossHazard>();
    private int currentStageIndex = 0;
    private int spentInCurrentStage = 0;
    private int activeHazardsInCurrentStage = 0;
    private bool isTransitioning = false;

    private void Awake()
    {
        for (int s = 0; s < stages.Length; s++)
        {
            BossHazard[] stageHazards = stages[s].hazards;
            for (int h = 0; h < stageHazards.Length; h++)
            {
                BossHazard hazard = stageHazards[h];
                // The same hazard can be in more stages, the set makes sure to subscribe to it only once
                if (hazard != null && uniqueHazards.Add(hazard))
                {
                    hazard.OnBossHit += HandleHazardUsed;
                }
            }
        }
    }

    private void Start()
    {
        ActivateStage(0);
    }

    private void OnDestroy()
    {
        foreach (BossHazard hazard in uniqueHazards)
        {
            if (hazard != null)
            {
                hazard.OnBossHit -= HandleHazardUsed;
            }
        }
    }

    private void HandleHazardUsed()
    {
        if (isTransitioning || (boss != null && boss.IsDead)) return;

        spentInCurrentStage++;

        if (spentInCurrentStage >= activeHazardsInCurrentStage)
        {
            int nextStage = currentStageIndex + 1;
            if (nextStage < stages.Length)
            {
                StartCoroutine(TransitionToStageRoutine(nextStage));
            }
        }
    }

    private IEnumerator TransitionToStageRoutine(int nextStageIndex)
    {
        isTransitioning = true;

        yield return new WaitForSeconds(stageTransitionDelay);

        if (boss != null && boss.IsDead)
        {
            isTransitioning = false;
            yield break;
        }

        ActivateStage(nextStageIndex);
        isTransitioning = false;
    }

    private void ActivateStage(int stageIndex)
    {
        currentStageIndex = stageIndex;
        spentInCurrentStage = 0;
        activeHazardsInCurrentStage = 0;

        // The Weaver stays agitated from the third stage until the end of the fight
        if (boss is WeaverBoss weaver)
        {
            weaver.SetPermanentAgitation(stageIndex >= 2);
        }

        // Go back through the stages as long as they include the previous one
        int startStage = stageIndex;
        while (startStage > 0 && stages[startStage].includePreviousStage)
        {
            startStage--;
        }

        HashSet<BossHazard> processedHazards = new HashSet<BossHazard>();

        for (int s = startStage; s <= stageIndex && s < stages.Length; s++)
        {
            BossHazard[] stageHazards = stages[s].hazards;
            for (int h = 0; h < stageHazards.Length; h++)
            {
                BossHazard hazard = stageHazards[h];
                if (hazard == null || !processedHazards.Add(hazard)) continue;

                hazard.gameObject.SetActive(true);
                hazard.Reform();
                activeHazardsInCurrentStage++;
            }
        }

        // Disable any hazard from earlier or later stages that isn't in the active set
        for (int s = 0; s < stages.Length; s++)
        {
            BossHazard[] stageHazards = stages[s].hazards;
            for (int h = 0; h < stageHazards.Length; h++)
            {
                BossHazard hazard = stageHazards[h];
                if (hazard != null && !processedHazards.Contains(hazard))
                {
                    hazard.gameObject.SetActive(false);
                }
            }
        }
    }

    public void ResetGroup()
    {
        StopAllCoroutines();
        isTransitioning = false;
        ActivateStage(0);
    }
}