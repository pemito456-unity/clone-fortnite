using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Self-contained greybox prototype: FPS controls, four weapons, enemy waves and HUD.</summary>
public sealed class PrototypeGame : MonoBehaviour
{
    private CharacterController player;
    private Camera view;
    private float hp = 100, pitch, nextShot, waveDelay;
    private int ammo = 24, reserve = 96, wave, kills, weapon;
    private readonly List<ProtoZombie> active = new();
    private readonly Queue<ProtoZombie> pool = new();
    private bool dead, betweenWaves, reloading;
    private readonly string[] weaponNames = { "PISTOLA NEON", "VIPER", "TACTICAL PUMP", "BOUNCER" };

    private void Start()
    {
        player = GetComponent<CharacterController>();
        view = GetComponentInChildren<Camera>();
        if (player == null || view == null)
        {
            Debug.LogError("PrototypeGame precisa de um CharacterController e uma Camera filha.", this);
            enabled = false;
            return;
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        StartCoroutine(NextWave());
    }

    private void Update()
    {
        if (Keyboard.current == null || Mouse.current == null) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        if (dead) { if (Keyboard.current.rKey.wasPressedThisFrame) UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex); return; }
        MovePlayer();
        if (Keyboard.current.digit1Key.wasPressedThisFrame) weapon = 0;
        if (Keyboard.current.digit2Key.wasPressedThisFrame) weapon = 1;
        if (Keyboard.current.digit3Key.wasPressedThisFrame) weapon = 2;
        if (Keyboard.current.digit4Key.wasPressedThisFrame) weapon = 3;
        if (Keyboard.current.rKey.wasPressedThisFrame && !reloading) StartCoroutine(Reload());
        bool firing = weapon == 1 ? Mouse.current.leftButton.isPressed : Mouse.current.leftButton.wasPressedThisFrame;
        if (firing && Time.time >= nextShot) Fire();
        if (betweenWaves && active.Count == 0) { waveDelay -= Time.deltaTime; if (waveDelay <= 0) StartCoroutine(NextWave()); }
    }

    private void MovePlayer()
    {
        Vector2 look = Mouse.current.delta.ReadValue() * 0.08f;
        transform.Rotate(0, look.x, 0); pitch = Mathf.Clamp(pitch - look.y, -80, 80); view.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
        Vector2 input = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) input.y++;
        if (Keyboard.current.sKey.isPressed) input.y--;
        if (Keyboard.current.dKey.isPressed) input.x++;
        if (Keyboard.current.aKey.isPressed) input.x--;
        float speed = Keyboard.current.leftShiftKey.isPressed ? 9 : 6;
        Vector3 move = (transform.right * input.x + transform.forward * input.y).normalized * speed;
        move.y = -2;
        if (player.isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame) move.y = 7;
        player.Move(move * Time.deltaTime);
    }

    private void Fire()
    {
        if (reloading) return;
        if (weapon != 0 && ammo <= 0) { StartCoroutine(Reload()); return; }
        if (weapon != 0) ammo--;
        nextShot = Time.time + (weapon == 1 ? .11f : weapon == 2 ? .8f : weapon == 3 ? 1.1f : .25f);
        if (weapon == 3) { SpawnGrenade(); return; }
        int rays = weapon == 2 ? 9 : 1;
        for (int i = 0; i < rays; i++)
        {
            Vector3 dir = view.transform.forward;
            if (weapon == 1) dir = Quaternion.Euler(Random.Range(-1.7f,1.7f), Random.Range(-1.7f,1.7f), 0) * dir;
            if (weapon == 2) dir = Quaternion.Euler(Random.Range(-7f,7f), Random.Range(-7f,7f), 0) * dir;
            if (Physics.Raycast(view.transform.position, dir, out RaycastHit hit, weapon == 2 ? 18 : 100))
            {
                ProtoZombie z = hit.collider.GetComponentInParent<ProtoZombie>();
                if (z) z.Damage(weapon == 2 ? 2 : weapon == 1 ? 1 : 3, hit.point);
            }
        }
    }

    private void SpawnGrenade()
    {
        GameObject grenade = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        grenade.name = "Bouncer Grenade";
        grenade.transform.position = view.transform.position + view.transform.forward * .7f;
        grenade.transform.localScale = Vector3.one * .28f;
        grenade.GetComponent<Renderer>().material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color = new Color(1f, .55f, .12f) };
        Rigidbody body = grenade.AddComponent<Rigidbody>();
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.AddForce(view.transform.forward * 13f + Vector3.up * 3f, ForceMode.VelocityChange);
        grenade.AddComponent<PrototypeGrenade>();
    }

    private IEnumerator Reload()
    {
        if (reloading || weapon == 0 || ammo >= 24 || reserve <= 0) yield break;
        reloading = true;
        yield return new WaitForSeconds(1.15f);
        int load = Mathf.Min(24 - ammo, reserve); ammo += load; reserve -= load;
        reloading = false;
    }

    private IEnumerator NextWave()
    {
        betweenWaves = false; wave++;
        int count = 3 + wave * 2;
        for (int i = 0; i < count; i++)
        {
            Vector2 p = Random.insideUnitCircle.normalized * Random.Range(12, 18);
            ProtoZombie z = pool.Count > 0 ? pool.Dequeue() : MakeZombie();
            z.transform.position = new Vector3(p.x, 0, p.y);
            z.Activate(transform, wave);
            active.Add(z);
            yield return new WaitForSeconds(.35f);
        }
        betweenWaves = true; waveDelay = 2.5f;
    }

    private ProtoZombie MakeZombie()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule); go.name = "Zombie (pooled)";
        go.GetComponent<Renderer>().material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color = new Color(.25f,.72f,.34f) };
        return go.AddComponent<ProtoZombie>();
    }

    private void OnGUI()
    {
        GUI.color=Color.white;
        GUI.Box(new Rect(18,18,250,115),""); GUI.Label(new Rect(32,28,220,24),$"ONDA {wave}    ELIMINAÇÕES {kills}");
        GUI.Label(new Rect(32,56,220,24),$"VIDA  {Mathf.CeilToInt(hp)} / 100");
        GUI.Label(new Rect(32,82,220,24),$"{weaponNames[weapon]}   {(weapon==0 ? "∞" : $"{ammo} / {reserve}")}");
        GUI.Label(new Rect(18,140,500,24),"WASD mover  |  Shift correr  |  Espaço pular  |  Mouse mirar/disparar  |  1-4 armas  |  R recarregar");
        GUI.Label(new Rect(Screen.width/2-8,Screen.height/2-14,20,28),"+");
        if (betweenWaves && active.Count==0) GUI.Label(new Rect(Screen.width/2-90,80,220,30),$"ONDA {wave+1} EM BREVE");
        if (dead) GUI.Box(new Rect(Screen.width/2-150,Screen.height/2-45,300,90),"VOCÊ FOI DERROTADO\nPressione R para reiniciar");
    }

    internal void ZombieDied(ProtoZombie z) { if(active.Remove(z)) { kills++; pool.Enqueue(z); } }
    internal void Hurt(float value) { hp=Mathf.Max(0,hp-value); if(hp<=0){dead=true;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;} }
}

public sealed class PrototypeGrenade : MonoBehaviour
{
    private float fuse = 2.2f;
    private void Update() { fuse -= Time.deltaTime; if (fuse <= 0) Explode(); }
    private void OnCollisionEnter(Collision collision) { Explode(); }
    private void Explode()
    {
        const float radius = 5f;
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);
        var damaged = new HashSet<ProtoZombie>();
        foreach (Collider hit in hits)
        {
            ProtoZombie zombie = hit.GetComponentInParent<ProtoZombie>();
            if (zombie && damaged.Add(zombie)) zombie.Damage(12f, zombie.transform.position + Vector3.up);
        }
        GameObject burst = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        burst.name = "Explosion Feedback"; burst.transform.position = transform.position; burst.transform.localScale = Vector3.one * radius * 2;
        Destroy(burst.GetComponent<Collider>()); burst.GetComponent<Renderer>().material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color = new Color(1f,.3f,.05f,.35f) };
        Destroy(burst, .18f); Destroy(gameObject);
    }
}

public sealed class ProtoZombie : MonoBehaviour
{
    private enum Kind { Walker, Runner, Brute, Boomer }
    private Transform target; private float hp, speed, attackCooldown; private PrototypeGame game; private bool dead; private Kind kind;
    private Renderer body;
    private void Awake() { body=GetComponent<Renderer>(); game=FindFirstObjectByType<PrototypeGame>(); }
    public void Activate(Transform player,int round)
    {
        target=player; kind=(Kind)Random.Range(0,4); hp=4+round; speed=2.2f+round*.07f; transform.localScale=Vector3.one;
        Color tint=new Color(.25f,.72f,.34f);
        if(kind==Kind.Runner){hp*=.5f;speed*=2f;tint=new Color(1f,.78f,.2f);}
        else if(kind==Kind.Brute){hp*=3f;speed*=.55f;transform.localScale=Vector3.one*1.5f;tint=new Color(.55f,.3f,.8f);}
        else if(kind==Kind.Boomer){speed*=1.35f;tint=new Color(1f,.38f,.12f);}
        if(body)body.material.color=tint;
        dead=false;attackCooldown=0;game=FindFirstObjectByType<PrototypeGame>();gameObject.SetActive(true);
    }
    private void Update()
    {
        if(dead||!target)return;
        Vector3 delta=target.position-transform.position; delta.y=0;
        float distance=delta.magnitude;
        if(kind==Kind.Boomer && distance<3f)
        {
            if(attackCooldown<=0) attackCooldown=Time.time+1f;
            if(Time.time>=attackCooldown){if(distance<4f)game.Hurt(30);dead=true;game.ZombieDied(this);gameObject.SetActive(false);}
            return;
        }
        if(distance>1.25f) { transform.position+=delta.normalized*speed*Time.deltaTime; transform.rotation=Quaternion.LookRotation(delta); }
        else if(Time.time>=attackCooldown) { attackCooldown=Time.time+1.1f; game.Hurt(kind==Kind.Brute?16:8); }
    }
    public void Damage(float amount,Vector3 point) { if(dead)return; hp-=amount; GameObject popup=new GameObject("Damage Popup"); popup.transform.position=point+Vector3.up*.4f; var t=popup.AddComponent<DamagePopup>(); t.Set(amount); if(hp<=0){dead=true;game.ZombieDied(this); gameObject.SetActive(false);} }
}

public sealed class DamagePopup : MonoBehaviour
{
    private float life=0.7f; private float value;
    public void Set(float amount)=>value=amount;
    private void Update(){ life-=Time.deltaTime; transform.position+=Vector3.up*Time.deltaTime*1.5f; transform.rotation=Camera.main?Camera.main.transform.rotation:transform.rotation; if(life<=0)Destroy(gameObject); }
    private void OnGUI(){ Vector3 p=Camera.main?Camera.main.WorldToScreenPoint(transform.position):Vector3.zero; if(p.z>0){GUI.color=new Color(1,.8f,.12f);GUI.Label(new Rect(p.x,Screen.height-p.y,60,24),value.ToString("0"));} }
}
