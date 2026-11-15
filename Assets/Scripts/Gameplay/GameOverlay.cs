using System.Collections;
using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-200)]
public sealed class GameOverlay : MonoBehaviour
{
    public static GameOverlay Instance { get; private set; }
    public static bool IsOpen => Instance != null && (Instance.open || Instance.leaving);
    public static bool BlockInput => IsOpen || (Instance != null && Time.unscaledTime < Instance.inputReady);
    public static float MouseMultiplier => PlayerPrefs.GetFloat("Decay.Mouse",1f);
    public static bool ReducedEffects => PlayerPrefs.GetInt("Decay.ReducedEffects",0)==1;
    public static bool KillFeedback => PlayerPrefs.GetInt("Decay.KillFeedback",1)==1;
    bool open, leaving, pausedSolo, networkRun; int tab; float inputReady;
    NetworkManager observed; PlayerHealth owner; string status="";
    GUIStyle title, heading, body, small, button;
    static readonly Color Ink=new Color(.025f,.045f,.05f,.98f), Amber=new Color(1,.72f,.28f), Muted=new Color(.68f,.76f,.77f);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create(){if(Instance==null)new GameObject("DECAY Field Manual").AddComponent<GameOverlay>();}
    void Awake(){if(Instance!=null){Destroy(gameObject);return;}Instance=this;DontDestroyOnLoad(gameObject);AudioListener.volume=PlayerPrefs.GetFloat("Decay.Volume",1f);}
    void OnDestroy(){if(observed!=null){observed.OnClientDisconnectCallback-=Disconnected;observed.OnClientStopped-=ClientStopped;}if(Instance==this)Instance=null;}
    void Update()
    {
        if(observed!=NetworkManager.Singleton){if(observed!=null){observed.OnClientDisconnectCallback-=Disconnected;observed.OnClientStopped-=ClientStopped;}observed=NetworkManager.Singleton;if(observed!=null){observed.OnClientDisconnectCallback+=Disconnected;observed.OnClientStopped+=ClientStopped;}}
        if(owner==null||!owner.gameObject.activeInHierarchy)owner=PlayerHealth.FindLocalPlayer();
        var wave=WaveManager.Instance;
        if(observed!=null&&observed.IsConnectedClient&&wave!=null&&wave.RunActive)networkRun=true;
        if(leaving)return;
        if(wave==null||!wave.RunActive){if(open)Close();return;}
        if(Input.GetKeyDown(KeyCode.F1)){if(open)Close();else Open(0);}
        else if(Input.GetKeyDown(KeyCode.Escape)){
            if(owner!=null&&owner.GetComponent<PlayerLoadout>()?.ShopOpen==true)return;
            if(open)Close();else Open(0);
        }
        if(open){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
    }
    public void Open(int page=0)
    {
        if(leaving)return;
        owner=PlayerHealth.FindLocalPlayer();owner?.GetComponent<PlayerLoadout>()?.CloseLocker();
        tab=page;open=true;
        bool networked=NetworkManager.Singleton!=null&&NetworkManager.Singleton.IsListening;
        pausedSolo=!networked;if(pausedSolo)Time.timeScale=0;
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
    }
    public void Close()
    {
        open=false;if(pausedSolo)Time.timeScale=1;pausedSolo=false;inputReady=Time.unscaledTime+.2f;PlayerPrefs.Save();
        bool act=owner!=null&&owner.CanAct&&WaveManager.Instance!=null&&WaveManager.Instance.RunActive;
        Cursor.lockState=act&&!Application.isMobilePlatform?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!act;
    }
    void Disconnected(ulong id)
    {
        if(leaving||observed==null||observed.IsServer)return;
        if(id==observed.LocalClientId && WaveManager.Instance!=null && WaveManager.Instance.RunActive)
            BeginLeave("Connection to the host ended.");
    }
    void ClientStopped(bool wasHost) { if(!wasHost&&!leaving&&networkRun)BeginLeave("Connection to the host ended. Returning to main menu..."); }
    public void BeginLeave(string message="Returning to main menu...")
    {
        if(leaving)return;leaving=true;open=true;status=message;Time.timeScale=1;pausedSolo=false;PlayerPrefs.Save();
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;StartCoroutine(Leave());
    }
    IEnumerator Leave()
    {
        var network=NetworkManager.Singleton;
        if(network!=null&&network.IsHost&&WaveManager.Instance!=null&&WaveManager.Instance.IsSpawned){WaveManager.Instance.HostLeavingClientRpc();yield return new WaitForSecondsRealtime(.35f);}
        if(SessionManager.Instance!=null){var task=SessionManager.Instance.LeaveGame();float end=Time.realtimeSinceStartup+5;while(!task.IsCompleted&&Time.realtimeSinceStartup<end)yield return null;}
        if(network!=null){if(network.IsListening)network.Shutdown();float end=Time.realtimeSinceStartup+5;while(network!=null&&network.ShutdownInProgress&&Time.realtimeSinceStartup<end)yield return null;if(network!=null)Destroy(network.gameObject);yield return null;}
        owner=null;networkRun=false;leaving=false;open=false;inputReady=Time.unscaledTime+.3f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    static void Fill(Rect r,Color color){Color old=GUI.color;GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
    void Styles(){if(title!=null)return;title=new GUIStyle(GUI.skin.label){fontSize=32,fontStyle=FontStyle.Bold};heading=new GUIStyle(GUI.skin.label){fontSize=22,fontStyle=FontStyle.Bold};body=new GUIStyle(GUI.skin.label){fontSize=19,wordWrap=true};small=new GUIStyle(body){fontSize=16};button=new GUIStyle(GUI.skin.button){fontSize=19,fontStyle=FontStyle.Bold};}
    void Text(Rect r,string text,GUIStyle style,Color color){style.normal.textColor=color;GUI.Label(r,text,style);}
    void Card(Rect r,string label,string text){Fill(r,new Color(.055f,.08f,.085f));Fill(new Rect(r.x,r.y,3,r.height),Amber);Text(new Rect(r.x+18,r.y+12,r.width-36,32),label,heading,Amber);Text(new Rect(r.x+18,r.y+52,r.width-36,r.height-60),text,body,Color.white);}
    void OnGUI()
    {
        var wave=WaveManager.Instance;if(!leaving&&(wave==null||!wave.RunActive))return;
        Styles();var matrix=GUI.matrix;float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f),w=Screen.width/scale,h=Screen.height/scale;GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);GUI.depth=-100;
        if(!open){if(GUI.Button(new Rect(24,100,190,44),Application.isMobilePlatform?"INFO / MENU":"INFO / MENU  [F1]",button))Open();GUI.matrix=matrix;return;}
        Fill(new Rect(0,0,w,h),new Color(0,0,0,.88f));float x=(w-1200)/2,y=(h-680)/2;Fill(new Rect(x,y,1200,680),Ink);Fill(new Rect(x,y,1200,3),Amber);
        Text(new Rect(x+24,y+16,700,45),"DECAY / SURVIVOR FIELD MANUAL",title,Color.white);
        bool coop=NetworkManager.Singleton!=null&&NetworkManager.Singleton.IsListening;
        Text(new Rect(x+24,y+61,1120,28),coop?"CO-OP IS LIVE — enemies and teammates keep moving while this menu is open.":"SOLO PAUSED — read, adjust your settings, then resume.",small,Muted);
        if(leaving){Text(new Rect(x+50,y+190,1080,120),status,heading,Amber);GUI.matrix=matrix;return;}
        string[] tabs={"GAME INFO","MY SETTINGS","LEAVE GAME"};for(int i=0;i<3;i++){GUI.backgroundColor=tab==i?Amber:Color.white;if(GUI.Button(new Rect(x+24+i*230,y+100,218,44),tabs[i],button))tab=i;}GUI.backgroundColor=Color.white;
        if(GUI.Button(new Rect(x+970,y+100,206,44),"RESUME / ESC",button))Close();
        if(tab==0){
            Card(new Rect(x+24,y+160,376,238),"01 / WEAPONS","PISTOL — starting weapon; 12 rounds.\\nFENNEC — 20 rounds, rapid fire, 3x scope.\\nReload with R. Switch with 1 / 2 or Q.".Replace("\\n","\n"));
            Card(new Rect(x+412,y+160,376,238),"02 / ENEMIES","Walkers: slow. Runners: fast (wave 2). Brutes: tougher (wave 3).\nMelty, Hazmat and Skeleton appearances are random.\nPoison boss: final wave, outdoors.");
            Card(new Rect(x+800,y+160,376,238),"03 / WAVES & EXPLORATION","Survive 5 waves: 8 / 12 / 18 / 23 / 28 enemies. Clear every enemy to advance.\nSearch inside and outside. Some guards wait until approached or shot; they pursue after 2 minutes.");
            Card(new Rect(x+24,y+410,376,238),"04 / SHOP & UPGRADES","25-second breaks. Press B for the locker.\nFennec 300; 30 rounds 180.\nBoth-gun upgrades: 500 / 800; +10% each, maximum 2.");
            Card(new Rect(x+412,y+410,376,238),"05 / REWARDS & CO-OP (1�4)","Kill credits: Walker 40, Runner 50, Brute 90, Boss 400. +4 health and +1 pistol round, within caps.\nCredits are personal; score is shared. Wave clears heal survivors and revive fallen teammates for the next wave.");
            Card(new Rect(x+800,y+410,376,238),"06 / CONTROLS & SURVIVAL",Application.isMobilePlatform?"Left-side joystick: move. Right-side drag: look.\nTarget: fire; circular arrow: reload.\nUp arrow: jump; paired arrows: switch.\nCrosshair: Fennec scope; magnifier: inspect.\nSolo death or a full team wipe ends the run. Purchases last this run.":"WASD: move. Mouse: aim. Space: jump.\nLeft click: fire. R: reload. Q: cycle.\nRight click / V: Fennec scope. I: inspect.\nSolo death or a full team wipe ends the run. Purchases last this run.");
        }
        else if(tab==1) Settings(x,y);
        else {
            bool host=coop&&NetworkManager.Singleton.IsHost;
            Card(new Rect(x+24,y+170,1152,270),host?"END THE CO-OP SESSION?":coop?"LEAVE THIS CO-OP GAME?":"LEAVE THIS RUN?",host?"You are the host. Leaving ends the current session for every player. Teammates will return to the main menu. There is no host migration or saved run progress.":coop?"Only you will leave. The host and remaining teammates can continue. Your current run progress and purchases will be lost.":"Return to the main menu. Your current run progress and purchases will be lost.");
            if(GUI.Button(new Rect(x+24,y+470,450,56),host?"CONFIRM / END SESSION FOR ALL":"CONFIRM / RETURN TO MAIN MENU",button))BeginLeave();
            if(GUI.Button(new Rect(x+500,y+470,250,56),"CANCEL",button))tab=0;
        }
        GUI.matrix=matrix;
    }
    void Settings(float x,float y)
    {
        Text(new Rect(x+30,y+170,1120,35),"Saved on this device. These settings never change your teammates' controls.",body,Muted);
        float volume=Slider(x+35,y+225,"MASTER VOLUME",PlayerPrefs.GetFloat("Decay.Volume",1),0,1);PlayerPrefs.SetFloat("Decay.Volume",volume);AudioListener.volume=volume;
        float mouse=Slider(x+35,y+315,"MOUSE LOOK SPEED",MouseMultiplier,.4f,2.5f);PlayerPrefs.SetFloat("Decay.Mouse",mouse);
        float touch=Slider(x+35,y+405,"TOUCH LOOK SPEED",AndroidControls.LookMultiplier,.5f,2);PlayerPrefs.SetFloat("TouchLookSensitivity",touch);
        bool reduced=GUI.Toggle(new Rect(x+670,y+235,460,45),ReducedEffects,(ReducedEffects?"ON  /  ":"OFF  /  ")+"Reduced flashes and motion",button);PlayerPrefs.SetInt("Decay.ReducedEffects",reduced?1:0);
        bool feedback=GUI.Toggle(new Rect(x+670,y+305,460,45),KillFeedback,(KillFeedback?"ON  /  ":"OFF  /  ")+"Kill reward popups",button);PlayerPrefs.SetInt("Decay.KillFeedback",feedback?1:0);
        Text(new Rect(x+670,y+390,450,100),"Sensitivity affects your own aim only. Touch look speed also updates the Android controls.",body,Muted);
        if(GUI.Button(new Rect(x+35,y+545,290,52),"RESET MY SETTINGS",button)){PlayerPrefs.SetFloat("Decay.Volume",1);PlayerPrefs.SetFloat("Decay.Mouse",1);PlayerPrefs.SetFloat("TouchLookSensitivity",1);PlayerPrefs.SetInt("Decay.ReducedEffects",0);PlayerPrefs.SetInt("Decay.KillFeedback",1);AudioListener.volume=1;PlayerPrefs.Save();}
    }
    float Slider(float x,float y,string label,float value,float min,float max){Text(new Rect(x,y,560,32),label+"  "+value.ToString("0.00"),heading,Amber);return GUI.HorizontalSlider(new Rect(x,y+45,540,30),value,min,max);}
}
