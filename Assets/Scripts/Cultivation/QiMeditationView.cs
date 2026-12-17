using UnityEngine;

namespace Renegade.Cultivation
{
    [RequireComponent(typeof(MeditationController))]
    public sealed class QiMeditationView : MonoBehaviour
    {
        private MeditationController meditation;
        private readonly Vector2[] streams = new Vector2[6];
        private int grabbed = -1;
        private bool active;
        private bool oldVisible;
        private CursorLockMode oldLock;
        private Texture2D pixel;
        private Vector2 Center => new Vector2(Screen.width * .5f, Screen.height * .57f);

        private void Awake()
        {
            meditation = GetComponent<MeditationController>();
            pixel = new Texture2D(1,1);
            pixel.SetPixel(0,0,Color.white);
            pixel.Apply();
        }

        private void Spawn(int i)
        {
            float a = Random.Range(0f, Mathf.PI * 2f);
            float radius = Mathf.Min(Screen.width, Screen.height) * Random.Range(.23f,.38f);
            streams[i] = Center + new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius;
        }

        private void Update()
        {
            if (!meditation.IsMeditating) { RestoreCursor(); return; }
            if (!active)
            {
                active = true;
                oldVisible = Cursor.visible;
                oldLock = Cursor.lockState;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                for(int i=0;i<streams.Length;i++) Spawn(i);
            }
            if(GetComponent<SeaOfMemories>()?.IsInside==true || GetComponent<MajorBreakthroughTrial>()?.IsRunning==true){grabbed=-1;return;}
            Vector2 mouse = new Vector2(GameInput.mousePosition.x,Screen.height-GameInput.mousePosition.y);
            if(GameInput.GetMouseButtonDown(0))
            {
                float best = 30f;
                for(int i=0;i<streams.Length;i++)
                {
                    float d = Vector2.Distance(mouse,streams[i]);
                    if(d<best) { best=d; grabbed=i; }
                }
            }
            if(grabbed>=0 && GameInput.GetMouseButton(0)) streams[grabbed]=mouse;
            if(grabbed>=0 && GameInput.GetMouseButtonUp(0))
            {
                if(Vector2.Distance(mouse,Center)<42f) meditation.RegisterStreamDelivery();
                Spawn(grabbed);
                grabbed=-1;
            }
        }

        private void OnGUI()
        {
            if(!active || !meditation.IsMeditating || pixel==null || GetComponent<SeaOfMemories>()?.IsInside==true || GetComponent<MajorBreakthroughTrial>()?.IsRunning==true) return;
            float focus=meditation.Concentration;
            Color old=GUI.color;
            for(int i=0;i<streams.Length;i++)
            {
                Vector2 p=streams[i];
                Vector2 direction=(Center-p).normalized;
                for(int j=0;j<12;j++)
                {
                    Vector2 q=p-direction*j*5f;
                    float size=Mathf.Lerp(4f,12f,focus)*(1f-j/13f);
                    GUI.color=new Color(.25f,.85f,1f,(1f-j/13f)*Mathf.Lerp(.3f,1f,focus));
                    GUI.DrawTexture(new Rect(q.x-size/2,q.y-size/2,size,size),pixel);
                }
            }
            for(int ring=0;ring<3;ring++)
            {
                float phase=Mathf.Repeat(Time.time*Mathf.Lerp(.15f,.7f,focus)+ring/3f,1f);
                float radius=35+phase*100;
                GUI.color=new Color(.3f,.85f,1f,(1-phase)*Mathf.Lerp(.12f,.8f,focus));
                for(int j=0;j<64;j++)
                {
                    float a=j*Mathf.PI*2/64;
                    Vector2 p=Center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius;
                    GUI.DrawTexture(new Rect(p.x,p.y,3+focus*3,3+focus*3),pixel);
                }
            }
            GUI.color=Color.cyan;
            GUI.Box(new Rect(Center.x-40,Center.y-40,80,80),"Dantian");
            GUI.color=Color.white;
            GUI.Label(new Rect(20,20,400,30),$"Concentration: {focus:P0} | Efficiency: {meditation.AbsorptionEfficiency:P0}");
            GUI.Label(new Rect(20,50,500,30),"Drag Qi into Dantian. Escape to exit.");
            GUI.color=old;
        }

        private void RestoreCursor()
        {
            if(!active) return;
            active=false;
            grabbed=-1;
            Cursor.lockState=oldLock;
            Cursor.visible=oldVisible;
        }
        private void OnDisable() => RestoreCursor();
        private void OnDestroy() { if(pixel!=null) Destroy(pixel); }
    }
}
