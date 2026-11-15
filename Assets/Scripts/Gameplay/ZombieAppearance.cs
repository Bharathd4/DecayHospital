using UnityEngine;
using Unity.Netcode;

// Cosmetic models share the existing authoritative health, damage and navigation.
public class ZombieAppearance : MonoBehaviour
{
    GameObject visual;
    Animation animationPlayer;
    ZombieAI ai;
    ZombieHealth solo;
    CoOpZombieHealth coop;
    NetworkObject net;
    string model;
    Vector3 previous;
    float lastHealth = -1, reactionUntil, nextTargetScan;
    bool dead;
    int appearance;
    int tintedVariant = -99;
    PlayerHealth[] players = System.Array.Empty<PlayerHealth>();
    Renderer[] originalRenderers;
    bool[] originalEnabled;

    void Awake()
    {
        appearance = Random.Range(0,3);
        ai = GetComponent<ZombieAI>();
        solo = GetComponent<ZombieHealth>();
        coop = GetComponent<CoOpZombieHealth>();
        net = GetComponent<NetworkObject>();
        originalRenderers = GetComponentsInChildren<Renderer>();
        originalEnabled = new bool[originalRenderers.Length];
        for (int i = 0; i < originalRenderers.Length; i++) originalEnabled[i] = originalRenderers[i].enabled;
        previous = transform.position;
    }

    void LateUpdate()
    {
        if (dead) return;
        if (coop != null && (net == null || !net.IsSpawned)) return;
        float hp = coop != null ? coop.CurrentHealth : solo != null ? solo.CurrentHealth : 100;
        float max = coop != null ? coop.MaxHealth : solo != null ? solo.MaxHealth : 100;
        int skin = coop != null ? coop.Appearance : appearance;
        string wanted = max >= SurvivalBalance.BossHealth ? "Poison" : skin == 1 ? "Hazmat" : skin == 2 ? "Skeleton" : "Melty";
        if (wanted != model) { Setup(wanted); tintedVariant = -99; }
        int kind = coop != null ? coop.VisualVariant : ai != null ? ai.VisualVariant : 0;
        if (visual != null && model != "Poison" && kind != tintedVariant)
        {
            Color tint = kind == 1 ? new Color(1f,.94f,.88f) : kind == 2 ? new Color(.88f,.92f,.90f) : Color.white;
            var block = new MaterialPropertyBlock();
            foreach (var renderer in visual.GetComponentsInChildren<Renderer>())
            {
                renderer.GetPropertyBlock(block);
                block.SetColor("_BaseColor", tint);
                block.SetColor("_Color", tint);
                renderer.SetPropertyBlock(block);
            }
            tintedVariant = kind;
        }
        if (animationPlayer == null) return;
        if (lastHealth >= 0 && hp < lastHealth)
        {
            reactionUntil = Time.time + .35f;
            Play("damage", "FlinchC", true);
        }
        lastHealth = hp;
        float speed = Vector3.Distance(transform.position, previous) / Mathf.Max(Time.deltaTime, .001f);
        previous = transform.position;
        if (Time.time < reactionUntil) return;
        if (Time.time >= nextTargetScan)
        {
            players = FindObjectsByType<PlayerHealth>();
            nextTargetScan = Time.time + .5f;
        }
        float nearest = float.MaxValue;
        foreach (var player in players)
            if (player != null && !player.IsDead && player.gameObject.activeInHierarchy)
                nearest = Mathf.Min(nearest, Vector3.Distance(player.transform.position, transform.position));
        if (ai != null && nearest <= ai.attackRange + .15f) Play("attack01", "melee_01");
        else if (speed > .1f) Play(speed > 2 ? "run" : "walk01", speed > 2 ? "Run" : "Walk");
        else Play("idle01", "Idle01");
    }

    void Setup(string wanted)
    {
        if (wanted == "Original")
        {
            if (visual != null) { visual.SetActive(false); Destroy(visual); }
            visual = null; animationPlayer = null;
            for (int i = 0; i < originalRenderers.Length; i++)
                if (originalRenderers[i] != null) originalRenderers[i].enabled = originalEnabled[i];
            foreach (var a in GetComponentsInChildren<Animator>()) a.enabled = true;
            var original = GetComponentInChildren<Animator>();
            if (original != null)
            {
                var grounding = original.GetComponent<ZombieGrounding>();
                if (grounding == null) grounding = original.gameObject.AddComponent<ZombieGrounding>();
                grounding.Configure(transform);
                grounding.enabled = true;
            }
            model = wanted;
            return;
        }
        var prefab = Resources.Load<GameObject>("Enemies/" + wanted);
        if (prefab == null) return;
        if (visual != null) { visual.SetActive(false); Destroy(visual); }
        foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        foreach (var a in GetComponentsInChildren<Animator>()) a.enabled = false;
        foreach (var g in GetComponentsInChildren<ZombieGrounding>()) g.enabled = false;
        visual = Instantiate(prefab, transform);
        var agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        float footOffset = agent != null ? agent.baseOffset : 0f;
        visual.transform.localPosition = Vector3.down * footOffset;
        animationPlayer = visual.GetComponentInChildren<Animation>();
        if (wanted == "Hazmat" || wanted == "Skeleton")
        {
            foreach (string clipName in new[]{"idle01","walk01","attack01","damage"})
            {
                var clip = Resources.Load<AnimationClip>("Enemies/"+wanted+"_"+clipName);
                if(clip != null)animationPlayer.AddClip(clip,clipName);
            }
            var walking=Resources.Load<AnimationClip>("Enemies/"+wanted+"_walk01");
            if(walking!=null){animationPlayer.AddClip(walking,"run");animationPlayer["run"].speed=1.5f;}
        }
        visual.AddComponent<ZombieGrounding>().Configure(transform);
        model = wanted;
        previous = transform.position;
        // Keep the larger boss hittable across its visible torso and head.
        var capsule = GetComponent<CapsuleCollider>();
        if (capsule != null && wanted == "Poison")
        {
            capsule.height = 2.7f; capsule.radius = .55f;
            capsule.center = new Vector3(0, 1.35f - footOffset, 0);
        }
    }

    void Play(string regular, string boss, bool restart = false)
    {
        string clip = model == "Poison" ? boss : regular;
        if (animationPlayer[clip] != null && (restart || !animationPlayer.IsPlaying(clip)))
            animationPlayer.CrossFade(clip, .15f);
    }

    public void ShowDeath()
    {
        if (dead) return;
        dead = true;
        if (visual == null || animationPlayer == null) return;
        foreach (var g in visual.GetComponentsInChildren<ZombieGrounding>()) g.enabled = false;
        visual.transform.SetParent(null, true);
        string clip = model == "Poison" ? "ragdoll" : "death";
        if (animationPlayer[clip] != null) animationPlayer.Play(clip);
        Destroy(visual, animationPlayer[clip] != null ? 3f : 0f);
        visual = null; animationPlayer = null;
    }
}
