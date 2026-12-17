using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows the player's health as hearts and animates the lost ones.
public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth targetHealth;
    [SerializeField] private GameObject heartPrefab;
    [SerializeField] private Transform heartContainer;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    [Header("Compact heart display")]
    [SerializeField] private int compactThreshold = 10;  // above this, max HP will show the number of remaining hearts instead of drawing individual heart icons
    [SerializeField] private GameObject compactGroup;
    [SerializeField] private TMP_Text compactCountText;
    [SerializeField] private Image compactHeart;

    private List<Image> spawnedHearts = new();

    private const float PunchScale = 0.4f;
    private const float ShakeAngle = 15f;
    private const float ShakeSpeed = 50f;
    private const float LoseAnimDuration = 0.35f;

    private void OnEnable() => targetHealth.OnHealthChangedAction += UpdateHearts;
    private void OnDisable()
    {
        targetHealth.OnHealthChangedAction -= UpdateHearts;
        for (int i = 0; i < spawnedHearts.Count; i++)
        {
            ResetHeart(spawnedHearts[i]);
        }
        ResetHeart(compactHeart);
    }

    private void UpdateHearts(int currentHp, int maxHp, int delta)
    {
        bool compact = compactGroup != null && maxHp > compactThreshold;
        if (compactGroup != null) compactGroup.SetActive(compact);
        heartContainer.gameObject.SetActive(!compact);

        if (compact)
        {
            ClearHearts();
            compactCountText.text = $"{currentHp}x";
            if (delta > 0)
            {
                StartCoroutine(LoseHeartRoutine(compactHeart));
            }
            return;
        }

        // Add hearts if maxHp increased
        while (spawnedHearts.Count < maxHp)
        {
            GameObject newHeart = Instantiate(heartPrefab, heartContainer);
            spawnedHearts.Add(newHeart.GetComponent<Image>());
        }

        // Remove hearts if maxHp decreased
        while (spawnedHearts.Count > maxHp)
        {
            int lastIndex = spawnedHearts.Count - 1;
            Destroy(spawnedHearts[lastIndex].gameObject);
            spawnedHearts.RemoveAt(lastIndex);
        }
        for (int i = 0; i < spawnedHearts.Count; i++)
        {
            spawnedHearts[i].sprite = i < currentHp ? fullHeart : emptyHeart;
        }
        // Positive delta means damage, so these are the hearts that were just lost
        for (int i = currentHp; i < currentHp + delta && i < spawnedHearts.Count; i++)
        {
            StartCoroutine(LoseHeartRoutine(spawnedHearts[i]));
        }
    }

    private void ClearHearts()
    {
        foreach (Image heart in spawnedHearts)
        {
            Destroy(heart.gameObject);
        }
        spawnedHearts.Clear();
    }

    private IEnumerator LoseHeartRoutine(Image heart)
    {
        for (float time = 0f; time < LoseAnimDuration; time += Time.unscaledDeltaTime)
        {
            if (heart == null)
            {
                yield break;
            }

            float wave = Mathf.Sin(time / LoseAnimDuration * Mathf.PI);
            heart.transform.localScale = Vector3.one * (1f + PunchScale * wave);
            heart.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(time * ShakeSpeed) * ShakeAngle * wave);
            yield return null;
        }

        ResetHeart(heart);
    }

    private void ResetHeart(Image heart)
    {
        if (heart == null)
        {
            return;
        }

        heart.transform.localScale = Vector3.one;
        heart.transform.localRotation = Quaternion.identity;
    }
}
