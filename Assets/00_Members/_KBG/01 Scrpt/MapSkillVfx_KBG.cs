using System.Collections.Generic;
using _00_Members._JJB.Script;
using UnityEngine;

// Art is stored on a small pixel grid. One shared sprite per motif, no gameplay colliders.
public sealed class MapSkillVfx_KBG : MonoBehaviour
{
    private enum Art { Tree, Ice, Cloud, Pool, Flower, Potion, Flame, Bolt, Bubble, Star }
    private static readonly Dictionary<Art, Sprite> sprites = new();
    private SpriteRenderer body;
    private SpriteRenderer[] motes;
    private Art art;
    private Vector2 size;
    private float age, lifetime;
    private JJBWaveManager waves;
    private Transform recipient;
    private bool follow;
    private Vector3 offset;

    public static void Place(GameObject instance, Vector2Int cells)
    {
        Art kind;
        if (instance.GetComponent<ForestTree_HTY>()) kind = Art.Tree;
        else if (instance.GetComponent<SnowSkill1_HTY>()) kind = Art.Ice;
        else if (instance.GetComponent<SnowSkill2_HTY>()) kind = Art.Cloud;
        else if (instance.GetComponent<RuinsSkill1_HTY>()) kind = Art.Pool;
        else return;

        var center = instance.transform.position + new Vector3(cells.x - 1, cells.y - 1) * .5f;
        var fx = Create(kind, center, cells, instance.transform);
        fx.UntilWaveEnd();
        if (kind == Art.Cloud)
        {
            fx.body.transform.localScale = fx.Scale(cells.x, cells.y * .45f);
            fx.body.transform.localPosition = Vector3.up * cells.y * .32f;
        }
    }

    public static void Buff(Transform unit, bool potion)
    {
        var fx = Create(potion ? Art.Potion : Art.Flower, unit.position + Vector3.up, Vector2.one * .55f);
        fx.recipient = unit;
        fx.follow = true;
        fx.offset = Vector3.up;
        fx.UntilWaveEnd();
    }

    public static MapSkillVfx_KBG Ignite(SpriteRenderer tower, Transform source)
    {
        var pos = tower ? new Vector3(tower.bounds.center.x, tower.bounds.max.y, tower.transform.position.z)
                        : source.position;
        var fx = Create(Art.Flame, pos + Vector3.up * .32f, new Vector2(.65f, .8f));
        fx.transform.SetParent(source, true);
        fx.UntilWaveEnd();
        return fx;
    }

    public static void Launch(GameObject projectile) =>
        Create(Art.Bolt, projectile.transform.position, new Vector2(.94f, .48f), projectile.transform);

    public static void Hit(Vector3 position, bool poison = false)
    {
        Create(poison ? Art.Bubble : Art.Flame, position + Vector3.up * .18f,
            poison ? Vector2.one * .4f : new Vector2(.72f, .95f), duration: poison ? .35f : .46f);
    }

    private void UntilWaveEnd()
    {
        if (Utility_HTY.Instance) waves = Utility_HTY.Instance._jBaveManager;
        if (waves) waves.OnWaveCleared += Clear;
    }

    private void Clear(int stage, int wave) => Destroy(gameObject);
    private void OnDestroy()
    {
        if (waves) waves.OnWaveCleared -= Clear;
    }

    private static MapSkillVfx_KBG Create(Art kind, Vector3 pos, Vector2 extent, Transform parent = null, float duration = 0)
    {
        var fx = new GameObject("Map FX " + kind).AddComponent<MapSkillVfx_KBG>();
        fx.transform.position = pos;
        if (parent)
        {
            if (parent.TryGetComponent<SpriteRenderer>(out var old)) old.enabled = false;
            fx.transform.SetParent(parent, true);
        }
        fx.art = kind;
        fx.lifetime = duration;
        fx.size = extent;
        bool ground = kind is Art.Tree or Art.Pool or Art.Ice or Art.Cloud;
        fx.body = fx.Layer(kind, extent, ground ? "Harvester" : "Effects", 3);
        if (kind == Art.Ice) fx.body.color = new Color(1, 1, 1, .78f);
        int count = duration > 0 ? 0 : ground ? 9 : 4;
        fx.motes = new SpriteRenderer[count];
        for (int i = 0; i < fx.motes.Length; i++)
        {
            var spark = fx.Layer(kind == Art.Pool ? Art.Bubble : Art.Star, Vector2.one * .13f, "Effects", 4);
            fx.motes[i] = spark;
        }
        return fx;
    }

    private SpriteRenderer Layer(Art kind, Vector2 extent, string layer, int order)
    {
        var sr = new GameObject(kind.ToString()).AddComponent<SpriteRenderer>();
        sr.transform.SetParent(transform, false);
        sr.transform.localScale = new Vector3(extent.x, extent.y, 1);
        sr.sprite = GetSprite(kind);
        sr.sortingLayerName = layer;
        sr.sortingOrder = order;
        return sr;
    }

    // Sprite.Create normalizes width to one world unit. Correct non-square art.
    private Vector3 Scale(float width, float height) =>
        new(width, height / body.sprite.bounds.size.y, 1);

    private void LateUpdate()
    {
        age += Time.deltaTime;
        if (follow)
        {
            if (!recipient || !recipient.gameObject.activeInHierarchy) { Destroy(gameObject); return; }
            transform.position = recipient.position + offset;
        }
        float progress = lifetime > 0 ? age / lifetime : 0;
        if (progress >= 1) { Destroy(gameObject); return; }
        float bob = Mathf.Sin(age * 4);
        if (follow || art == Art.Flame)
            body.transform.localPosition = Vector3.up * (.065f * bob + progress * .45f);
        if (art != Art.Cloud && art != Art.Bolt)
        {
            float pop = 1 - .45f * Mathf.Pow(Mathf.Clamp01(1 - age * 5), 2);
            float flicker = art == Art.Flame ? .09f * Mathf.Sin(age * 24) : 0;
            body.transform.localScale = Scale(size.x * pop, size.y * (pop + flicker));
        }
        if (lifetime > 0) body.color = new Color(1, 1, 1, 1 - progress * progress);

        for (int i = 0; i < motes.Length; i++)
        {
            float t = Mathf.Repeat(age * (art == Art.Bolt ? 3 : .65f) + i * .382f, 1);
            float x = Mathf.Repeat(i * .618f + .5f, 1) - .5f;
            float y = t - .5f;
            Color color = Color.white;
            switch (art)
            {
                case Art.Cloud: y = .26f - t * .76f; x += .05f * Mathf.Sin(age * 4 + i); break;
                case Art.Ice: y = Mathf.Repeat(i * .27f, 1) - .5f; break;
                case Art.Tree: case Art.Flower: color = new Color(1, .9f, .42f); break;
                case Art.Pool: y *= .55f; x *= .78f; break;
                case Art.Potion: case Art.Bubble: color = new Color(.76f, 1, .36f); break;
                case Art.Bolt: y = x * .6f; x = -.15f - t * .78f; color = new Color(1, .58f, .14f); break;
                case Art.Flame: y += .35f; color = new Color(1, .75f, .22f); break;
            }
            var spark = motes[i];
            spark.transform.localPosition = new Vector3(x * size.x, y * size.y);
            color.a = Mathf.Sin(t * Mathf.PI) * (1 - progress);
            spark.color = color;
        }
    }

    private static Sprite GetSprite(Art kind)
    {
        if (sprites.TryGetValue(kind, out var cached) && cached) return cached;
        string[] rows = kind switch
        {
            Art.Tree => new[] {
                ".......y.......","......ywy......","....ddgygdd....","...dgllglggd...",
                "..dllyggglggd..",".dggggllggyggd.","dglgglyylgggggd","dggylggggglglgd",
                ".dgggddbddgggd.","..ddd.byb.ddd..",".....dbybd.....",".....dbybd.....",
                "....dbbybbd....","..dgbbyyybbgd..",".dgggddddggggd." },
            Art.Ice => new[] {
                ".wwwwwwcwwwwww.","wccwwccicccwwcw","wcwwccciccwwccw","wwccccciwwwcccw","ciiiiiiiiiiiiic",
                "wcccwwciccccwcw","wccwwccicccwwcw","wcwwccciccwwccw","wwccccciwwwcccw","ciiiiiiiiiiiiic",
                "wccwwccicccwwcw","wcwwccciccwwccw","wwcccccicwwcccw","wcccccciwcccciw",".ciiiiiiiiiiii." },
            Art.Cloud => new[] {
                ".....iiii......","....iwwwwi.....","..iiwwwwwwiii..",".iwwwccwwwwwwi.",
                "iwwwccccwwwccci","iccccccccccccii",".iiiiiiiiiiiii." },
            Art.Pool => new[] {
                "....ddddddddd....","..ddppvvvvvppdd..",".dpvllgggggllvpd.","dpvlggpppppgglvpd",
                "dvggppvvvppppggvd","dpgppvvpppvlppgpd","dpvggppppppgggvpd",".ddvvlllllllvvdd.","...ddddddddddd..." },
            Art.Flower => new[] {
                "....ddd....","...dwped...","...dpped...",".dddeeeddd.","dwpelylepwd",
                "dpeeywyeepd",".ddelyledd.","..dpeeped..","..dwpdpwd..","...dd.dd..." },
            Art.Potion => new[] {
                "...dbbd...","...dyyd...","...dwwd...","..dwcccd..",".dwvpppvd.",
                "dwvllggpvd","dvpggpppvd","dvpppppvvd",".dvvvvvvd.","..dddddd.." },
            Art.Flame => new[] {
                ".....r...","....ro...","...roo.r.","..royooro","r.royyyor","oroywwyor","ooywwwyor",".oywwyyo.","..rooor.." },
            Art.Bolt => new[] {
                ".......rrrr..","..rrrrooooor.","....ooyyywyor","rrooyyywwwwyr","...rooyyywyor",".rrrroooooor.",".......rrrr.." },
            Art.Bubble => new[] { ".ggg.", "gwlpg", "glppg", "gppvg", ".ggg." },
            _ => new[] { "..w..", "..w..", "wwwww", "..w..", "..w.." }
        };
        int width = rows[0].Length, height = rows.Length;
        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Map FX " + kind };
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
            tex.SetPixel(x, height - y - 1, Ink(rows[y][x]));
        tex.Apply(false, true);
        var sprite = Sprite.Create(tex, new Rect(0, 0, width, height), Vector2.one * .5f, width, 0, SpriteMeshType.FullRect);
        sprites[kind] = sprite;
        return sprite;
    }

    private static Color32 Ink(char c) => c switch
    {
        'd' => new(44, 33, 53, 255), 'b' => new(158, 88, 53, 255),
        'g' => new(49, 157, 99, 255), 'l' => new(190, 238, 86, 255),
        'y' => new(255, 215, 74, 255), 'w' => new(255, 254, 234, 255),
        'c' => new(146, 224, 252, 255), 'i' => new(61, 135, 190, 255),
        'v' => new(137, 77, 174, 255), 'p' => new(75, 42, 101, 255),
        'e' => new(255, 142, 189, 255), 'r' => new(198, 48, 33, 255),
        'o' => new(255, 115, 27, 255), _ => default
    };
}
