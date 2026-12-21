using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Final treasure NEVER calls CompleteLevel or loads a fourth scene.
[RequireComponent(typeof(BoxCollider2D))]
public sealed class Map3FinalChest : MonoBehaviour
{
    private bool opening;
    private float nextHint;
    private void Awake() { GetComponent<BoxCollider2D>().isTrigger = true; }
    private PlayerController player;
    private bool IsNearby()
    {
        if (player == null) player = FindAnyObjectByType<PlayerController>();
        if (player == null) return false;
        Vector2 delta = player.transform.position - transform.position;
        return Mathf.Abs(delta.x) <= 2.4f && Mathf.Abs(delta.y) <= 2.2f;
    }
    private void Update()
    {
        if (opening || Time.timeScale <= 0f || !IsNearby()) return;
        GameManager gm = GameManager.Instance;
        // V38: same rule as Map 1/2 — reaching the chest opens it once every
        // condition is met. E/F still works and re-shows what is missing.
        if (gm != null && gm.IsPlaying && gm.CanOpenMap3Treasure) { TryOpen(); return; }
        Keyboard keyboard = Keyboard.current;
        bool pressed = keyboard != null && !HUDController.InteractionKeyConsumedThisFrame &&
            (keyboard.eKey.wasPressedThisFrame || keyboard.fKey.wasPressedThisFrame);
        if (pressed || Time.unscaledTime >= nextHint) TryOpen();
    }
    private void TryOpen()
    {
        if (opening || !IsNearby() || GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
        GameManager gm=GameManager.Instance;
        if (gm==null || !gm.CanOpenMap3Treasure)
        {
            HUDController.Instance?.ShowToast(gm != null ? gm.GetMap3TreasureLockMessage() :
                "Chưa khởi tạo nhiệm vụ Tàu Ma.", 2f);
            nextHint = Time.unscaledTime + 2.8f;
            return;
        }
        opening=true;
        gm.BeginChestOpening();
        AudioManager.Instance?.PlayChest();
        SpriteRenderer art = GetComponentInChildren<SpriteRenderer>();
        Sprite opened = Resources.Load<Sprite>("MathRunnerMap3/GhostLegendChestOpen");
        if (art != null && opened != null)
        {
            art.sprite = opened;
            float scale = 1.57f / Mathf.Max(.01f, opened.bounds.size.y);
            art.transform.localScale = Vector3.one * scale;
            float deckTop = transform.position.y - .50f;
            art.transform.position += Vector3.up * (deckTop - .055f - art.bounds.min.y);
        }
        StartCoroutine(RewardAndVictory());
    }
    private IEnumerator RewardAndVictory()
    {
        // Real sprites are spawned above the final chest before the UI covers the world.
        string[] prizes = {"GhostGoldPile", "GhostGem", "GhostPirateCrown", "GhostKnowledgeOrb"};
        float[] heights = {1.7f, 2.0f, 2.6f, 3.15f};
        for (int i=0;i<prizes.Length;i++)
        {
            GameObject prize=new GameObject("LegendaryReward_"+prizes[i],typeof(SpriteRenderer));
            prize.transform.position=transform.position + new Vector3((i-1.5f)*.82f, heights[i], -.5f);
            SpriteRenderer sr=prize.GetComponent<SpriteRenderer>();
            sr.sprite=Resources.Load<Sprite>("MathRunnerMap3/"+prizes[i]);
            sr.sortingLayerName="Props";
            sr.sortingOrder=90+i;
            SpriteRenderer chestSprite=GetComponentInChildren<SpriteRenderer>();
            if (chestSprite != null) sr.sharedMaterial=chestSprite.sharedMaterial;
            if (sr.sprite!=null)
            {
                float scale=1.05f/Mathf.Max(.1f,sr.sprite.bounds.size.y);
                prize.transform.localScale=Vector3.one*scale;
                if (prizes[i]=="GhostKnowledgeOrb") prize.AddComponent<Map2VisualPulse>();
            }
        }
        yield return new WaitForSecondsRealtime(1.4f);
        GameManager.Instance?.CompleteMap3();
    }
}
