using UnityEngine;

namespace Renegade.Cultivation
{
    [RequireComponent(typeof(CultivationProgression))]
    public sealed class FoundationTrial : MonoBehaviour
    {
        private CultivationProgression progression;
        private MeditationController meditation;
        private int step;
        private bool running;
        private bool oldVisible;
        private CursorLockMode oldLock;
        private readonly string[] channels = {"Lower dantian","Left leg","Right leg","Spine","Left arm","Right arm","Upper channel","Lower dantian"};
        private readonly Vector2[] positions = {new Vector2(0,20),new Vector2(-55,135),new Vector2(55,135),new Vector2(0,-35),new Vector2(-105,-45),new Vector2(105,-45),new Vector2(0,-120),new Vector2(0,20)};
        private void Awake()
        {
            progression=GetComponent<CultivationProgression>();
            meditation=GetComponent<MeditationController>();
        }
        private void Update()
        {
            if(running && GameInput.GetKeyDown(KeyCode.Escape)) Finish();
        }
        private void OnGUI()
        {
            if(!running)
            {
                if(progression.CondensationLevel==15 && progression.CanAttemptBreakthrough && (meditation==null || !meditation.IsMeditating))
                    if(GUI.Button(new Rect(20,90,240,40),"Attempt Foundation breakthrough"))
                    {
                        running=true; step=0;
                        oldVisible=Cursor.visible; oldLock=Cursor.lockState;
                        Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
                    }
                return;
            }
            Vector2 center=new Vector2(Screen.width/2f,Screen.height/2f);
            GUI.Box(new Rect(center.x-180,center.y-195,360,390),"Foundation circulation");
            GUI.Label(new Rect(center.x-160,center.y-165,320,25),$"Direct Qi to: {channels[step]} ({step+1}/{channels.Length})");
            for(int i=0;i<positions.Length-1;i++)
            {
                Vector2 p=center+positions[i];
                bool target=i==step || (step==positions.Length-1 && i==0);
                Color old=GUI.color;
                GUI.color=target?Color.cyan:Color.gray;
                if(GUI.Button(new Rect(p.x-38,p.y-17,76,34),channels[i]))
                {
                    if(target)
                    {
                        step++;
                        if(step==channels.Length)
                        {
                            progression.CompleteMajorTrial(CultivationRealm.FoundationEstablishment);
                            Finish();
                        }
                    }
                    else step=0;
                }
                GUI.color=old;
            }
        }
        private void Finish()
        {
            if(!running) return;
            running=false;
            Cursor.visible=oldVisible;
            Cursor.lockState=oldLock;
        }
        private void OnDisable()=>Finish();
    }
}
