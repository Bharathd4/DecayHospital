using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
public sealed class AndroidControls : MonoBehaviour
{
    RectTransform safe, combat;
    Rect lastSafe; int width,height;
    PlayerHealth owner; PlayerLoadout loadout;
    Button scope,inspect,swap; GameObject options; Text sensitivity;
    public static float LookMultiplier => PlayerPrefs.GetFloat("TouchLookSensitivity",1f);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void StartControls(){if(Application.platform==RuntimePlatform.Android)new GameObject("Android Touch Controls").AddComponent<AndroidControls>();}
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=100;
        var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=1;
        gameObject.AddComponent<GraphicRaycaster>();
        safe=Rect("Safe Area",transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        combat=Rect("Combat",safe,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        var look=Rect("Look",combat,new Vector2(.5f,0),Vector2.one,Vector2.zero,Vector2.zero);
        look.gameObject.AddComponent<Image>().color=Color.clear;look.gameObject.AddComponent<MobileLookAreaTouch>();
        var move=Rect("Move anywhere on left",combat,Vector2.zero,new Vector2(.5f,1),Vector2.zero,Vector2.zero);
        move.gameObject.AddComponent<Image>().color=Color.clear;
        var joystick=move.gameObject.AddComponent<FloatingJoystick>();
        joystick.ring=Rect("Joystick",move,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(140,140));
        Icon(joystick.ring,"RING");
        joystick.knob=Rect("Thumb",joystick.ring,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(50,50));
        Icon(joystick.knob,"KNOB");joystick.ring.gameObject.SetActive(false);
        Box("FIRE",combat,Vector2.right,new Vector2(-95,155),new Vector2(140,120)).gameObject.AddComponent<MobileFireButton>();
        Add("JUMP",new Vector2(-95,335),()=>MobileInput.PressJump());Add("RELOAD",new Vector2(-280,140),Reload);
        swap=Add("SWITCH",new Vector2(-450,340),()=>loadout?.CycleWeapon());
        scope=Add("SCOPE",new Vector2(-260,345),()=>loadout?.ToggleTouchScope());inspect=Add("INSPECT",new Vector2(-450,215),()=>loadout?.InspectWeapon());
        var settings=Box("LOOK SPEED",combat,Vector2.one,new Vector2(-100,-130),new Vector2(150,55)).gameObject.AddComponent<Button>();
        options=Box("",combat,new Vector2(.5f,.5f),Vector2.zero,new Vector2(360,190)).gameObject;
        options.GetComponent<Image>().color=new Color(.04f,.08f,.10f,.9f);
        sensitivity=Label(options.transform,"",new Vector2(0,45),new Vector2(340,50));Adjust(0);
        Option("-",-110,()=>Adjust(-.1f));Option("+",110,()=>Adjust(.1f));Option("DONE",0,()=>options.SetActive(false));
        options.SetActive(false);settings.onClick.AddListener(()=>options.SetActive(!options.activeSelf));ApplySafeArea();combat.gameObject.SetActive(false);
    }
    static RectTransform Rect(string name,Transform parent,Vector2 min,Vector2 max,Vector2 pos,Vector2 size)
    {var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=min;r.anchorMax=max;r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;return r;}
    static Text Label(Transform parent,string text,Vector2 pos,Vector2 size)
    {var t=Rect("Label",parent,new Vector2(.5f,.5f),new Vector2(.5f,.5f),pos,size).gameObject.AddComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.text=text;t.fontSize=20;t.alignment=TextAnchor.MiddleCenter;t.color=Color.white;t.raycastTarget=false;return t;}
    static RectTransform Box(string title,Transform parent,Vector2 anchor,Vector2 pos,Vector2 size)
    {var box=Rect(title,parent,anchor,anchor,pos,size);box.gameObject.AddComponent<Image>().color=new Color(.04f,.08f,.10f,.22f);if(title=="FIRE"||title=="JUMP"||title=="RELOAD"||title=="SWITCH"||title=="SCOPE"||title=="INSPECT"||title=="LOOK SPEED")Icon(box,title);else Label(box,title,Vector2.zero,size);return box;}
    static void Icon(RectTransform parent,string symbol)
    {var rect=Rect("Icon "+symbol,parent,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,parent.sizeDelta);var icon=rect.gameObject.AddComponent<TouchControlIcon>();icon.symbol=symbol;icon.color=new Color(.9f,.96f,.94f,.8f);icon.raycastTarget=false;}
    Button Add(string text,Vector2 pos,UnityAction action)
    {var b=Box(text,combat,Vector2.right,pos,new Vector2(135,65)).gameObject.AddComponent<Button>();b.onClick.AddListener(action);return b;}
    void Option(string text,float x,UnityAction action)
    {var b=Box(text,options.transform,new Vector2(.5f,.5f),new Vector2(x,-35),new Vector2(100,60)).gameObject.AddComponent<Button>();b.onClick.AddListener(action);}
    void Adjust(float delta){float value=Mathf.Clamp(LookMultiplier+delta,.5f,2f);PlayerPrefs.SetFloat("TouchLookSensitivity",value);sensitivity.text=$"LOOK SPEED {value:0.0}x";}
    void Reload(){if(loadout!=null&&loadout.SecondarySelected)loadout.ReloadSecondary();else if(owner!=null&&owner.IsSpawned)CoOpPistolRaycast.LocalInstance?.ReloadWeapon();else owner?.GetComponentInChildren<PistolRaycast>()?.ReloadWeapon();}
    void ApplySafeArea(){lastSafe=Screen.safeArea;width=Screen.width;height=Screen.height;safe.anchorMin=new Vector2(lastSafe.xMin/width,lastSafe.yMin/height);safe.anchorMax=new Vector2(lastSafe.xMax/width,lastSafe.yMax/height);safe.offsetMin=safe.offsetMax=Vector2.zero;}
    void Update()
    {
        if(Screen.safeArea!=lastSafe||Screen.width!=width||Screen.height!=height)ApplySafeArea();
        if(owner==null||!owner.gameObject.activeInHierarchy||!owner.IsLocalPlayerHealth){owner=PlayerHealth.FindLocalPlayer();loadout=owner!=null?owner.GetComponent<PlayerLoadout>():null;}
        bool active=!GameOverlay.BlockInput&&owner!=null&&owner.CanAct&&WaveManager.Instance!=null&&WaveManager.Instance.RunActive&&loadout!=null&&!loadout.ShopOpen;
        if(combat.gameObject.activeSelf!=active){combat.gameObject.SetActive(active);options.SetActive(false);}
        if(active){scope.interactable=loadout.SecondarySelected;inspect.interactable=loadout.SecondarySelected&&!loadout.Reloading;swap.interactable=loadout.Unlocked;}
    }
    void OnApplicationPause(bool paused){if(paused){combat.gameObject.SetActive(false);PlayerPrefs.Save();}}
}
