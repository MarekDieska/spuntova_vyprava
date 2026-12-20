using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] PlayerHealth targetHealth;
    [SerializeField] GameObject heartPrefab;
    [SerializeField] Transform heartContainer;
    [SerializeField] Sprite fullHeart;
    [SerializeField] Sprite emptyHeart;

    [Header("Compact heart display")]
    [SerializeField] int compactThreshold = 10;
    [SerializeField] GameObject compactGroup;
    [SerializeField] TMP_Text compactCountText;
    [SerializeField] Image compactHeart;

    List<Image> spawnedHearts = new List<Image>();

    const float PunchScale = 0.4f;
    const float ShakeAngle = 15f;
    const float ShakeSpeed = 50f;
    const float LoseAnimDuration = 0.35f;

    void OnEnable()
    {
        targetHealth.OnHealthChangedAction += UpdateHearts;
    }

    void OnDisable()
    {
        targetHealth.OnHealthChangedAction -= UpdateHearts;
        for (int i = 0; i < spawnedHearts.Count; i++)
        {
            ResetHeart(spawnedHearts[i]);
        }
        ResetHeart(compactHeart);
    }

    void UpdateHearts(int currentHp, int maxHp, int delta)
    {
        bool compact = compactGroup != null && maxHp > compactThreshold;
        if (compactGroup != null) compactGroup.SetActive(compact);
        heartContainer.gameObject.SetActive(!compact);

        if (compact)
        {
            ClearHearts();
            compactCountText.text = currentHp.ToString();
            if (delta > 0)
            {
                StartCoroutine(LoseHeartRoutine(compactHeart));
            }
            return;
        }

        while (spawnedHearts.Count < maxHp)
        {
            GameObject newHeart = Instantiate(heartPrefab, heartContainer);
            spawnedHearts.Add(newHeart.GetComponent<Image>());
        }

        while (spawnedHearts.Count > maxHp)
        {
            int lastIndex = spawnedHearts.Count - 1;
            Destroy(spawnedHearts[lastIndex].gameObject);
            spawnedHearts.RemoveAt(lastIndex);
        }
        for (int i = 0; i < spawnedHearts.Count; i++)
        {
            if (i < currentHp)
            {
                spawnedHearts[i].sprite = fullHeart;
            }
            else
            {
                spawnedHearts[i].sprite = emptyHeart;
            }
        }
        for (int i = currentHp; i < currentHp + delta && i < spawnedHearts.Count; i++)
        {
            StartCoroutine(LoseHeartRoutine(spawnedHearts[i]));
        }
    }

    void ClearHearts()
    {
        for (int i = 0; i < spawnedHearts.Count; i++)
        {
            Destroy(spawnedHearts[i].gameObject);
        }
        spawnedHearts.Clear();
    }

    IEnumerator LoseHeartRoutine(Image heart)
    {
        float time = 0f;

        while (time < LoseAnimDuration && heart != null)
        {
            float wave = Mathf.Sin(time / LoseAnimDuration * Mathf.PI);
            float scale = 1f + PunchScale * wave;
            float angle = Mathf.Sin(time * ShakeSpeed) * ShakeAngle * wave;

            heart.transform.localScale = new Vector3(scale, scale, scale);
            heart.transform.localRotation = Quaternion.Euler(0f, 0f, angle);

            time = time + Time.unscaledDeltaTime;
            yield return null;
        }

        ResetHeart(heart);
    }

    void ResetHeart(Image heart)
    {
        if (heart == null)
        {
            return;
        }

        heart.transform.localScale = Vector3.one;
        heart.transform.localRotation = Quaternion.identity;
    }
}
