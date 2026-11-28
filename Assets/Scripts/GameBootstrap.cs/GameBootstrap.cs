using System.Collections.Generic;
using UnityEngine;

public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Start() { new GameObject("Action RPG Prototype").AddComponent<GameRunner>(); }
}

public class GameRunner : MonoBehaviour
{
    GameObject player;
    readonly List<GameObject> enemies = new List<GameObject>();
    readonly Dictionary<GameObject,float> health = new Dictionary<GameObject,float>();
    float playerHealth=100f;
    float nextAttack;
    float nextEnemyAttack;

    void Awake()
    {
        Camera cam=new GameObject("Main Camera").AddComponent<Camera>();
        cam.orthographic=true; cam.orthographicSize=7f; cam.gameObject.tag="MainCamera";
        cam.gameObject.transform.position=new Vector3(0,0,-10); cam.backgroundColor=new Color(.08f,.09f,.12f);
        Texture2D texture=new Texture2D(32,32);
        Color32[] pixels=new Color32[1024]; for(int i=0;i<pixels.Length;i++) pixels[i]=new Color32(255,255,255,255);
        texture.SetPixels32(pixels); texture.Apply(); texture.filterMode=FilterMode.Point;
        Sprite sprite=Sprite.Create(texture,new Rect(0,0,32,32),new Vector2(.5f,.5f),32f);

        player=Create("Player",new Vector3(-3,0),new Vector3(.8f,.8f,1),new Color(.2f,.7f,1),sprite); player.tag="Player";
        SpawnEnemy(new Vector3(3,1),sprite); SpawnEnemy(new Vector3(5,-2),sprite); SpawnEnemy(new Vector3(1,3),sprite);
    }

    GameObject Create(string name,Vector3 pos,Vector3 scale,Color color,Sprite sprite)
    {
        GameObject go=new GameObject(name); go.transform.position=pos; go.transform.localScale=scale;
        SpriteRenderer renderer=go.AddComponent<SpriteRenderer>(); renderer.sprite=sprite; renderer.color=color; renderer.sortingOrder=10;
        go.AddComponent<BoxCollider2D>(); Rigidbody2D body=go.AddComponent<Rigidbody2D>(); body.gravityScale=0f; body.freezeRotation=true;
        return go;
    }

    void SpawnEnemy(Vector3 pos,Sprite sprite)
    { GameObject enemy=Create("Enemy",pos,new Vector3(.7f,.7f,1),new Color(.9f,.25f,.25f),sprite); enemies.Add(enemy); health[enemy]=40f; }

    void Update()
    {
        if(player==null) return;
        Vector2 move=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical")).normalized;
        player.transform.position+=(Vector3)(move*4f*Time.deltaTime);
        if((Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0))&&Time.time>=nextAttack) { nextAttack=Time.time+.35f; Attack(); }
        foreach(GameObject enemy in enemies)
        {
            if(enemy==null) continue;
            Vector3 offset=player.transform.position-enemy.transform.position;
            if(offset.magnitude<8f) enemy.transform.position+=offset.normalized*1.7f*Time.deltaTime;
            if(offset.magnitude<.9f&&Time.time>=nextEnemyAttack) { nextEnemyAttack=Time.time+1f; playerHealth-=10f; }
        }
    }

    void Attack()
    {
        for(int i=enemies.Count-1;i>=0;i--)
        { GameObject enemy=enemies[i]; if(enemy==null)continue;
            if(Vector2.Distance(player.transform.position,enemy.transform.position)<1.35f)
            { health[enemy]-=20f; if(health[enemy]<=0f){Destroy(enemy); enemies.RemoveAt(i);} }
        }
    }

    void OnGUI()
    {
        GUI.Box(new Rect(10,10,280,72),"Action RPG Prototype");
        GUI.Label(new Rect(24,38,240,20),"Player health: "+Mathf.Max(0,playerHealth));
        GUI.Label(new Rect(24,58,260,20),"WASD/Arrows move; Space/click attacks");
        if(playerHealth<=0) GUI.Label(new Rect(Screen.width/2-80,60,160,30),"YOU WERE DEFEATED");
        if(enemies.Count==0) GUI.Label(new Rect(Screen.width/2-70,60,140,30),"AREA CLEARED!");
    }
}
