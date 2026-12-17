using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationProgression))]
public sealed class QiConcealment:MonoBehaviour {
[SerializeField] private bool concealed;
[SerializeField] private bool playerInput;
[SerializeField] private string persistentId;
private bool menu;
public bool IsConcealed=>concealed;
public int ApparentRealm=>Mathf.Clamp(apparentRealm,0,Mathf.Max(0,(int)GetComponent<CultivationProgression>().CurrentRealm-1));
public bool SetConcealment(int realm){int actual=(int)GetComponent<CultivationProgression>().CurrentRealm;if(realm<0||realm>=actual)return false;apparentRealm=realm;concealed=true;Save();return true;}
public void Reveal(){concealed=false;Save();}
private void Save(){if(string.IsNullOrWhiteSpace(persistentId))return;PlayerPrefs.SetInt("Renegade.Mask."+persistentId,concealed?apparentRealm:-1);PlayerPrefs.Save();}
private void Awake(){if(!string.IsNullOrWhiteSpace(persistentId)&&PlayerPrefs.HasKey("Renegade.Mask."+persistentId)){int saved=PlayerPrefs.GetInt("Renegade.Mask."+persistentId);concealed=saved>=0;apparentRealm=Mathf.Max(0,saved);}}
private void Update(){if((int)GetComponent<CultivationProgression>().CurrentRealm==0&&concealed)Reveal();if(playerInput&&Input.GetKeyDown(KeyCode.K))menu=!menu;}
private void OnGUI(){if(!playerInput||!menu||GetComponent<SeaOfMemories>()?.IsInside==true)return;GUILayout.BeginArea(new Rect(Screen.width-290,50,275,380),GUI.skin.box);GUILayout.Label("Cultivation concealment");int actual=(int)GetComponent<CultivationProgression>().CurrentRealm;GUILayout.Label(concealed?"Apparent: "+(CultivationRealm)ApparentRealm:"Revealed");for(int i=0;i<actual;i++)if(GUILayout.Button(((CultivationRealm)i).ToString()))SetConcealment(i);if(GUILayout.Button("Reveal true cultivation"))Reveal();if(GUILayout.Button("Close"))menu=false;GUILayout.EndArea();}
[SerializeField,Range(0,7)] private int apparentRealm;
[SerializeField,Min(0)] private float concealmentSkill=2;
public static int NaturalReading(int actual,CultivationProgression observer){return observer==null||actual-(int)observer.CurrentRealm>=2?-1:actual;}
public static float ReadPower(CultivationProgression target,CultivationProgression observer){if(target==null||observer==null)return -1;var mask=target.GetComponent<QiConcealment>();if(mask!=null&&mask.concealed&&(int)observer.CurrentRealm<(int)target.CurrentRealm+mask.concealmentSkill)return NaturalReading(mask.ApparentRealm,observer);return NaturalReading((int)target.CurrentRealm,observer)<0?-1:target.RealmPower;}
public static string ReadLabel(float power){if(power<0)return "Unfathomable cultivation";int realm=Mathf.FloorToInt(power);if(realm==0)return "Mortal";if(realm==1)return "Qi Condensation "+Mathf.Clamp(Mathf.RoundToInt((power-1)*15)+1,1,15);return ((CultivationStage)Mathf.Clamp(Mathf.RoundToInt((power-realm)*4),0,3))+" "+(CultivationRealm)realm;}
public int PerceivedRealm(CultivationProgression observer){int actual=(int)GetComponent<CultivationProgression>().CurrentRealm;if(concealed&&observer!=null&&(int)observer.CurrentRealm<actual+concealmentSkill)return NaturalReading(ApparentRealm,observer);return NaturalReading(actual,observer);}
}}