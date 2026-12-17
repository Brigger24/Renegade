using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationProgression))]
public sealed class QiConcealment:MonoBehaviour {
[SerializeField] private bool concealed;
[SerializeField] private bool playerInput;
[SerializeField] private string persistentId;
private bool menu;
public bool IsConcealed=>concealed;
public int ApparentRealm=>Mathf.FloorToInt(ApparentPower);
public float ApparentPower=>Mathf.Clamp(apparentRealm+apparentFraction,0,Mathf.Max(0,GetComponent<CultivationProgression>().RealmPower-.001f));
[SerializeField] private float apparentFraction;
public bool SetConcealment(int realm)=>SetMask(realm,0);
public bool SetConcealment(CultivationRealm realm,CultivationStage stage)=> (int)realm>=2&&(int)stage>=0&&(int)stage<=3&&SetMask((int)realm,(int)stage*.25f);
public bool SetCondensationMask(int level)=>level>=1&&level<=15&&SetMask(1,(level-1)/15f);
private bool SetMask(int realm,float fraction){if(realm<0||realm+fraction>=GetComponent<CultivationProgression>().RealmPower)return false;apparentRealm=realm;apparentFraction=fraction;concealed=true;Save();return true;}
public void Reveal(){concealed=false;Save();}
private void Save(){if(string.IsNullOrWhiteSpace(persistentId))return;PlayerPrefs.SetInt("Renegade.Mask."+persistentId,concealed?apparentRealm:-1);PlayerPrefs.SetFloat("Renegade.MaskFraction."+persistentId,apparentFraction);PlayerPrefs.Save();}
private void Awake(){if(!string.IsNullOrWhiteSpace(persistentId)&&PlayerPrefs.HasKey("Renegade.Mask."+persistentId)){int saved=PlayerPrefs.GetInt("Renegade.Mask."+persistentId);concealed=saved>=0;apparentRealm=Mathf.Max(0,saved);apparentFraction=PlayerPrefs.GetFloat("Renegade.MaskFraction."+persistentId,0);}}
private void Update(){if(concealed&&apparentRealm+apparentFraction>=GetComponent<CultivationProgression>().RealmPower)Reveal();if(playerInput&&GameInput.GetKeyDown(KeyCode.K))menu=!menu;}
private void OnGUI(){if(!playerInput||!menu||GetComponent<SeaOfMemories>()?.IsInside==true)return;GUILayout.BeginArea(new Rect(Screen.width-290,50,275,380),GUI.skin.box);GUILayout.Label("Cultivation concealment");int actual=(int)GetComponent<CultivationProgression>().CurrentRealm;GUILayout.Label(concealed?"Apparent: "+ReadLabel(ApparentPower):"Revealed");for(int i=0;i<actual;i++)if(GUILayout.Button(((CultivationRealm)i).ToString()))SetConcealment(i);if(actual>=2)foreach(CultivationStage stage in System.Enum.GetValues(typeof(CultivationStage)))if((int)stage<(int)GetComponent<CultivationProgression>().Stage&&GUILayout.Button(stage+" "+(CultivationRealm)actual))SetConcealment((CultivationRealm)actual,stage);if(GUILayout.Button("Reveal true cultivation"))Reveal();if(GUILayout.Button("Close"))menu=false;GUILayout.EndArea();}
[SerializeField,Range(0,7)] private int apparentRealm;
[SerializeField,Min(0)] private float concealmentSkill=2;
public static int NaturalReading(int actual,CultivationProgression observer){return observer==null||actual-(int)observer.CurrentRealm>=2?-1:actual;}
public static float ReadPower(CultivationProgression target,CultivationProgression observer){if(target==null||observer==null)return -1;var mask=target.GetComponent<QiConcealment>();if(mask!=null&&mask.concealed&&(int)observer.CurrentRealm<(int)target.CurrentRealm+mask.concealmentSkill)return NaturalReading(mask.ApparentRealm,observer)<0?-1:mask.ApparentPower;return NaturalReading((int)target.CurrentRealm,observer)<0?-1:target.RealmPower;}
public static string ReadLabel(float power){if(power<0)return "Unfathomable cultivation";int realm=Mathf.FloorToInt(power);if(realm==0)return "Mortal";if(realm==1)return "Qi Condensation "+Mathf.Clamp(Mathf.RoundToInt((power-1)*15)+1,1,15);return ((CultivationStage)Mathf.Clamp(Mathf.RoundToInt((power-realm)*4),0,3))+" "+(CultivationRealm)realm;}
public int PerceivedRealm(CultivationProgression observer){int actual=(int)GetComponent<CultivationProgression>().CurrentRealm;if(concealed&&observer!=null&&(int)observer.CurrentRealm<actual+concealmentSkill)return NaturalReading(ApparentRealm,observer);return NaturalReading(actual,observer);}
}}