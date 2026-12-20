// Poznámka: pri tvorbe tohto skriptu bola vo väčšej miere využitá AI.
// Skript bol neskôr viackrát upravovaný a prispôsobovaný potrebám hry.

using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(50)]
public class ParallaxManager : MonoBehaviour
{
    [System.Serializable]
    public class ParallaxLayer
    {
        public string name = "Layer";
        public Sprite sprite;
        [Range(0f, 1f)] public float follow = 0.5f;
        [Range(0f, 1f)] public float followY = 0f;
        public float y = 0f;
        public float z = 0f;
        public float scale = 1f;
        public bool mirror = false;
        public string sortingLayer = "Default";
        public int sortingOrder = -10;
        public bool followDeathZone = false;
        public float deathZoneOffset = 0f;

        [HideInInspector] public List<SpriteRenderer> renderers = new List<SpriteRenderer>();
        [HideInInspector] public float tileWidth;
        [System.NonSerialized] public float currentY;
        [System.NonSerialized] public float startY;
    }

    [SerializeField] Camera gameCamera;
    [SerializeField] Material mat;
    [SerializeField] ParallaxLayer[] layers;
    float startCameraX;
    float startCameraY;
    CameraController2D cameraController;
    BoxCollider2D currentBounds;
    bool hasDeathZone;
    float deathZoneY;

    void Start()
    {
        if (gameCamera == null)
        {
            gameCamera = Camera.main;
        }

        cameraController = gameCamera.GetComponent<CameraController2D>();
        startCameraX = gameCamera.transform.position.x;
        startCameraY = gameCamera.transform.position.y;

        for (int l = 0; l < layers.Length; l++)
        {
            ParallaxLayer layer = layers[l];

            if (layer.sprite == null || layer.scale <= 0f)
            {
                continue;
            }

            layer.tileWidth = layer.sprite.bounds.size.x * layer.scale;
            if (layer.tileWidth <= 0f)
            {
                continue;
            }

            layer.currentY = layer.y;

            float screenWidth = gameCamera.orthographicSize * 2f * gameCamera.aspect;
            int count = Mathf.CeilToInt(screenWidth / layer.tileWidth) + 3;

            GameObject parent = new GameObject(layer.name);
            parent.transform.SetParent(transform, false);
            parent.transform.localPosition = new Vector3(0f, 0f, layer.z);

            for (int i = 0; i < count; i++)
            {
                GameObject tile = new GameObject("Tile " + i);
                tile.transform.SetParent(parent.transform, false);
                tile.transform.localScale = new Vector3(layer.scale, layer.scale, 1f);

                SpriteRenderer renderer = tile.AddComponent<SpriteRenderer>();
                renderer.sprite = layer.sprite;
                renderer.sharedMaterial = mat;
                renderer.sortingLayerName = layer.sortingLayer;
                renderer.sortingOrder = layer.sortingOrder;
                layer.renderers.Add(renderer);
            }
        }

        UpdateLayers();
    }

    void LateUpdate()
    {
        if (cameraController != null && cameraController.LevelBounds != currentBounds)
        {
            currentBounds = cameraController.LevelBounds;
            FindDeathZoneY(currentBounds);

            for (int l = 0; l < layers.Length; l++)
            {
                layers[l].startY = layers[l].currentY;
            }
        }

        UpdateLayers();
    }

    void FindDeathZoneY(BoxCollider2D bounds)
    {
        hasDeathZone = false;
        deathZoneY = float.MinValue;

        if (bounds == null || bounds.transform.parent == null)
        {
            return;
        }

        DeathZone[] zones = bounds.transform.parent.GetComponentsInChildren<DeathZone>();

        for (int i = 0; i < zones.Length; i++)
        {
            Collider2D zoneCollider = zones[i].GetComponent<Collider2D>();

            if (zones[i].alignForegroundThorns && zoneCollider != null)
            {
                float zoneTop = zoneCollider.bounds.max.y;

                if (zoneTop > deathZoneY)
                {
                    deathZoneY = zoneTop;
                    hasDeathZone = true;
                }
            }
        }
    }

    void UpdateLayers()
    {
        float cameraX = gameCamera.transform.position.x;
        float cameraY = gameCamera.transform.position.y;
        float halfWidth = gameCamera.orthographicSize * gameCamera.aspect;

        for (int l = 0; l < layers.Length; l++)
        {
            ParallaxLayer layer = layers[l];

            if (layer.renderers.Count == 0)
            {
                continue;
            }

            float parallaxX = (cameraX - startCameraX) * layer.follow;
            float parallaxY = (cameraY - startCameraY) * layer.followY;
            float anchorX = startCameraX + parallaxX;
            if (layer.mirror)
            {
                anchorX -= layer.tileWidth * 0.5f;
            }
            float relativeLeft = cameraX - halfWidth - anchorX;
            int firstTile = Mathf.FloorToInt(relativeLeft / layer.tileWidth) - 1;
            float y = layer.y + parallaxY;

            if (layer.followDeathZone)
            {
                float targetY = layer.y;
                if (hasDeathZone == true)
                {
                    targetY = deathZoneY;
                }
                targetY = targetY + layer.deathZoneOffset;

                float progress = 1f;
                if (cameraController != null)
                {
                    progress = cameraController.SectionChangeProgress;
                }

                layer.currentY = Mathf.Lerp(layer.startY, targetY, progress);
                if (progress >= 1f)
                {
                    layer.startY = targetY;
                }
                y = layer.currentY;
            }

            for (int i = 0; i < layer.renderers.Count; i++)
            {
                int tile = firstTile + i;
                bool flip = layer.mirror && tile % 2 != 0;
                float pivotOffset = layer.sprite.pivot.x / layer.sprite.rect.width;
                if (flip)
                {
                    pivotOffset = 1f - pivotOffset;
                }
                float x = anchorX + (tile + pivotOffset) * layer.tileWidth;
                layer.renderers[i].flipX = flip;
                layer.renderers[i].transform.position = new Vector3(x, y, layer.z);
            }
        }
    }
}
